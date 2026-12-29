import sys
import tempfile
import unittest
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

from PIL import Image

sys.path.insert(0, str(Path(__file__).resolve().parent))
from assets import Catalog, checksum, run_file, write_json
from organize import organize, publish, rollback
from workflow import read


class CatalogTests(unittest.TestCase):
    def setUp(self):
        tmp = tempfile.TemporaryDirectory()
        self.addCleanup(tmp.cleanup)
        self.cat = Catalog(Path(tmp.name) / "AI")
        self.cat.characters.mkdir(parents=True)
        write_json(self.cat.characters/"elena.json",
                   dict(name="Elena", expressions={"happy": "", "sad": ""}, outfits={"winter": {}}))

    def image(self, name):
        path = self.cat.generated / name
        path.parent.mkdir(parents=True, exist_ok=True)
        Image.new("RGB", (20, 32), "blue").save(path)
        return path

    def publish(self, name, **extra):
        asset, = publish(self.cat.generated, [self.image("Pending/"+name+".png")],
                         dict(characterId="elena", task="expression", emotion="happy") | extra)
        return asset

    def test_routes(self):
        for i, (extra, folder) in enumerate([
            ({}, "Portraits/happy/elena_portrait_happy"),
            (dict(task="scene", label="tavern"), "Scenes/Tavern/elena_scene_tavern"),
            (dict(task="outfit", outfit="winter"), "Outfits/winter/elena_outfit_winter"),
            (dict(task="view", label="side"), "CharacterSheets/elena_sheet_side"),
            (dict(task="compare"), "Comparisons/elena_comparison_contact"),
        ]):
            m = self.publish(str(i), **extra)
            self.assertEqual(m["relativePath"], "AI/Characters/Elena/"+folder+"_v001.png")
            self.assertEqual(read(self.cat.path(m["relativePath"]).with_suffix(".json")), m)
        self.assertFalse((self.cat.home("elena")/"Approved").exists())

    def test_non_character(self):
        for kind, dest in [("item", "Items/sword"), ("environment", "Environments/sword"), ("ui", "UI")]:
            asset, = publish(self.cat.generated, [self.image("Pending/sample.jpg")],
                             dict(assetType=kind, ownerId="sword", variant="large"))
            self.assertTrue(asset["relativePath"].startswith("AI/"+dest+"/"))
            self.assertTrue(asset["relativePath"].endswith(".jpg"))

    def test_concurrent(self):
        with ThreadPoolExecutor(max_workers=5) as pool:
            records = list(pool.map(self.publish, map(str, range(8))))
        self.assertEqual(sorted(m["version"] for m in records), list(range(1, 9)))
        index = read(self.cat.home("elena")/"assets.index.json")
        self.assertEqual(len(index["assets"]), 8)
        self.assertEqual(index["latest"]["elena/portrait/happy"]["version"], 8)
        self.assertEqual(index["missing"]["portrait"], ["sad"])

    def test_reserved_version(self):
        m = self.publish("one")
        target = self.cat.path(m["relativePath"])
        target = target.with_name(target.name.replace("001", "002"))
        target.write_bytes(b"private")
        with self.assertRaises(ValueError):
            self.publish("two")
        self.assertEqual(target.read_bytes(), b"private")
        self.assertTrue(self.cat.index("elena")["broken"])

    def test_approval(self):
        first = self.publish("first")
        second = self.publish("second")
        self.cat.status(first["assetId"], "pending_review")
        approved = [self.cat.status(m["assetId"], "approved") for m in (first, second)]
        self.assertNotEqual(approved[0]["approvedPath"], approved[1]["approvedPath"])
        for m in approved:
            self.assertEqual(checksum(self.cat.path(m["approvedPath"])), m["fileHash"])
        self.assertEqual(len(self.cat.index("elena")["approved"]), 2)

    def test_index_rebuild(self):
        m = self.publish("one")
        index = self.cat.home("elena")/"assets.index.json"
        index.unlink()
        self.cat.index("elena", True)
        self.assertEqual(read(index)["assets"][0]["assetId"], m["assetId"])
        self.cat.path(m["relativePath"]).write_bytes(b"broken")
        self.assertTrue(self.cat.index("elena")["broken"])

    def test_migration(self):
        for run in ("r1", "r2"):
            file = self.image(run+"/image.png")
            self.image(run+"/mask.png")
            write_json(file.parent/"result.json", dict(run=run, characterId="elena", task="expression",
                                                       emotion="happy", outputHash=checksum(file)))
        self.image("unknown.png")
        before = {p: checksum(p) for p in self.cat.generated.rglob("*") if p.is_file()}
        dry = organize(self.cat, True)
        self.assertEqual(dry["found"], 5)
        self.assertEqual(dry["unassigned"], 1)
        self.assertTrue(all(p.exists() for p in before))
        result = organize(self.cat, False)
        self.assertEqual(result["targets"], dry["targets"])
        self.assertEqual(result["unique"], 4)
        self.assertEqual(organize(self.cat, False)["found"], 0)
        self.assertEqual(run_file(self.cat.archive/"r1", "mask.png"), run_file(self.cat.archive/"r2", "mask.png"))
        rollback(self.cat, result["manifest"])
        self.assertEqual({p: checksum(p) for p in before}, before)
        self.assertEqual(organize(self.cat, False)["found"], 5)

    def test_rollback_conflict(self):
        file = self.image("unknown.png")
        report = organize(self.cat, False)
        file.write_bytes(b"new")
        with self.assertRaises(ValueError):
            rollback(self.cat, report["manifest"])
        self.assertEqual(file.read_bytes(), b"new")

    def test_invalid_paths(self):
        for bad in ("..", "C:/bad", "../x", "NUL", "a\\b"):
            with self.assertRaises(ValueError):
                self.cat.route(dict(characterId="elena", assetType="scene", variant=bad))
        with self.assertRaises(ValueError):
            self.cat.path("AI/../../outside.png")


if __name__ == "__main__":
    unittest.main()
