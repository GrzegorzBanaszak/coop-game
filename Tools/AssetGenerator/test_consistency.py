import sys
import tempfile
import unittest
from pathlib import Path
from types import SimpleNamespace
from unittest.mock import patch, AsyncMock

sys.path.insert(0, str(Path(__file__).resolve().parent))
from PIL import Image
import ai
import character
import consistency
from review import audit
from workflow import read, COMFY


class ConsistencyTests(unittest.IsolatedAsyncioTestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name)
        self.args = SimpleNamespace(character="elena", command="scene", scene="forest", pose=None,
                                    expression="neutral", params=None, region="mouth", mask=None,
                                    require_alpha=False, outfit=None)
        self.person = read(character.CHARACTERS / "elena.json")
        self.master = character.png(Image.new("RGBA", (64, 64), (6, 8, 2, 128)))
        self.file = self.root / "Characters/elena/References/master.png"
        self.file.parent.mkdir(parents=True)
        self.file.write_bytes(self.master)
        self.person["references"]["versions"]["v1"].update(file="elena/References/master.png", sha256=character.digest(self.master))
        self.person["masks"]["v1"] = {"size": [64, 64], "mouth": [[24, 24, 40, 40]]}
        ai.save(self.root / "Characters/elena.json", self.person)
        self.enterContext(patch.object(character, "CHARACTERS", self.root / "Characters"))
        self.enterContext(patch.object(ai, "RUNS", self.root / "Generated"))

    def test_benchmark(self):
        from benchmark import jobs
        args = self.args
        args.profile = args.model = args.preset = args.run = None
        plans = list(jobs(args))
        self.assertEqual(len(plans), 9)
        for offset in range(0, 9, 3):
            group = plans[offset:offset+3]
            for key in ("positivePrompt", "negativePrompt", "referenceHash", "seed"):
                self.assertEqual(len({p.meta[key] for p in group}), 1)
            self.assertEqual([p.meta["steps"] for p in group], [30, 10, 35])
            self.assertEqual([p.meta["cfg"] for p in group], [4.5, 1, 4.5])
            self.assertEqual(len({p.meta["modelName"] for p in group}), 3)
            for job in group:
                self.assertEqual(job.graph["91"]["inputs"],
                                 dict(width=1024, height=1536, batch_size=1))
                self.assertNotIn("score_", job.meta["positivePrompt"])

    def test_profile_overrides(self):
        self.args.profile = "draft"
        self.args.params = self.root / "params.json"
        ai.save(self.args.params, {"steps": 12, "model": "other.safetensors"})
        self.args.model = "manual.safetensors"
        job = consistency.plan(self.args)
        self.assertEqual(job.meta["modelName"], self.args.model)
        self.assertEqual(job.meta["steps"], 12)
        self.assertEqual(job.meta["sampler"], "euler")

    def test_scenes(self):
        first = consistency.plan(self.args)
        self.args.scene = "tavern"
        second = consistency.plan(self.args)
        self.assertEqual(first.master, second.master)
        self.assertNotEqual(first.meta["positivePrompt"], second.meta["positivePrompt"])
        self.assertEqual(first.meta["referenceGuidance"], 4.5)
        self.assertEqual(consistency.single(first.graph, "EmptyLatentImage")["batch_size"], 1)

    def test_bad_reference(self):
        self.file.write_bytes(b"modified")
        with self.assertRaisesRegex(ValueError, "hash mismatch"):
            consistency.plan(self.args)

    def test_no_overwrite(self):
        self.args.approved = True
        self.args.source = self.file
        self.args.version = "v2"
        self.args.origin = "manual"
        character.register(self.args)
        with self.assertRaises(FileExistsError):
            character.register(self.args)

    def test_reject_unknown_expression(self):
        self.args.expression = "missing"
        with self.assertRaises(KeyError):
            consistency.plan(self.args)

    def test_views(self):
        self.args.command = "view"
        for view in read(COMFY / "Prompts/scenes.json")["views"]:
            self.args.view = view
            self.assertEqual(consistency.plan(self.args).master, self.master)

    def test_protected(self):
        image = character.decode(self.master)
        mask = Image.new("L", image.size, 0)
        modified = image.copy()
        modified.putpixel((0, 0), (1, 2, 3, 128))
        with self.assertRaises(ValueError):
            character.outside_check(image, modified, mask)

    def test_wrong_mask(self):
        self.args.command = "expression"
        self.args.mask = self.root / "wrong.png"
        Image.new("L", (32, 32)).save(self.args.mask)
        with self.assertRaises(ValueError):
            consistency.plan(self.args)

    async def test_expression_replay(self):
        self.args.command = "expression"
        job = consistency.plan(self.args)
        self.assertEqual(job.meta["width"], 64)
        self.assertIsNone(job.meta["adapterName"])
        client = ai.Client(None, True)
        output = {"type": "output", "filename": "test.png", "subfolder": ""}
        history = {"id": {"status": {"completed": True}, "outputs": {"x": {"images": [output]}}}}
        data = character.png(Image.new("RGB", (64, 64), "white"))
        client.request = AsyncMock(side_effect=[{"prompt_id": "id"}, history, data])
        result = await client.run(job.graph, "test", 2, job)
        self.assertIn("Characters/Elena/Portraits/neutral", result["relativePath"])
        self.assertEqual(result["approvalStatus"], "generated")
        self.assertFalse(any((self.root / "Generated/Pending").iterdir()))
        folder = self.root / ".runs" / result["run"]
        meta, image = audit(folder)
        self.assertEqual(meta["approvalStatus"], "pending")
        self.assertEqual(image.getpixel((0, 0)), (6, 8, 2, 128))
        self.assertEqual(image.getchannel("A").getextrema(), (128, 128))
        self.assertEqual(consistency.replay(folder).graph, job.graph)
        ai.run_file(folder, "mask.png").write_bytes(b"changed")
        with self.assertRaises(ValueError):
            audit(folder)

    async def test_dry(self):
        client = AsyncMock()
        self.args.command = "expression"
        with patch.object(consistency, "validate"):
            await consistency.submit(client, consistency.plan(self.args), {}, "test", 3, True)
        self.assertFalse(client.mock_calls)

    async def test_no_adapter_download(self):
        client = AsyncMock()
        info = {"LoraLoader": {"input": {"required": {"lora_name": [[], {}]}}}}
        with patch.object(consistency, "validate"), self.assertRaisesRegex(ValueError, "weights"):
            await consistency.submit(client, consistency.plan(self.args), info, "test", 3, False)
        self.assertFalse(client.mock_calls)

    def test_editor_connections(self):
        editor = read(COMFY / "Editor/reference.json")
        graph = read(COMFY / "Workflows/reference.json")
        for link, source, slot, dest, index, kind in editor["links"]:
            target = next(n for n in editor["nodes"] if n["id"] == dest)
            port = target["inputs"][index]
            self.assertEqual(port["link"], link)
            self.assertEqual(graph[str(dest)]["inputs"][port["name"]], [str(source), slot])


if __name__ == "__main__":
    unittest.main()
