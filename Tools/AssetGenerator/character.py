"""Versioned reference manifests and deterministic portrait masks."""
from hashlib import sha256
from io import BytesIO
import re

from PIL import Image, ImageChops, ImageDraw, ImageFilter

from workflow import AI, COMFY, definition, named

CHARACTERS = AI / "Characters"


def digest(data):
    return sha256(data).hexdigest()


def png(image):
    buffer = BytesIO()
    image.save(buffer, "PNG")
    return buffer.getvalue()


def decode(data):
    with Image.open(BytesIO(data), formats=["PNG"]) as image:
        image.load()
        if image.mode not in ("RGB", "RGBA"):
            raise ValueError("Expected RGB or RGBA reference/output")
        return image.copy()


def strings(values):
    if not values or not all(isinstance(s, str) and s.strip() for s in values):
        raise ValueError("Expected non-empty strings")


def character(key):
    person = definition(CHARACTERS, key)
    if person["id"] != key:
        raise ValueError("Character id mismatch")
    identity = person["identity"]
    strings([person["name"], person["role"], person["style"],
             *(identity[k] for k in ("ageGroup", "hairColor", "hairStyle", "eyeColor", "face"))])
    if not isinstance(identity["features"], list):
        raise ValueError("Invalid features")
    strings(identity["features"])
    if not person["palette"] or not all(re.fullmatch("#[0-9a-fA-F]{6}", s) for s in person["palette"]):
        raise ValueError("Invalid palette")
    if not person["outfits"] or "neutral" not in person["expressions"]:
        raise ValueError("Missing outfit or expression")
    strings(person["expressions"].values())
    for outfit in person["outfits"].values():
        for field in ("items", "equipment"):
            if not isinstance(outfit[field], list):
                raise ValueError(field)
        strings(outfit["items"] + outfit["equipment"])
    gen = person["generation"]
    for field in ("width", "height", "seed", "steps"):
        if type(gen[field]) != int or gen[field] < int(field != "seed"):
            raise ValueError(field)
    for field in ("width", "height"):
        if gen[field] % 16:
            raise ValueError("Anima needs multiples of 16")
    strings([gen["sampler"], gen["scheduler"]])
    for key in ("cfg", "referenceGuidance", "referenceMegapixels"):
        if type(gen[key]) not in (int, float) or not 0 < gen[key] <= 100:
            raise ValueError(key)
    refs = person["references"]
    if not isinstance(refs["additional"], list):
        raise ValueError("Invalid reference list")
    versions = [refs["master"], *refs["additional"]]
    strings(versions)
    if len(set(versions)) != len(versions):
        raise ValueError("Duplicate reference")
    for version in versions:
        reference(person, version)
    return person


def reference(person, version=None):
    refs = person["references"]
    version = version or refs["master"]
    record = refs["versions"][version]
    strings([version, record["origin"], record["file"]])
    path = (CHARACTERS / record["file"]).resolve()
    root = named(CHARACTERS, person["id"]) / "References"
    if not path.is_relative_to(root.resolve()) or record["approved"] is not True:
        raise ValueError("Unapproved or external reference")
    data = path.read_bytes()
    if digest(data) != record["sha256"]:
        raise ValueError(f"Reference hash mismatch: {version}")
    decode(data)
    return data


def register(args):
    # Produce a manifest entry for explicit review, never edit an existing master.
    if not args.approved or not args.origin or not args.source or not args.version:
        raise ValueError("Require --approved --origin --source --version")
    person = definition(CHARACTERS, args.character)
    if args.version in person["references"]["versions"]:
        raise ValueError("Version already registered")
    folder = named(CHARACTERS, args.character) / "References"
    target = named(folder, args.version).with_suffix(".png")
    data = args.source.read_bytes()
    decode(data)
    folder.mkdir(exist_ok=True, parents=True)
    with target.open("xb") as file:
        file.write(data)
    return {args.version: dict(file=target.relative_to(CHARACTERS).as_posix(), origin=args.origin,
                               sha256=digest(data), approved=True)}


def mask_for(person, size, region, path):
    if path:
        with Image.open(path, formats=["PNG"]) as source:
            mask = source.convert("L")
    else:
        layout = person["masks"][person["references"]["master"]]
        mask = Image.new("L", tuple(layout["size"]))
        for box in layout[region]:
            ImageDraw.Draw(mask).ellipse(box, fill=255)
        mask = mask.filter(ImageFilter.GaussianBlur(min(6, min(size) / 100)))
    if mask.size != size or mask.getextrema() != (0, 255):
        raise ValueError("Mask must match master with black protected and white editable regions")
    return mask


def composite(original, generated, mask):
    if original.size != generated.size or mask.size != original.size:
        raise ValueError("Expression dimensions changed")
    result = Image.composite(generated.convert("RGB"), original.convert("RGB"), mask)
    if original.mode == "RGBA":
        result.putalpha(original.getchannel("A"))
    outside_check(original, result, mask)
    return result


def outside_check(original, result, mask):
    if original.mode != result.mode or original.size != result.size:
        raise ValueError("Mode or size mismatch")
    diff = ImageChops.difference(original, result)
    protected = mask.point(lambda p: 255 if not p else 0)
    if any(ImageChops.multiply(channel, protected).getbbox() for channel in diff.split()):
        raise ValueError("Pixels outside mask changed")
    if result.mode == "RGBA" and diff.getchannel("A").getbbox():
        raise ValueError("Alpha changed")
    if not diff.convert("RGB").getbbox():
        raise ValueError("No visible change")


def prompts(person, emotion, outfit, pose, scene, expression=False):
    style = definition(COMFY / "Prompts", "scenes")["style"]
    identity = person["identity"]
    outfit = person["outfits"][outfit]
    positive = ", ".join([style, person["style"], identity["ageGroup"], person["role"],
                          identity["hairColor"] + " hair", identity["hairStyle"],
                          identity["eyeColor"] + " eyes", identity["face"], *identity["features"],
                          *outfit["items"], *outfit["equipment"], pose, scene,
                          person["expressions"][emotion]])
    negative = definition(COMFY / "Prompts", "portrait")["negative"]
    if not expression:
        negative = negative.replace("complex background, ", "")
    if emotion in ("angry", "sad", "scared"):
        negative += ", smiling, happy"
    return positive, negative
