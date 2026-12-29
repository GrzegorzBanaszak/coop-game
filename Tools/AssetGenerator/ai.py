import argparse
import asyncio
import io
import json
import shutil
import sys
import uuid
from pathlib import Path

import aiohttp
from PIL import Image

# Portable Python isolates sys.path via python._pth.
sys.path.insert(0, str(Path(__file__).resolve().parent))
from workflow import COMFY, ROOT, RUNS, named, options, prepare, read, validate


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
    source = named(RUNS, run) / "image.png"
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

    async def run(self, graph, version, seconds):
        run = uuid.uuid4().hex
        folder = RUNS / run
        folder.mkdir(parents=True)
        save(folder / "graph.json", graph)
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
                    await asyncio.sleep(2)
                record = history[pid]
                if not record["status"]["completed"]:
                    raise ValueError(str(record["status"])[:900])
                image, = [i for out in record["outputs"].values()
                          for i in out.get("images", []) if i["type"] == "output"]
                data = await self.request("view", params={k: image[k] for k in ("filename", "type", "subfolder")})
                meta.update(size=check_png(data), output=image)
                with (folder / "image.png").open("xb") as file:
                    file.write(data)
                save(folder / "result.json", meta)
                return meta
        except TimeoutError:
            raise TimeoutError(f"Check queue before retrying: {pid} ({run})")


async def execute(args):
    if args.command == "workflows":
        return {d: [p.stem for p in (COMFY / d).glob("*.json") if not p.name.endswith(".map.json")]
                for d in ("Presets", "Workflows")}
    if args.command == "promote":
        if not args.approved or not args.category or not args.run:
            raise ValueError("Requires --approved --category and --run")
        return promote(args.run, args.category)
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
        if args.run:
            if args.command not in ("validate", "generate") or args.character or args.params or args.preset:
                raise ValueError("Use --run alone with validate or generate")
            graph = read(named(RUNS, args.run) / "graph.json")
        else:
            if args.command == "portrait" and not args.character:
                raise ValueError("Missing --character")
            graph = prepare(args.preset or cfg["preset"], args.character, args.expression,
                            read(args.params) if args.params else {})
        validate(graph, info)
        if args.command == "validate":
            return {"valid": True, "nodes": len(graph)}
        return await api.run(graph, version, int(cfg["timeout"]))


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("command", choices="status models workflows queue validate portrait generate promote".split())
    parser.add_argument("--json", action="store_true")
    parser.add_argument("--preset")
    parser.add_argument("--character")
    parser.add_argument("--expression", default="neutral")
    parser.add_argument("--params", type=Path)
    parser.add_argument("--run")
    parser.add_argument("--category", choices="Portraits Illustrations Backgrounds Loading Concept".split())
    parser.add_argument("--approved", action="store_true")
    args = parser.parse_args()
    try:
        print(json.dumps(asyncio.run(execute(args)), indent=None if args.json else 2))
    except Exception as error:
        message = f"{type(error).__name__}: {error}"
        print(json.dumps({"error": message}) if args.json else message, file=sys.stderr)
        sys.exit(1)
