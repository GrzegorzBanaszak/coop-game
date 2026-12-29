import argparse
import asyncio
import io
import json
import shutil
import sys
import uuid
from time import monotonic
from pathlib import Path

import aiohttp
from PIL import Image

# Portable Python isolates sys.path via python._pth.
sys.path.insert(0, str(Path(__file__).resolve().parent))
from workflow import COMFY, ROOT, RUNS, options, prepare, read, validate
from character import character, digest, register
from consistency import plan, replay, submit, profile_params
from assets import Catalog, STATES, run_file, run_folder, token
from organize import organize, publish, rollback


def save(path, data):
    with path.open("x", encoding="utf-8") as file:
        json.dump(data, file, indent=2, ensure_ascii=False)


def check_png(data):
    with Image.open(io.BytesIO(data), formats=["PNG"]) as image:
        image.verify()
    with Image.open(io.BytesIO(data)) as image:
        image.load()
        return image.size


def promote(run, category):
    source = run_file(run_folder(RUNS, run), "image.png")
    if source.with_suffix(".json").exists():
        record = read(source.with_suffix(".json"))
        if record.get("approvalStatus") != "approved" or record["fileHash"] != digest(source.read_bytes()):
            raise ValueError("Approve the verified version with assets:approve before promoting")
    check_png(source.read_bytes())
    folder = ROOT / "Assets/_Game/Art" / category
    folder.mkdir(parents=True, exist_ok=True)
    target = folder / (run + ".png")
    with source.open("rb") as src, target.open("xb") as dst:
        shutil.copyfileobj(src, dst)
    return {"asset": str(target)}


class Client:
    def __init__(self, session, quiet):
        self.session = session
        self.quiet = quiet

    async def request(self, path, method="GET", **kwargs):
        async with self.session.request(method, "/api/" + path, allow_redirects=False, **kwargs) as r:
            if r.status != 200:
                raise ValueError(f"{path} HTTP {r.status}: {(await r.text())[:800]}")
            return await r.read() if path == "view" else await r.json()

    async def queue(self):
        data = await self.request("queue")
        return {key: [item[1] for item in data[key]] for key in ("queue_running", "queue_pending")}

    async def upload(self, filename, data):
        form = aiohttp.FormData()
        form.add_field("image", data, filename=filename, content_type="image/png")
        response = await self.request("upload/image", "POST", data=form)
        if response["name"] != filename or response["subfolder"]:
            raise ValueError("Unexpected upload name")
        actual = await self.request("view", params={"filename": filename, "type": "input"})
        if digest(actual) != digest(data):
            raise ValueError("Uploaded input mismatch")

    async def run(self, graph, version, seconds, job=None, routing=None):
        run = uuid.uuid4().hex
        bench = getattr(self, "benchmark_dir", None)
        folder = bench or RUNS / "Pending" / run
        folder.mkdir(parents=True)
        save(folder / "graph.json", graph)
        if job:
            job.meta["graphHash"] = digest((folder / "graph.json").read_bytes())
            save(folder / "plan.json", job.meta)
            if job.mask:
                (folder / "mask.png").write_bytes(job.mask)
        start = monotonic()
        result = await self.request("prompt", "POST", json={"prompt": graph, "client_id": run})
        pid = result["prompt_id"]
        meta = dict(run=run, prompt_id=pid, version=version)
        save(folder / "job.json", meta)
        try:
            async with asyncio.timeout(seconds):
                while True:
                    history = await self.request("history/" + pid)
                    if pid in history:
                        break
                    if not self.quiet:
                        print(pid, await self.queue(), file=sys.stderr)
                    await asyncio.sleep(0.2 if bench else 2)
                record = history[pid]
                if bench:
                    events = dict(record["status"]["messages"])
                    if "execution_success" in events:
                        meta["serverSeconds"] = (events["execution_success"]["timestamp"]
                                                 - events["execution_start"]["timestamp"]) / 1000
                if not record["status"]["completed"]:
                    raise ValueError(str(record["status"])[:900])
                image, = [i for out in record["outputs"].values()
                          for i in out.get("images", []) if i["type"] == "output"]
                data = await self.request("view", params={k: image[k] for k in ("filename", "type", "subfolder")})
                if job:
                    data = job.finalize(data)
                    meta.update(job.meta, generationTime=round(monotonic()-start, 3), outputHash=digest(data))
                meta.update(size=check_png(data), output=image)
                with (folder / "image.png").open("xb") as file:
                    file.write(data)
                save(folder / "result.json", meta)
                if bench:
                    return meta
                files = [folder / "image.png"]
                if job and job.mask:
                    files.append(folder / "mask.png")
                asset = next(m for m in publish(RUNS, files, routing) if m["assetType"] != "mask")
                meta.update(assetId=asset["assetId"], relativePath=asset["relativePath"],
                            approvalStatus=asset["approvalStatus"])
                return meta
        except TimeoutError:
            raise TimeoutError(f"Check queue before retrying: {pid} ({run})")


