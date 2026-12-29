"""Publish verified files from staging and migrate legacy runs with a reversible journal."""
from datetime import datetime, timezone
from uuid import uuid4
import json
import re

from PIL import Image

from assets import Catalog, EXTENSIONS, checksum, copy_verified, inspect_image, token, write_json
from workflow import read


def graph_fields(graph):
    sample = next((v["inputs"] for v in graph.values() if v.get("class_type") == "KSampler"), {})
    def inputs(field):
        link = sample.get(field)
        return graph.get(str(link[0]), {}).get("inputs", {}) if isinstance(link, list) else {}
    loader = next((v["inputs"] for v in graph.values() if v.get("class_type") == "UNETLoader"), {})
    return dict(modelName=loader.get("unet_name"), positivePrompt=inputs("positive").get("text"),
                negativePrompt=inputs("negative").get("text"), seed=sample.get("seed"),
                sampler=sample.get("sampler_name"), scheduler=sample.get("scheduler"),
                cfg=sample.get("cfg"), steps=sample.get("steps"), denoise=sample.get("denoise"))


def identify(path, info, people, digest):
    who = info.get("characterId")
    kind = info.get("assetType") or info.get("task")
    variant = info.get("variant") or info.get("label")
    match = re.fullmatch(r"([a-zA-Z0-9_-]+)-(compare|sheet)-[0-9a-f]{32}", path.stem)
    if match and not who:
        who, kind = match.groups()
    if not who and not kind:
        matches = [(key, version) for key,p in people.items()
                   for version,r in p.get("references", {}).get("versions", {}).items()
                   if r["sha256"] == digest and r["approved"]]
        if len(matches) == 1:
            who, version = matches[0]
            info["referenceId"] = version
            info["referenceHash"] = digest
            kind, variant = "portrait", info.get("emotion") or "neutral"
    if kind == "ui" or kind in ("environment", "item") and info.get("ownerId"):
        return None, kind, variant or "default"
    if who not in people:
        return None, "unassigned", "unknown"
    if path.name == "mask.png":
        return who, "mask", info.get("region") or info.get("referenceId") or "custom"
    if kind in ("expression", "portrait", "generate", "validate"):
        return who, "portrait", info.get("expressionId") or info.get("emotion") or variant or "neutral"
    if kind in ("sheet", "view"):
        return who, "sheet", variant if kind == "view" else "fullbody"
    if kind in ("comparison", "compare"):
        return who, "comparison", "contact"
    if kind == "scene":
        variant = info.get("sceneId") or variant
    if kind == "outfit":
        variant = info.get("outfitId") or info.get("outfit") or variant
    if kind in ("scene", "outfit") and variant:
        return who, kind, variant
    return None, "unassigned", "unknown"


def describe(cat, file, people, info, graph):
    size, digest = inspect_image(file), checksum(file)
    if file.name == "image.png" and info.get("outputHash", digest) != digest:
        raise ValueError(f"Original hash mismatch: {file.name}")
    if not graph and file.suffix.lower() == ".png":
        with Image.open(file) as im:
            try:
                graph = json.loads(im.info.get("prompt", "{}"))
            except (TypeError, ValueError):
                graph = {}
    data = {**graph_fields(graph), **info}
    data.setdefault("width", size[0])
    data.setdefault("height", size[1])
    who, kind, variant = identify(file, data, people, digest)
    person = people.get(who, {})
    ref = person.get("references", {}).get("versions", {}).get(data.get("referenceId"), {})
    reference = cat.rel(cat.characters / ref["file"]) if ref else None
    if reference and data.get("referenceHash") != ref["sha256"]:
        raise ValueError("Reference version/hash conflict")
    keys = "seed sampler scheduler steps cfg denoise referenceGuidance referenceMegapixels width height maskHash"
    return dict(characterId=who, characterName=person.get("name"), assetType=kind, variant=variant,
                ownerId=data.get("ownerId"), expressionId=variant if kind == "portrait" else data.get("emotion"),
                outfitId=data.get("outfitId") or data.get("outfit"), sceneId=variant if kind == "scene" else None,
                seed=data.get("seed"), positivePrompt=data.get("positivePrompt"), negativePrompt=data.get("negativePrompt"),
                adapterVersion=data.get("adapterVersion"), generationTime=data.get("generationTime"),
                workflow=data.get("workflow") or data.get("task") or ("anima" if graph else kind),
                workflowVersion=data.get("workflowVersion"), model=data.get("modelName"), adapter=data.get("adapterName"),
                referenceImage=reference, referenceId=data.get("referenceId"), referenceHash=data.get("referenceHash"),
                generationParameters={k: data.get(k) for k in keys.split()}, resolution=size,
                createdAt=datetime.fromtimestamp(file.stat().st_mtime, timezone.utc).isoformat(),
                approvalStatus="generated", fileHash=digest, run=data.get("run"), runs=data.get("runs"))


