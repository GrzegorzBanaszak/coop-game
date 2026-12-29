"""Plan one independent character job, or replay a saved plan."""
from dataclasses import dataclass

from character import character, reference, prompts, mask_for, digest, decode, png, composite
from workflow import COMFY, definition, read, prepare, validate, options
from assets import run_file


def single(graph, kind):
    node, = [v["inputs"] for v in graph.values() if v["class_type"] == kind]
    return node


def upload_name(data):
    return "coop_" + digest(data) + ".png"


@dataclass
class Plan:
    graph: dict
    meta: dict
    master: bytes
    mask: bytes | None

    def files(self):
        return {upload_name(data): data for data in (self.master, self.mask) if data}

    def finalize(self, data):
        generated = decode(data)
        if list(generated.size) != [self.meta["width"], self.meta["height"]]:
            raise ValueError("Unexpected output dimensions")
        if self.mask:
            generated = composite(decode(self.master), generated, decode(self.mask).getchannel("R"))
            data = png(generated)
        if self.meta["requireAlpha"] and generated.mode != "RGBA":
            raise ValueError("Missing alpha")
        return data


def plan(args):
    person = character(args.character)
    refs = person["references"]
    master = reference(person)
    image = decode(master)
    catalog = definition(COMFY / "Prompts", "scenes")
    expression = args.command == "expression"
    kind = "expression" if expression else "reference"
    outfit = args.outfit or next(iter(person["outfits"]))
    if expression and (args.pose or args.outfit):
        raise ValueError("Expression preserves pose and outfit")
    if args.command == "scene":
        stage = catalog["scenes"][args.scene]
        pose, scene, label = stage["pose"], stage["scene"], args.scene
    elif args.command == "view":
        pose, scene, label = catalog["views"][args.view], "white background", args.view
    else:
        pose, scene, label = "waist up, looking at viewer", "centered, white background", args.command
    pose = args.pose or pose
    positive, negative = prompts(person, args.expression, outfit, pose, scene, expression)
    params = person["generation"].copy()
    if expression:
        for field in ("width", "height", "referenceGuidance", "referenceMegapixels"):
            params.pop(field)
    overrides = profile_params(args)
    if overrides.keys() - {"model", "width", "height", "referenceGuidance", "referenceMegapixels",
                            "seed", "steps", "cfg", "denoise", "strength", "sampler", "scheduler"}:
        raise ValueError("Unsupported override")
    params.update(overrides)
    mask = None
    if expression:
        mask = png(mask_for(person, image.size, args.region, args.mask).convert("RGB"))
        params["mask"] = upload_name(mask)
    elif args.mask or args.require_alpha:
        raise ValueError("Masks and alpha require expression mode")
    params.update(reference=upload_name(master), positive=positive, negative=negative)
    graph = prepare(kind, params)
    sample = graph["6"]["inputs"]
    adapter = {} if expression else single(graph, "AnimaRefAdapter")
    width, height = image.size if expression else (params["width"], params["height"])
    if width % 16 or height % 16:
        raise ValueError("Dimensions must be multiples of 16")
    if args.require_alpha and image.mode != "RGBA":
        raise ValueError("Master has no alpha")
    meta = dict(characterId=person["id"], referenceId=refs["master"], referenceHash=digest(master),
                workflowVersion=kind + "-1", modelName=single(graph, "UNETLoader")["unet_name"],
                adapterName=adapter.get("lora_name"), adapterVersion=None if expression else "v2",
                positivePrompt=positive, negativePrompt=negative, seed=sample["seed"],
                sampler=sample["sampler_name"], scheduler=sample["scheduler"], steps=sample["steps"],
                cfg=sample["cfg"], referenceGuidance=adapter.get("ref_guidance"),
                referenceMegapixels=adapter.get("ref_megapixels"), denoise=sample["denoise"],
                maskHash=digest(mask) if mask else None, width=width, height=height,
                outputFile="image.png", approvalStatus="pending", requireAlpha=args.require_alpha,
                task=args.command, label=label, emotion=args.expression, pose=pose, outfit=outfit,
                region="custom" if args.mask else args.region,
                assetType="outfit" if args.outfit and args.command in ("portrait", "generate") else args.command)
    meta["profile"] = getattr(args, "profile", None)
    return Plan(graph, meta, master, mask)


def profile_params(args):
    profile = getattr(args, "profile", None)
    values = read(COMFY / "profiles.json")[profile] if profile else {}
    if args.params:
        values.update(read(args.params))
    if getattr(args, "model", None):
        values["model"] = args.model
    return values


def replay(folder):
    meta = read(folder / "plan.json")
    person = character(meta["characterId"])
    master = reference(person, meta["referenceId"])
    mask = run_file(folder, "mask.png").read_bytes() if meta["maskHash"] else None
    if digest(master) != meta["referenceHash"] or mask and digest(mask) != meta["maskHash"]:
        raise ValueError("Replay input hash mismatch")
    if digest((folder / "graph.json").read_bytes()) != meta["graphHash"]:
        raise ValueError("Graph changed")
    result = Plan(read(folder / "graph.json"), meta, master, mask)
    if {n["inputs"]["image"] for n in result.graph.values() if n["class_type"] == "LoadImage"} != set(result.files()):
        raise ValueError("Reference inputs changed")
    return result


async def submit(api, job, info, version, seconds, dry):
    files = job.files()
    validate(job.graph, info, files)
    if job.meta["adapterName"]:
        # ArcAnima's own list includes weights it can download on demand.
        local = options(info["LoraLoader"]["input"]["required"]["lora_name"])
        if job.meta["adapterName"] not in local:
            raise ValueError("Install and verify adapter weights before generation")
    if dry:
        return dict(valid=True, dryRun=True, **job.meta)
    if any((await api.queue()).values()):
        raise ValueError("Queue busy, wait before submitting")
    for filename, data in files.items():
        await api.upload(filename, data)
    validate(job.graph, await api.request("object_info"))
    return await api.run(job.graph, version, seconds, job)