def execute(args):
    if getattr(args, "resume", None) and args.command != "benchmark":
        raise ValueError("--resume requires benchmark")
    if getattr(args, "limit", None) == 9 and args.command != "benchmark":
        raise ValueError("Only benchmark supports nine images")
    if args.command.startswith("assets:"):
        cat = Catalog(RUNS.parent)
        action = args.command.split(":")[1]
        if args.dry_run and action != "organize":
            raise ValueError("Use --dry-run with assets:organize")
        if action == "organize":
            return organize(cat, args.dry_run)
        if action == "rollback":
            if not args.manifest:
                raise ValueError("Supply --manifest")
            return rollback(cat, args.manifest)
        if action in ("approve", "status"):
            if not args.asset or action == "status" and not args.state:
                raise ValueError("Supply --asset and a target state")
            return cat.status(args.asset, "approved" if action == "approve" else args.state)
        with cat.lock():
            if action == "reindex":
                return {who: cat.index(who, True) for who in ([args.character] if args.character else cat.people())}
            result = cat.index(args.character)
            if action == "missing":
                if not args.character:
                    raise ValueError("Supply --character")
                return result["missing"]
            if action == "validate" and result["broken"]:
                raise ValueError(result["broken"])
            return result
    if args.dry_run and args.command in ("promote", "register", "sheet", "compare"):
        raise ValueError("Dry run applies to generation only")
    if args.command == "register":
        return register(args)
    if args.command == "character":
        return character(args.character)["references"]
    if args.command in ("report", "compare", "sheet"):
        from review import review
        return review(args)
    if args.command == "workflows":
        return {d: [p.stem for p in (COMFY / d).glob("*.json") if not p.name.endswith(".map.json")]
                for d in ("Presets", "Workflows")}
    if args.command == "promote":
        if not args.approved or not args.category or not args.run:
            raise ValueError("Requires --approved --category and --run")
        return promote(args.run, args.category)
    if args.asset_type:
        if args.command != "generate" or args.character or args.run:
            raise ValueError("Use --asset-type with generic generate")
        token(args.variant)
        if args.asset_type != "ui":
            token(args.owner)
    if args.character and args.command in ("generate", "portrait", "view", "scene", "expression"):
        cat = Catalog(RUNS.parent)
        with cat.lock():
            if cat.index(args.character)["broken"]:
                raise ValueError("Fix broken assets before generation")
    return asyncio.run(remote(args))


