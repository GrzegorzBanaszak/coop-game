// Unity CLI: unity command script eval --file Tools/CheckPixelScale.cs
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

if (EditorApplication.isPlayingOrWillChangePlaymode)
    throw new System.InvalidOperationException("Run in Edit Mode.");

var scene = EditorSceneManager.NewPreviewScene();
var folder = "M03_" + System.Guid.NewGuid().ToString("N");
var results = new System.Collections.Generic.List<string>();
var previous = RenderTexture.active;
try
{
    AssetDatabase.CreateFolder("Assets", folder);
    var root = new GameObject("Scale probe");
    SceneManager.MoveGameObjectToScene(root, scene);
    var grid = root.AddComponent<Grid>();
    grid.cellLayout = GridLayout.CellLayout.Rectangle;
    grid.cellSize = new Vector3(1, 1, 0);
    var cameraObject = new GameObject("Probe camera");
    SceneManager.MoveGameObjectToScene(cameraObject, scene);
    var cam = cameraObject.AddComponent<Camera>();
    cam.enabled = false;
    cam.scene = scene;
    cam.orthographic = true;
    cam.clearFlags = CameraClearFlags.SolidColor;
    cam.backgroundColor = Color.black;
    cam.allowMSAA = false;
    cam.allowHDR = false;
    var pp = cameraObject.AddComponent<PixelPerfectCamera>();
    pp.assetsPPU = 16;
    pp.refResolutionX = 480;
    pp.refResolutionY = 270;
    pp.gridSnapping = PixelPerfectCamera.GridSnapping.PixelSnapping;
    var renderer = root.AddComponent<SpriteRenderer>();

    foreach (int size in new[] {16, 32})
    {
        string path = $"Assets/{folder}/Probe{size}.png";
        var source = new Texture2D(size, size);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                source.SetPixel(x, y, (x+y)%2 == 0 ? Color.red : Color.green);
        System.IO.File.WriteAllBytes(path, source.EncodeToPNG());
        Object.DestroyImmediate(source);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 16;
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        renderer.sprite = sprite;
        var span = grid.CellToLocal(new Vector3Int(size/16, size/16, 0));
        if ((Vector2)sprite.bounds.size != (Vector2)span || sprite.pixelsPerUnit != 16 ||
            sprite.texture.filterMode != FilterMode.Point || sprite.texture.mipmapCount != 1 ||
            UnityEngine.Experimental.Rendering.GraphicsFormatUtility.IsCompressedFormat(sprite.texture.graphicsFormat))
            throw new System.Exception($"Import mismatch: {sprite.bounds.size}, {span}");

        foreach (int zoom in new[] {1, 4})
        {
            int w = 480*zoom, h = 270*zoom;
            var rt = RenderTexture.GetTemporary(w, h, 24);
            var frame = new Texture2D(w, h, TextureFormat.RGBA32, false);
            try
            {
                cam.targetTexture = rt;
                foreach (float step in new[] {0f, .25f, .75f, 1f, 1.75f})
                {
                    cam.transform.position = new Vector3(step/16, -step/16, -10);
                    cam.Render();
                    RenderTexture.active = rt;
                    frame.ReadPixels(new Rect(0, 0, w, h), 0, 0, false);
                    var pixels = frame.GetPixels32();
                    int dx = Mathf.RoundToInt(step);
                    int left = w/2 - (size/2 + dx)*zoom;
                    int bottom = h/2 - (size/2 - dx)*zoom;
                    int errors = 0;
                    // Include a black border to catch shifts and bleeding.
                    for (int y = -zoom; y < (size+1)*zoom; y++)
                    for (int x = -zoom; x < (size+1)*zoom; x++)
                    {
                        var c = pixels[(bottom+y)*w + left+x];
                        bool inside = x >= 0 && y >= 0 && x < size*zoom && y < size*zoom;
                        bool red = (x/zoom + y/zoom)%2 == 0;
                        if (c.r != (inside && red ? 255 : 0) ||
                            c.g != (inside && !red ? 255 : 0) || c.b != 0) errors++;
                    }
                    if (errors != 0 || pp.pixelRatio != zoom)
                        throw new System.Exception($"{size}px {w}x{h} step={step} ratio={pp.pixelRatio} ortho={cam.orthographicSize} errors={errors} center={pixels[h/2*w+w/2]}");
                }
                results.Add($"{size}px {sprite.texture.graphicsFormat}, {span}, {w}x{h}, ratio={pp.pixelRatio}, 5 frames OK");
            }
            finally
            {
                RenderTexture.active = previous;
                cam.targetTexture = null;
                RenderTexture.ReleaseTemporary(rt);
                Object.DestroyImmediate(frame);
            }
        }
    }
}
finally
{
    EditorSceneManager.ClosePreviewScene(scene);
    if (!AssetDatabase.DeleteAsset("Assets/" + folder))
        throw new System.Exception("Check temporary folder " + folder);
}
return results.ToArray();
