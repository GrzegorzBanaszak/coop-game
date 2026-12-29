// Run in Prototype Play Mode before adding gameplay.
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.SceneManagement;

if (!Application.isPlaying || SceneManager.GetActiveScene().name != "Prototype")
    throw new System.Exception("Enter Prototype Play Mode first.");
var floor = GameObject.Find("Floor").GetComponent<Tilemap>();
var walls = GameObject.Find("Walls").GetComponent<Tilemap>();
for (int x = -13; x < 13; x++)
for (int y = -7; y < 7; y++)
{
    var p = new Vector3Int(x, y, 0);
    bool edge = x == -13 || x == 12 || y == -7 || y == 6;
    if (floor.HasTile(p) == edge || walls.HasTile(p) != edge ||
        (edge ? walls : floor).GetSprite(p) == null)
        throw new System.Exception($"Invalid tile {p}");
}
var starts = new System.Collections.Generic.HashSet<Vector3>();
foreach (Transform spawn in GameObject.Find("SpawnPoints").transform)
{
    if (!floor.HasTile(floor.WorldToCell(spawn.position)) ||
        Physics2D.OverlapCircle(spawn.position, .25f) || !starts.Add(spawn.position))
        throw new System.Exception(spawn.name);
}
if (starts.Count != 4) throw new System.Exception("Expected four starts");

var previous = Physics2D.simulationMode;
var probe = new GameObject("Temporary room probe");
try
{
    Physics2D.simulationMode = SimulationMode2D.Script;
    var body = probe.AddComponent<Rigidbody2D>();
    body.gravityScale = 0;
    body.freezeRotation = true;
    probe.AddComponent<CircleCollider2D>().radius = .25f;
    void Drive(Vector2 direction, int steps)
    {
        for (int i = 0; i < steps; i++)
        {
            body.linearVelocity = direction.normalized * 4;
            if (!Physics2D.Simulate(.02f) || Mathf.Abs(body.position.x) > 11.8f ||
                Mathf.Abs(body.position.y) > 5.8f)
                throw new System.Exception($"Escape at {body.position}");
        }
    }
    foreach (var normal in new[] {Vector2.right, Vector2.up, Vector2.left, Vector2.down})
    {
        var tangent = Vector2.Perpendicular(normal);
        float limit = normal.x == 0 ? 5.75f : 11.75f;
        body.position = Vector2.zero;
        Drive(normal, 180);
        if (Mathf.Abs(Vector2.Dot(body.position, normal) - limit) > .05f)
            throw new System.Exception($"Wall {normal}: {body.position}");
        Drive(normal + tangent, 400);
        if (Mathf.Abs(Mathf.Abs(body.position.x) - 11.75f) > .05f ||
            Mathf.Abs(Mathf.Abs(body.position.y) - 5.75f) > .05f ||
            Vector2.Dot(body.position, tangent) < 0 || Vector2.Dot(body.position, normal) < 0)
            throw new System.Exception($"Corner {normal}: {body.position}");
        var corner = body.position;
        Drive(-tangent, 40);
        if (Vector2.Dot(corner - body.position, tangent) < 3)
            throw new System.Exception($"Stuck at {corner}");
    }
    return "288 floor, 76 wall tiles, 4 starts, 4 walls, 4 slides, 4 corners and exits OK";
}
finally
{
    Object.DestroyImmediate(probe);
    Physics2D.simulationMode = previous;
}