def build(cat, files, extra=None):
    people, reserved, masks, seen, outputs, moves, pointers = cat.people(), {}, {}, {}, {}, [], {}
    duplicates = []
    for _, old in cat.entries():
        seen[old["fileHash"]] = old["relativePath"]
        if old["assetType"] == "mask":
            masks[old["characterId"], old["fileHash"]] = old["relativePath"]
    for file in sorted(files, key=lambda p: p.stat().st_mtime_ns):
        parent = file.parent
        source = cat.rel(file)
        is_run = file.name in ("image.png", "mask.png") and (parent / "result.json").exists()
        side = parent / "result.json" if is_run else file.with_suffix(".json")
        info = read(side) if side.exists() else {}
        graph = read(parent / "graph.json") if is_run and (parent / "graph.json").exists() else {}
        if is_run:
            run = token(parent.name)
            if info.get("run", run) != run:
                raise ValueError("Run id mismatch")
            info["run"] = run
        meta = describe(cat, file, people, {**info, **(extra or {})}, graph)
        digest = meta["fileHash"]
        if digest in seen:
            duplicates.append([source, seen[digest]])
        key = meta["characterId"], digest
        if meta["assetType"] == "mask" and key in masks:
            target = masks[key]
        else:
            target = cat.rel(cat.allocate(meta, file.suffix, reserved))
            outputs[target] = meta
            seen[digest] = target
            if meta["assetType"] == "mask":
                masks[key] = target
        moves.append(dict(source=source, target=target, sha=digest))
        if is_run:
            if run not in pointers:
                pointers[run] = {}
                for name in ("graph.json", "job.json", "result.json", "plan.json"):
                    src = parent / name
                    if src.is_file():
                        moves.append(dict(source=cat.rel(src), target=cat.rel(cat.archive/run/name), sha=checksum(src)))
            pointers[run][file.name] = target
        elif side.exists():
            original = cat.rel(cat.archive/uuid4().hex/side.name)
            meta["originalMetadata"] = original
            moves.append(dict(source=cat.rel(side), target=original, sha=checksum(side)))
    return dict(outputs=outputs, moves=moves, pointers=pointers, duplicates=duplicates,
                found=len(files), unassigned=sum(m["assetType"] == "unassigned" for m in outputs.values()))


def indexes(cat, plan):
    for who in {m["characterId"] for m in plan["outputs"].values()} - {None}:
        result = cat.index(who, True)
        if result["broken"]:
            raise ValueError(result["broken"])


