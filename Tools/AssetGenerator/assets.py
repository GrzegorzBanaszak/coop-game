"""Local asset catalog. All mutations share one OS lock per AI tree."""
from contextlib import contextmanager
from hashlib import sha256
from pathlib import Path
from uuid import uuid4
import json
import os
import re
import time

from PIL import Image

from workflow import read

CATEGORIES = dict(portrait="Portraits", scene="Scenes", outfit="Outfits", sheet="CharacterSheets",
                  mask="Masks", comparison="Comparisons")
STATES = ("generated", "pending_review", "approved", "rejected", "archived")
EXTENSIONS = {".png": "PNG", ".jpg": "JPEG", ".jpeg": "JPEG", ".webp": "WEBP"}


def token(value):
    if (not isinstance(value, str) or not re.fullmatch(r"[a-zA-Z0-9_-]+", value)
            or re.fullmatch(r"CON|PRN|AUX|NUL|COM[1-9]|LPT[1-9]", value, re.I)):
        raise ValueError(f"Invalid asset identifier: {value!r}")
    return value


def checksum(path):
    return sha256(path.read_bytes()).hexdigest()


def inspect_image(path):
    with Image.open(path, formats=[EXTENSIONS[path.suffix.lower()]]) as im:
        im.verify()
    with Image.open(path) as im:
        im.load()
        return list(im.size)


def write_json(path, obj, replace=False):
    data = json.dumps(obj, indent=2, ensure_ascii=False).encode()
    if not replace:
        with path.open("xb") as file:
            file.write(data)
        return
    tmp = path.with_name(uuid4().hex + ".tmp")
    with tmp.open("xb") as file:
        file.write(data)
    tmp.replace(path)


def copy_verified(src, dst, expected):
    dst.parent.mkdir(parents=True, exist_ok=True)
    with dst.open("xb") as file:
        file.write(src.read_bytes())
    if checksum(dst) != expected:
        raise ValueError(f"Copy mismatch: {dst.name}")


def run_folder(generated, run):
    archive = generated.parent / ".runs" / token(run)
    return archive if archive.exists() else generated / run


def run_file(folder, name):
    pointer = folder / "files.json"
    if not pointer.exists():
        return folder / name
    return Catalog(folder.parent.parent).path(read(pointer)[name])


