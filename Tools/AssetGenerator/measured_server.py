"""Local benchmark server for ComfyUI Portable 0.50.0. Run from Portable."""
import json
import re
import sys
from pathlib import Path
from time import perf_counter

out = Path(__file__).resolve().parents[2] / "AI/.runs/metrics"
out.mkdir(parents=True, exist_ok=True)
sys.path.insert(0, str(Path("ComfyUI").resolve()))
sys.argv = ["ComfyUI/main.py", "--listen", "127.0.0.1", "--port", "8188",
            "--disable-auto-launch", "--disable-all-custom-nodes",
            "--whitelist-custom-nodes", "ComfyUI-Anima-Ref-Adapter"]
import main
import torch
import nodes
import execution
import comfy.model_management as memory

metrics = {}


def timed(owner, name, key):
    original = getattr(owner, name)

    def call(*args, **kwargs):
        torch.cuda.synchronize()
        start = perf_counter()
        before = metrics.get("loadGPU", 0)
        try:
            return original(*args, **kwargs)
        finally:
            torch.cuda.synchronize()
            elapsed = perf_counter() - start
            if key == "sampling":
                elapsed -= metrics.get("loadGPU", 0) - before
            metrics[key] = metrics.get(key, 0) + elapsed
    setattr(owner, name, call)


execute = execution.PromptExecutor.execute_async


async def measured(self, prompt, prompt_id, *args, **kwargs):
    metrics.clear()
    torch.cuda.reset_peak_memory_stats()
    try:
        return await execute(self, prompt, prompt_id, *args, **kwargs)
    finally:
        metrics["peakAllocatedMiB"] = torch.cuda.max_memory_allocated() / 2**20
        if re.fullmatch(r"[a-zA-Z0-9_-]+", str(prompt_id)):
            path = out / (str(prompt_id) + ".json")
            path.write_text(json.dumps(metrics))


timed(nodes.UNETLoader, "load_unet", "loadUNet")
timed(memory, "load_models_gpu", "loadGPU")
timed(nodes, "common_ksampler", "sampling")
execution.PromptExecutor.execute_async = measured
loop, server, start = main.start_comfyui()
loop.run_until_complete(start())