def commit(cat, plan):
    for who in {m["characterId"] for m in plan["outputs"].values()} - {None}:
        if cat.index(who)["broken"]:
            raise ValueError(f"Repair broken assets for {who} first")
    for move in plan["moves"]:
        src, dst = cat.path(move["source"]), cat.path(move["target"])
        if checksum(src) != move["sha"]:
            raise ValueError("Source changed")
        if (move["target"] in plan["outputs"] or dst.suffix == ".json") and dst.exists():
            raise FileExistsError(move["target"])
    for run in plan["pointers"]:
        if (cat.archive / run).exists() and any((cat.archive / run).iterdir()):
            raise FileExistsError(run)
    written = set()
    for move in plan["moves"]:
        src, dst = cat.path(move["source"]), cat.path(move["target"])
        if dst not in written and (move["target"] in plan["outputs"] or dst.suffix == ".json"):
            copy_verified(src, dst, move["sha"])
            written.add(dst)
        if checksum(dst) != move["sha"]:
            raise ValueError("Destination mismatch")
    for rel, meta in plan["outputs"].items():
        side = cat.path(rel).with_suffix(".json")
        write_json(side, meta)
        if read(side) != meta:
            raise ValueError("Metadata mismatch")
    for run, pointer in plan["pointers"].items():
        write_json(cat.archive/run/"files.json", pointer)
    indexes(cat, plan)
    for move in plan["moves"]:
        src, dst = cat.path(move["source"]), cat.path(move["target"])
        if checksum(src) != move["sha"] or checksum(dst) != move["sha"]:
            raise ValueError("File changed before cleanup")
        src.unlink()
    for folder in {cat.path(m["source"]).parent for m in plan["moves"]}:
        if folder.name in plan["pointers"] and not any(folder.iterdir()):
            folder.rmdir()


def publish(generated, files, extra=None):
    cat = Catalog(generated.parent)
    with cat.lock():
        plan = build(cat, files, extra)
        commit(cat, plan)
        return list(plan["outputs"].values())


def organize(cat, dry):
    with cat.lock():
        files = [p for p in cat.generated.rglob("*") if p.is_file() and p.suffix.lower() in EXTENSIONS
                 and p.relative_to(cat.generated).parts[0] not in ("Pending", "Unassigned")]
        plan = build(cat, files)
        report = cat.ai / ".migrations" / (uuid4().hex + ".json")
        report.parent.mkdir(parents=True, exist_ok=True)
        write_json(report, dict(plan, dryRun=dry))
        if not dry and files:
            commit(cat, plan)
        return dict(manifest=cat.rel(report), dryRun=dry, found=len(files), unique=len(plan["outputs"]),
                    duplicates=plan["duplicates"], unassigned=plan["unassigned"], targets=list(plan["outputs"]))


def rollback(cat, manifest):
    with cat.lock():
        path = cat.path(manifest)
        if path.parent != cat.ai / ".migrations" or path.suffix != ".json":
            raise ValueError("Expected local migration manifest")
        plan = read(path)
        if plan["dryRun"]:
            raise ValueError("Cannot rollback dry run")
        targets = {m["target"]: m["sha"] for m in plan["moves"]}
        for move in plan["moves"]:
            src, dst = cat.path(move["source"]), cat.path(move["target"])
            if (not src.is_relative_to(cat.generated) or src.exists() or checksum(dst) != move["sha"]
                    or src.suffix.lower() != dst.suffix.lower()
                    or not (dst.is_relative_to(cat.archive) and dst.suffix == ".json"
                            or dst.suffix.lower() in EXTENSIONS)):
                raise ValueError("Rollback conflict")
        for rel, meta in plan["outputs"].items():
            file = cat.path(rel)
            if (targets.get(rel) != meta["fileHash"] or meta["approvalStatus"] != "generated"
                    or read(file.with_suffix(".json")) != meta or file.parent != cat.route(meta)[0]):
                raise ValueError("Asset changed since migration")
            if meta["assetType"] == "mask":
                for link in cat.archive.glob("*/files.json"):
                    if link.parent.name not in plan["pointers"] and rel in read(link).values():
                        raise ValueError("Mask is used by a later run")
        for run, links in plan["pointers"].items():
            if read(cat.archive/token(run)/"files.json") != links:
                raise ValueError("Run changed")
        for move in plan["moves"]:
            copy_verified(cat.path(move["target"]), cat.path(move["source"]), move["sha"])
        for rel in plan["outputs"]:
            cat.path(rel).with_suffix(".json").unlink()
            cat.path(rel).unlink()
        for move in plan["moves"]:
            dst = cat.path(move["target"])
            if dst.is_relative_to(cat.archive):
                dst.unlink()
        for run in plan["pointers"]:
            (cat.archive/run/"files.json").unlink()
            if not any((cat.archive/run).iterdir()):
                (cat.archive/run).rmdir()
        indexes(cat, plan)
        return {"restored": plan["found"]}
