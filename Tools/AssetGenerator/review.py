"""Offline quality checks and contact sheets. No inference or approval."""
from uuid import uuid4

from PIL import Image, ImageDraw, ImageFont

from character import character, decode, reference, digest, outside_check
from consistency import replay
from workflow import RUNS, read, definition, COMFY
from assets import run_file, run_folder
from organize import publish


def audit(folder):
    job = replay(folder)
    meta = read(folder / "result.json")
    required = ("characterId referenceId referenceHash workflowVersion modelName adapterName adapterVersion "
                "positivePrompt negativePrompt seed sampler scheduler steps cfg referenceGuidance denoise "
                "maskHash width height generationTime outputFile approvalStatus").split()
    if any(field not in meta for field in required) or any(meta[k] != v for k, v in job.meta.items()):
        raise ValueError(f"Incomplete or inconsistent metadata: {folder.name}")
    data = run_file(folder, "image.png").read_bytes()
    image = decode(data)
    if meta["outputHash"] != digest(data) or image.size != (meta["width"], meta["height"]):
        raise ValueError(f"Incorrect file: {folder.name}")
    if meta["requireAlpha"] and image.mode != "RGBA":
        raise ValueError("Missing alpha")
    if job.mask:
        outside_check(decode(job.master), image, decode(job.mask).getchannel("R"))
    return meta, image


def review(args):
    person = character(args.character)
    master = reference(person)
    records = [p for root in (RUNS, RUNS.parent / ".runs") for p in root.glob("*/result.json")]
    folders = ([run_folder(RUNS, run) for run in args.runs] if args.runs else
               [p.parent for p in sorted(records, key=lambda p: p.stat().st_mtime)
                if read(p).get("referenceHash") == digest(master) and read(p).get("characterId") == args.character])
    results = [audit(folder) for folder in folders]
    if any(m["characterId"] != args.character or m["referenceHash"] != digest(master) for m, _ in results):
        raise ValueError("Mixed characters or references")
    if args.command == "report":
        return [meta for meta, _ in results]
    if args.command == "sheet":
        views = definition(COMFY / "Prompts", "scenes")["views"]
        by_view = {m["label"]: (m, image) for m, image in results if m["task"] == "view"}
        if views.keys() - by_view.keys():
            raise ValueError(f"Missing views: {sorted(views.keys() - by_view.keys())}")
        results = [by_view[key] for key in views]
    if not results:
        raise ValueError("No matching generations")
    cards = [(None, decode(master)), *results]
    cols = min(4, len(cards))
    board = Image.new("RGB", (cols*400, 680*((len(cards)+cols-1)//cols)), "#172332")
    draw = ImageDraw.Draw(board)
    for i, (m, image) in enumerate(cards):
        x, y = (i % cols)*400, (i // cols)*680
        image.thumbnail((380, 560), Image.Resampling.LANCZOS)
        board.paste(image, (x+(400-image.width)//2, y+10+(560-image.height)//2),
                    image.getchannel("A") if image.mode == "RGBA" else None)
        title = f"{person['name']}  /  MASTER  {person['references']['master']}"
        detail = f"{master_label(master)}   |   {digest(master)[:12]}"
        if m:
            title = f"{m['label']}  /  {m['emotion']}"
            method = "masked img2img" if m["maskHash"] else f"ref {m['referenceGuidance']}"
            detail = (f"{m['sampler']}  {m['scheduler']}   {m['steps']} steps   CFG {m['cfg']}\n"
                      f"seed {m['seed']}   denoise {m['denoise']}   {method}\n"
                      f"{m['width']} x {m['height']}   {m['modelName'].removesuffix('.safetensors')}")
        draw.text((x+14, y+576), title, fill="#ecbd72", font=ImageFont.load_default(size=20))
        draw.multiline_text((x+14, y+605), detail, fill="#e2edf0", font=ImageFont.load_default(size=15))
    if len(cards) % cols:
        x, y = len(cards) % cols * 400 + 20, board.height - 630
        draw.text((x, y), "VISUAL REVIEW", font=ImageFont.load_default(size=24), fill="#ecbd72")
        for i, label in enumerate(["Face and eye colour", "Hair shape and parting", "Outfit and emblem",
                                   "Body proportions", "Linework and shading", "Pose and expression"]):
            top = y + 80 + i * 58
            draw.rectangle((x, top, x+16, top+16), outline="#ecbd72", width=2)
            draw.text((x+30, top-3), label, font=ImageFont.load_default(size=18), fill="#e2edf0")
    target = RUNS / "Pending" / f"{args.character}-{args.command}-{uuid4().hex}.png"
    target.parent.mkdir(parents=True, exist_ok=True)
    with target.open("xb") as file:
        board.save(file, format="PNG")
    runs = [m["run"] for m, _ in results]
    asset, = publish(RUNS, [target], dict(characterId=args.character, task=args.command, runs=runs,
                       referenceId=person["references"]["master"], referenceHash=digest(master)))
    return dict(file=asset["relativePath"], assetId=asset["assetId"], runs=runs)


def master_label(data):
    image = decode(data)
    return f"{image.width} x {image.height} {image.mode}"
