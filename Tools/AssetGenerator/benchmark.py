"""One sequential, isolated nine-image comparison."""
import json
import re
from copy import copy
from datetime import datetime
from time import monotonic

from PIL import Image, ImageDraw, ImageFont
from character import digest
from consistency import plan, submit, single
from workflow import AI, read

COLUMNS = {"reference": "Base", "draft": "Turbo", "production": "Aesthetic"}


def jobs(args):
    if not args.character or any((args.profile, args.model, args.params, args.preset,
                                  args.run, args.pose, args.outfit, args.mask)):
        raise ValueError("Use benchmark --character ID without overrides")
    for row, scene in enumerate(("portrait", "tavern", "forest")):
        for profile in COLUMNS:
            a = copy(args)
            a.command = "portrait" if not row else "scene"
            a.scene, a.profile, a.expression = scene, profile, "neutral"
            job = plan(a)
            for key, node in (("positivePrompt", "87"), ("negativePrompt", "89")):
                prompt = re.sub(r"score_\d+, ", "", job.meta[key])
                job.graph[node]["inputs"]["text"] = job.meta[key] = prompt
            job.meta.update(width=1024, height=1536, seed=4100 + row, test=scene)
            job.graph["91"]["inputs"].update(width=1024, height=1536, batch_size=1)
            job.graph["6"]["inputs"]["seed"] = job.meta["seed"]
            single(job.graph, "SaveImage")["filename_prefix"] = f"Benchmarks/Anima/{scene}_{profile}"
            yield job


def board(root, results):
    image = Image.new("RGB", (1536, 2496), "#141922")
    draw = ImageDraw.Draw(image)
    font = ImageFont.load_default(size=21)
    for i, record in enumerate(results):
        x, y = i % 3 * 512, i // 3 * 832
        with Image.open(root / record["id"] / "image.png") as src:
            image.paste(src.resize((512, 768), Image.Resampling.LANCZOS), (x, y))
        t = record.get("sampling")
        label = f"{record['test'].title()}   /   Anima {COLUMNS[record['profile']]}   /   {record['steps']} steps"
        if record.get("source"):
            label += f"   /   ~{t} s"
        elif t is not None:
            label += f"   /   {t:.2f} s"
        else:
            label += f"   /   {record['total']:.2f} s total"
        draw.text((14+x, y+788), label, font=font)
    image.save(root / "comparison.png")


async def benchmark(api, args, info, version, seconds, dry):
    plans = list(jobs(args))
    for job in plans:
        await submit(api, job, info, version, seconds, True)
    if dry:
        return {"validated": len(plans)}
    if args.resume and not re.fullmatch(r"\d{8}-\d{6}", args.resume):
        raise ValueError("Invalid benchmark timestamp")
    root = AI / "Benchmarks/Anima" / (args.resume or datetime.now().strftime("%Y%m%d-%H%M%S"))
    results = []
    if args.resume:
        results = read(root / "measurements.json")
        for job, row in zip(plans, results):
            folder = root / (job.meta["test"] + "-" + job.meta["profile"])
            if (row["error"] or row["id"] != folder.name or read(folder / "graph.json") != job.graph
                    or digest((folder / "image.png").read_bytes()) != row["outputHash"]):
                raise ValueError("Incomplete or changed benchmark")
    else:
        root.mkdir(parents=True)
    remaining = plans[len(results):]
    for job in remaining[:args.limit]:
        row = dict(job.meta, error=None)
        row["id"] = row["test"] + "-" + row["profile"]
        api.benchmark_dir = root / row["id"]
        start = monotonic()
        try:
            result = await submit(api, job, info, version, seconds, False)
            row.update(prompt_id=result["prompt_id"], outputHash=result["outputHash"])
            row["serverSeconds"] = result.get("serverSeconds")
            metrics = AI / ".runs/metrics" / (result["prompt_id"] + ".json")
            if metrics.exists():
                row.update(read(metrics))
        except Exception as exc:
            row["error"] = repr(exc)
            raise
        finally:
            row["total"] = monotonic() - start
            results.append(row)
            temp = root / "measurements.tmp"
            temp.write_text(json.dumps(results, indent=2))
            temp.replace(root / "measurements.json")
        board(root, results)
    return {"directory": str(root), "images": len(results)}