class Catalog:
    def __init__(self, ai):
        self.ai = ai.resolve()
        self.generated = self.ai / "Generated"
        self.characters = self.ai / "Characters"
        self.archive = self.ai / ".runs"

    def path(self, rel):
        path = self.ai.parent / rel
        if (Path(rel).anchor or ".." in Path(rel).parts or ":" in str(rel)
                or not path.resolve().is_relative_to(self.ai)):
            raise ValueError(f"Unsafe asset path: {rel}")
        return path

    def rel(self, path):
        rel = path.relative_to(self.ai.parent).as_posix()
        self.path(rel)
        return rel

    @contextmanager
    def lock(self):
        self.ai.mkdir(parents=True, exist_ok=True)
        with (self.ai / ".assets.lock").open("a+b") as file:
            file.seek(0)
            if os.name == "nt":
                import msvcrt
                deadline = time.monotonic() + 60
                while True:
                    try:
                        msvcrt.locking(file.fileno(), msvcrt.LK_NBLCK, 1)
                        break
                    except OSError:
                        if time.monotonic() >= deadline:
                            raise TimeoutError("Asset catalog busy")
                        time.sleep(.025)
            else:
                import fcntl
                fcntl.flock(file, fcntl.LOCK_EX)
            yield  # OS releases lock when the descriptor closes, even after a crash.

    def people(self):
        people = {token(p.stem): read(p) for p in self.characters.glob("*.json")}
        if len({self.home(k) for k in people}) != len(people):
            raise ValueError("Character ids collide after directory normalization")
        for key, person in people.items():
            if person.get("id", key) != key:
                raise ValueError("Character id mismatch")
        return people

    def home(self, who):
        return self.characters / token(who).capitalize()

    def route(self, meta):
        who, kind = meta.get("characterId"), meta.get("assetType")
        variant = meta.get("variant") or "default"
        if who and kind in CATEGORIES:
            base = self.home(who)
            if meta.get("approvalStatus") == "approved":
                base /= "Approved"
            base /= CATEGORIES[kind]
            if kind in ("scene", "portrait", "outfit"):
                base /= token(variant).capitalize() if kind == "scene" else token(variant)
        elif kind in ("environment", "item") and meta.get("ownerId"):
            who = token(meta["ownerId"])
            base = self.ai / ("Environments" if kind == "environment" else "Items") / who
        elif kind == "ui":
            base, who = self.ai / "UI", "ui"
        else:
            base, who, kind = self.generated / "Unassigned", "unknown", "asset"
        if kind not in CATEGORIES and meta.get("approvalStatus") == "approved":
            base /= "Approved"
        self.rel(base)
        return base, f"{token(who)}_{kind}_{token(variant)}"

    def allocate(self, meta, suffix, reserved):
        base, stem = self.route(meta)
        key = (base, stem)
        if key not in reserved:
            approved, _ = self.route(dict(meta, approvalStatus="approved"))
            versions = [int(p.stem[len(stem)+2:]) for root in (base, approved) for p in root.glob(stem + "_v*")
                        if p.stem[len(stem)+2:].isdigit()]
            reserved[key] = max(versions, default=0)
        reserved[key] += 1
        version = reserved[key]
        target = base / f"{stem}_v{version:03}{suffix}"
        meta.update(version=version, relativePath=self.rel(target), assetId=uuid4().hex)
        return target

    def roots(self, who):
        return [self.home(who)] if who else [self.characters, self.ai / "Environments",
                    self.ai / "Items", self.ai / "UI", self.generated / "Unassigned"]

    def entries(self, who=None):
        for root in self.roots(who):
            for path in root.rglob("*_v*.json"):
                parts = path.relative_to(root).parts
                if "References" in parts:
                    continue
                self.rel(path)
                meta = read(path)
                if "Approved" in parts and self.path(meta["sourcePath"]).with_suffix(".json").exists():
                    continue
                yield path, meta

    def index(self, who=None, save=False):
        rows, latest, approved, broken = [], {}, [], []
        for root in self.roots(who):
            for file in root.rglob("*_v*"):
                if (file.suffix.lower() in EXTENSIONS and "References" not in file.relative_to(root).parts
                        and not file.with_suffix(".json").is_file()):
                    broken.append([self.rel(file), "Missing metadata"])
        for side, m in self.entries(who):
            try:
                file = self.path(m["relativePath"])
                if (file.with_suffix(".json") != side or checksum(file) != m["fileHash"]
                        or inspect_image(file) != m["resolution"] or m["approvalStatus"] not in STATES):
                    raise ValueError("Invalid pair")
                if m.get("referenceImage") and checksum(self.path(m["referenceImage"])) != m["referenceHash"]:
                    raise ValueError("Reference changed")
                if m["approvalStatus"] == "approved":
                    copy = self.path(m["approvedPath"])
                    approved_meta = read(copy.with_suffix(".json"))
                    if checksum(copy) != m["fileHash"] or approved_meta["assetId"] != m["assetId"]:
                        raise ValueError("Approved copy mismatch")
                    approved.append(m["assetId"])
                key = "/".join([m.get("characterId") or m.get("ownerId") or "-", m["assetType"], m["variant"]])
                if key not in latest or latest[key]["version"] < m["version"]:
                    latest[key] = dict(assetId=m["assetId"], version=m["version"])
                rows.append({k: m.get(k) for k in ("assetId", "assetType", "variant", "version",
                             "expressionId", "outfitId", "sceneId", "relativePath", "approvalStatus", "approvedPath")})
            except (ValueError, KeyError, OSError, TypeError) as error:
                broken.append([self.rel(side), type(error).__name__])
        result = dict(assets=rows, latest=latest, approved=approved, broken=broken)
        if who:
            person = self.people()[who]
            scenes = self.ai / "ComfyUI/Prompts/scenes.json"
            expected = dict(portrait=person.get("expressions", {}), outfit=person.get("outfits", {}),
                            scene=read(scenes)["scenes"] if scenes.exists() else {})
            available = {kind: sorted({r["variant"] for r in rows if r["assetType"] == kind
                         and r["approvalStatus"] not in ("archived", "rejected")}) for kind in expected}
            result.update(available=available, missing={k: sorted(set(v)-set(available[k])) for k,v in expected.items()})
            if save and self.home(who).exists():
                write_json(self.home(who) / "assets.index.json", result, replace=True)
        return result

    def status(self, asset, state):
        with self.lock():
            matches = [(p, v) for p,v in self.entries() if v["assetId"] == asset]
            if len(matches) != 1 or state not in STATES:
                raise ValueError("Unknown or ambiguous asset or status")
            side, m = matches[0]
            source = self.path(m["relativePath"])
            if source.with_suffix(".json") != side or checksum(source) != m["fileHash"]:
                raise ValueError("Invalid asset")
            if m["approvalStatus"] == state:
                return m
            if m["approvalStatus"] == "approved":
                raise ValueError("Approved copies are immutable")
            m["approvalStatus"] = state
            if state == "approved":
                if m["assetType"] == "unassigned":
                    raise ValueError("Assign ownership and category before approval")
                if inspect_image(source) != m["resolution"]:
                    raise ValueError("Invalid resolution")
                base, _ = self.route(m)
                target = base / source.name
                if target.with_suffix(".json").exists():
                    raise FileExistsError(target.name)
                m["approvedPath"] = self.rel(target)
                copy_verified(source, target, m["fileHash"])
                write_json(target.with_suffix(".json"), dict(m, sourcePath=m["relativePath"],
                                                           relativePath=m["approvedPath"]))
            write_json(side, m, replace=True)
            if m["characterId"]:
                self.index(m["characterId"], True)
            return m