async def remote(args):
    config = Path(__file__).with_name("config.local.json")
    cfg = read(config if config.exists() else config.with_name("config.example.json"))
    url = f"http://127.0.0.1:{int(cfg['port'])}"
    async with aiohttp.ClientSession(url, timeout=aiohttp.ClientTimeout(total=30)) as session:
        api = Client(session, args.json)
        stats = await api.request("system_stats")
        version = stats["system"]["comfyui_version"]
        if args.command == "status":
            async with session.ws_connect("/api/ws", receive_timeout=10) as ws:
                event = await ws.receive_json()
            return dict(server=url, version=version, websocket=event["type"], device=stats["devices"][0]["name"])
        if args.command == "queue":
            return await api.queue()
        info = await api.request("object_info")
        if args.command == "models":
            return {kind: options(info[kind]["input"]["required"][field])
                    for kind, field in [("UNETLoader", "unet_name"), ("CLIPLoader", "clip_name"),
                                        ("VAELoader", "vae_name"), ("LoraLoader", "lora_name"),
                                        ("CheckpointLoaderSimple", "ckpt_name"), ("UpscaleModelLoader", "model_name")]
                    if kind in info}
        seconds = args.timeout if args.timeout is not None else int(cfg["timeout"])
        if seconds < 1:
            raise ValueError("Timeout must be positive")
        dry = args.dry_run or args.command == "validate" or args.limit == 0
        if args.command == "benchmark":
            from benchmark import benchmark
            return await benchmark(api, args, info, version, seconds, dry)
        routing = {}
        if args.run:
            if args.command not in ("validate", "generate") or args.character or args.params or args.preset or args.profile or args.model:
                raise ValueError("Use --run alone with validate or generate")
            folder = run_folder(RUNS, args.run)
            if (folder / "plan.json").exists():
                return await submit(api, replay(folder), info, version, seconds, dry)
            graph = read(folder / "graph.json")
            if (folder / "files.json").exists():
                previous = read(run_file(folder, "image.png").with_suffix(".json"))
                routing = {key: previous.get(key) for key in ("characterId", "assetType", "ownerId",
                           "variant", "expressionId", "outfitId", "sceneId")}
        elif args.character or args.command in ("portrait", "expression", "scene", "view"):
            if not args.character or args.preset:
                raise ValueError("Character jobs require --character and use dedicated presets")
            return await submit(api, plan(args), info, version, seconds, dry)
        else:
            graph = prepare(args.preset or cfg["preset"], profile_params(args))
        if any(node["class_type"] in ("AnimaRefAdapter", "SetLatentNoiseMask") for node in graph.values()):
            raise ValueError("Reference workflows require --character or a complete replay plan")
        validate(graph, info)
        if dry:
            return {"valid": True, "nodes": len(graph)}
        if args.asset_type:
            routing = dict(assetType=args.asset_type, ownerId=args.owner, variant=args.variant)
        return await api.run(graph, version, seconds, routing=routing)


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("command", choices=("status models workflows queue validate portrait generate promote "
                                           "register character expression scene view sheet compare report benchmark "
                                           "assets:list assets:organize assets:validate assets:reindex assets:missing "
                                           "assets:approve assets:status assets:rollback").split())
    parser.add_argument("--asset")
    parser.add_argument("--state", choices=STATES)
    parser.add_argument("--manifest")
    parser.add_argument("--asset-type", choices=["environment", "item", "ui"])
    parser.add_argument("--owner")
    parser.add_argument("--variant", default="default")
    parser.add_argument("--json", action="store_true")
    parser.add_argument("--preset")
    parser.add_argument("--profile", type=str.lower, choices=["draft", "production", "reference"])
    parser.add_argument("--model")
    parser.add_argument("--resume", help="Benchmark timestamp with completed rows only")
    parser.add_argument("--character")
    parser.add_argument("--expression", "--emotion", default="neutral")
    parser.add_argument("--scene")
    parser.add_argument("--pose")
    parser.add_argument("--view")
    parser.add_argument("--outfit")
    parser.add_argument("--region", choices="eyes eyebrows face mouth".split(), default="face")
    parser.add_argument("--mask", type=Path)
    parser.add_argument("--require-alpha", action="store_true")
    parser.add_argument("--source", type=Path)
    parser.add_argument("--version")
    parser.add_argument("--origin")
    parser.add_argument("--dry-run", action="store_true")
    parser.add_argument("--limit", type=int, choices=[0, 1, 9])
    parser.add_argument("--timeout", type=int)
    parser.add_argument("--runs", nargs="+")
    parser.add_argument("--params", type=Path)
    parser.add_argument("--run")
    parser.add_argument("--category", choices="Portraits Illustrations Backgrounds Loading Concept".split())
    parser.add_argument("--approved", action="store_true")
    args = parser.parse_args()
    try:
        print(json.dumps(execute(args), indent=None if args.json else 2))
    except Exception as error:
        message = f"{type(error).__name__}: {error}"
        print(json.dumps({"error": message}) if args.json else message, file=sys.stderr)
        sys.exit(1)
