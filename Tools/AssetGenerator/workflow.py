import json
import math
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
AI = ROOT / "AI"
COMFY = AI / "ComfyUI"
RUNS = AI / "Generated"


def read(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def named(folder, name):
    if not re.fullmatch(r"[a-zA-Z0-9_-]+", name):
        raise ValueError(f"Invalid identifier: {name}")
    return folder / name


def definition(folder, name):
    return read(named(folder, name).with_suffix(".json"))


def prepare(preset, overrides):
    spec = definition(COMFY / "Presets", preset)
    path = named(COMFY / "Workflows", spec["workflow"])
    graph = read(path.with_suffix(".json"))
    mapping = read(path.with_suffix(".map.json"))
    values = spec["parameters"].copy()
    values.update(overrides)
    for key, (node, kind, field) in mapping.items():
        target = graph[node]
        if target["class_type"] != kind or isinstance(target["inputs"][field], list):
            raise ValueError(f"Invalid mapping: {key}")
        if key in values:
            target["inputs"][field] = values.pop(key)
    if values:
        raise ValueError(f"Unmapped parameters: {list(values)}")
    for node in graph.values():
        if node["class_type"] in ("KSampler", "KSamplerAdvanced", "FaceDetailer", "DetailerForEachPipe"):
            for key in ("steps", "cfg", "sampler", "scheduler"):
                field = "sampler_name" if key == "sampler" else key
                if key in overrides and field in node["inputs"]:
                    if isinstance(node["inputs"][field], list):
                        raise ValueError(f"Map linked sampler input: {field}")
                    node["inputs"][field] = overrides[key]
    return graph


def options(rule):
    if isinstance(rule[0], list):
        return rule[0]
    return rule[1].get("options") if len(rule) > 1 else None


def validate(graph, info, pending_images=()):
    if "nodes" in graph:
        raise ValueError("Export the API graph, not editor JSON")
    outputs = []
    for node, entry in graph.items():
        kind, inputs = entry["class_type"], entry["inputs"]
        if kind not in info:
            raise ValueError(f"Missing node: {kind}")
        if info[kind].get("output_node"):
            outputs.append(kind)
        schema = info[kind]["input"]
        required = schema.get("required", {})
        allowed = {**required, **schema.get("optional", {})}
        if required.keys() - inputs.keys() or inputs.keys() - allowed.keys():
            raise ValueError(f"{node} {kind}: missing or unknown inputs")
        for field, value in inputs.items():
            rule = allowed[field]
            label = f"{node} {kind}.{field}"
            if isinstance(value, list):
                source, slot = value
                types = info[graph[source]["class_type"]]["output"]
                if type(slot) != int or not 0 <= slot < len(types) or types[slot] != rule[0]:
                    raise ValueError(f"{label}: broken link")
                continue
            choices = options(rule)
            limits = rule[1] if len(rule) > 1 else {}
            if kind == "LoadImage" and field == "image" and value in pending_images:
                continue
            if choices is not None:
                if value not in choices:
                    raise ValueError(f"{label}: unavailable {value}")
            elif rule[0] in ("INT", "FLOAT"):
                if (type(value) not in (int, float) or not math.isfinite(value)
                        or rule[0] == "INT" and type(value) != int
                        or not limits.get("min", -math.inf) <= value <= limits.get("max", math.inf)):
                    raise ValueError(f"{label}: invalid number")
            elif rule[0] == "STRING":
                if not isinstance(value, str) or field == "text" and not value.strip():
                    raise ValueError(f"{label}: supply prompt text")
            elif rule[0] != "BOOLEAN" or type(value) != bool:
                raise ValueError(f"{label}: expected link or supported scalar")
            if field == "batch_size" and value != 1:
                raise ValueError("Only batch 1 supported")
            if field in ("width", "height") and value % 8:
                raise ValueError("Dimensions must be multiples of 8")
    if outputs != ["SaveImage"]:
        raise ValueError("Expected one SaveImage output")
