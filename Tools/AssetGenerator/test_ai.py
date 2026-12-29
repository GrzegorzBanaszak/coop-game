import json
import sys
import tempfile
import unittest
from pathlib import Path
from unittest.mock import patch, AsyncMock

sys.path.insert(0, str(Path(__file__).resolve().parent))
import ai
import workflow


class Tests(unittest.IsolatedAsyncioTestCase):
    def setUp(self):
        self.graph = workflow.prepare("turbo", {"positive": "happy smile", "steps": 17})
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name)
        self.png = (ai.ROOT / "Assets/_Game/Art/Tilesets/TrainingFloorA.png").read_bytes()

    def test_mapping(self):
        self.assertIn("happy smile", self.graph["87"]["inputs"]["text"])
        self.assertEqual(self.graph["6"]["inputs"]["steps"], 17)
        self.assertEqual(self.graph["91"]["inputs"]["batch_size"], 1)

    def test_wrong_mapping(self):
        with patch.object(workflow, "read", wraps=workflow.read) as reader:
            reader.side_effect = [{"workflow": "test", "parameters": {}}, self.graph,
                                  {"steps": ["6", "WrongClass", "steps"]}]
            with self.assertRaises(ValueError):
                workflow.prepare("test", {})

    def test_unmapped(self):
        with self.assertRaises(ValueError):
            workflow.prepare("base", {"unknown": 2})

    def test_schema(self):
        schema = {"SaveImage": {"output_node": True, "input": {"required": {
            "width": ["INT", {"min": 8, "max": 1024}], "model": ["COMBO", {"options": ["ok"]}]}}}}
        inputs = {"width": 512, "model": "ok"}
        graph = {"x": {"class_type": "SaveImage", "inputs": inputs}}
        workflow.validate(graph, schema)
        for override in [{"width": 0}, {"width": 511}, {"model": "absent"}, {"width": True}]:
            with self.assertRaises(ValueError):
                workflow.validate({"x": dict(graph["x"], inputs={**inputs, **override})}, schema)

    def test_promotion(self):
        with patch.object(ai, "ROOT", self.root), patch.object(ai, "RUNS", self.root):
            (self.root / "example").mkdir()
            (self.root / "example/image.png").write_bytes(self.png)
            path = ai.promote("example", "Portraits")["asset"]
            with self.assertRaises(FileExistsError):
                ai.promote("example", "Portraits")
            self.assertEqual(Path(path).read_bytes(), self.png)
            with self.assertRaises(ValueError):
                ai.promote("../example", "Portraits")

    async def test_history(self):
        client = ai.Client(None, True)
        output = {"type": "output", "filename": "test.png", "subfolder": ""}
        history = {"id": {"status": {"completed": True}, "outputs": {"x": {"images": [output]}}}}
        client.request = AsyncMock(side_effect=[{"prompt_id": "id"}, history, self.png])
        with patch.object(ai, "RUNS", self.root / "Generated"):
            result = await client.run(self.graph, "test", 2)
        folder = self.root / ".runs" / result["run"]
        self.assertEqual(json.loads((folder / "graph.json").read_text()), self.graph)
        self.assertEqual(ai.run_file(folder, "image.png").read_bytes(), self.png)

    async def test_timeout(self):
        client = ai.Client(None, True)
        client.request = AsyncMock(side_effect=[{"prompt_id": "id"}, {}])
        with patch.object(ai, "RUNS", self.root / "Generated"), self.assertRaises(TimeoutError):
            await client.run(self.graph, "test", 0)


if __name__ == "__main__":
    unittest.main()
