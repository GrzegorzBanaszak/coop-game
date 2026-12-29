using UnityEngine;
using UnityEngine.Rendering;

namespace Coop
{
    [RequireComponent(typeof(Camera))]
    public sealed class TrainingHud : MonoBehaviour
    {
        [SerializeField] private GameSession session;

        private static readonly Color Ink = new Color32(19, 17, 33, 255);
        private static readonly Color Panel = new Color32(40, 35, 57, 255);
        private static readonly Color Gold = new Color32(255, 215, 136, 255);
        private static readonly Color[] Colors =
        {
            new Color32(255, 102, 102, 255),
            new Color32(100, 182, 255, 255),
            new Color32(108, 230, 148, 255),
            new Color32(255, 219, 86, 255)
        };

        private readonly Rect[] markers = new Rect[4];
        private Camera view;
        private GUIStyle label;
        private TrainingFrame frame;

        public static Color PlayerColor(int index) => Colors[index];

        private void Awake()
        {
            view = GetComponent<Camera>();
            useGUILayout = false;
        }

        public Rect Marker(int index) => markers[index];

        // Subscribe after Pixel Perfect Camera has registered its zoom calculation.
        private void Start() => RenderPipelineManager.beginCameraRendering += FitView;
        private void OnDestroy() => RenderPipelineManager.beginCameraRendering -= FitView;

        private void FitView(ScriptableRenderContext context, Camera camera)
        {
            if (camera == view && isActiveAndEnabled && camera.aspect > 0)
                TrainingFrame.Fit(camera);
        }

        // Keep the guard's face visible when it approaches from above.
        public void LayoutMarkers()
        {
            frame = new TrainingFrame(view);
            var players = session.Party.Players;
            Vector2 guard = frame.Project(session.Combat.Guard.position);
            Rect guardBounds = new Rect(guard.x - 9, guard.y - 20, 18, 21);
            for (int i = 0; i < players.Count; i++)
            {
                var player = players[i];
                Vector2 feet = frame.Project(player.transform.position);
                Rect badge = new Rect(feet.x - 8, Mathf.Max(1, feet.y - 35), 16, 11);
                bool showGuard = session.Combat.Guard.gameObject.activeSelf;
                if (showGuard && badge.Overlaps(guardBounds))
                    badge.y = Mathf.Max(1, guardBounds.yMin - badge.height - 2);

                // Try both sides, keeping the outermost badges inside the screen at a wall.
                for (int step = 1; step <= markers.Length * 2; step++)
                {
                    if (!OverlapsEarlier(badge, i) && !(showGuard && badge.Overlaps(guardBounds)))
                        break;
                    int offset = (step + 1) / 2 * 17;
                    float x = feet.x - 8 + (step % 2 == 0 ? offset : -offset);
                    badge.x = Mathf.Clamp(x, 1, frame.Width - badge.width - 1);
                }
                markers[player.Index] = badge;
            }
        }

        private bool OverlapsEarlier(Rect badge, int count)
        {
            for (int i = 0; i < count; i++)
            {
                if (badge.Overlaps(markers[session.Party.Players[i].Index]))
                    return true;
            }
            return false;
        }

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || !session || view.pixelHeight == 0)
                return;

            LayoutMarkers();
            label ??= new GUIStyle { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            label.fontSize = Mathf.RoundToInt(10 * frame.Scale);

            if (session.Combat.Warning)
                DrawWarning(session.Combat);

            Box(new Rect(0, frame.HudTop, frame.Width, 32), Ink);
            DrawStatus();
            foreach (var player in session.Party.Players)
            {
                Color color = PlayerColor(player.Index);
                Rect badge = Marker(player.Index);
                Box(new Rect(badge.xMin - 1, badge.yMin - 1, badge.width + 2, badge.height + 2), Ink);
                Box(badge, color);
                Text(badge, $"P{player.Index + 1}", Ink);
                DrawSlot(player, color);
            }
        }

        private void DrawSlot(Novice player, Color color)
        {
            var health = player.GetComponent<Health>();
            float x = Mathf.Round((frame.Width - 480) / 2) + player.Index * 120;
            float y = frame.HudTop + 13;
            Box(new Rect(x + 1, y, 118, 18), Panel);
            Box(new Rect(x + 2, y + 1, 18, 16), color);
            Text(new Rect(x + 2, y + 1, 18, 16), $"P{player.Index + 1}", Ink);
            Text(new Rect(x + 21, y, 36, 18), "Miecz", Color.white);
            Text(new Rect(x + 57, y, 30, 14), $"{health.Current}/{health.Maximum}", Color.white);
            Box(new Rect(x + 57, y + 13, 30 * health.Current / (float)health.Maximum, 3), color);
            Text(new Rect(x + 87, y, 32, 18), "MP –", Color.gray);
        }

        private void DrawStatus()
        {
            var line = new Rect(0, frame.HudTop, frame.Width, 13);
            int missing = session.Party.MissingIndex;
            if (missing >= 0)
            {
                Text(line, $"Brak pada P{missing + 1}     START  Przypisz pad     B  Powrót do lobby", Gold);
                return;
            }
            if (session.Paused)
            {
                Text(line, "Pauza     START  Wznów     B  Powrót do lobby", Gold);
                return;
            }

            switch (session.Phase)
            {
                case RoundPhase.Lobby:
                    int count = session.Party.Players.Count;
                    if (count == 0)
                        Text(line, "Próba gildii     START  Dołącz padem", Gold);
                    else
                        Text(line, (count < 4 ? "START  Dołącz     " : "") + "Lewy analog  Ruch     A  Zacznij próbę     B  Wyjdź", Gold);
                    break;
                case RoundPhase.Fighting:
                    Text(new Rect(0, line.y, frame.Width / 2, line.height), "RT Atak   A Unik   LT Osłona   Menu Pauza", Color.white);
                    var health = session.Combat.GuardHealth;
                    Text(new Rect(frame.Width / 2, line.y, 100, line.height), $"Strażnik  {health.Current}/{health.Maximum}", Gold);
                    float width = frame.Width / 2 - 110;
                    Box(new Rect(frame.Width / 2 + 100, line.y + 4, width, 5), Panel);
                    Box(new Rect(frame.Width / 2 + 100, line.y + 4, width * health.Current / health.Maximum, 5), Gold);
                    break;
                default:
                    string result = session.Phase == RoundPhase.Victory ? "Zwycięstwo!" : "Porażka";
                    Text(line, result + "     A  Spróbuj ponownie     B  Powrót do lobby", Gold);
                    break;
            }
        }

        private void DrawWarning(TrainingCombat combat)
        {
            Vector2 center = frame.Project(combat.Guard.position);
            float radius = combat.Radius * 16;
            Rect circle = new Rect(center.x - radius, center.y - radius, 2 * radius, 2 * radius);
            float pulse = Mathf.Abs(Mathf.Sin(combat.WarningProgress * 3 * Mathf.PI));
            Box(circle, new Color(1, .24f, .05f, .12f + .25f * pulse), 0, radius);
            Box(circle, new Color(1, .3f, .05f), 2, radius);
            Box(circle, new Color(1, 1, .6f), 1, radius);
        }

        private Rect Scaled(Rect rect) => new Rect(rect.position * frame.Scale, rect.size * frame.Scale);

        private void Box(Rect rect, Color color, float border = 0, float radius = 0)
        {
            GUI.DrawTexture(Scaled(rect), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0,
                color, border * frame.Scale, radius * frame.Scale);
        }

        private void Text(Rect rect, string text, Color color)
        {
            label.normal.textColor = color;
            GUI.Label(Scaled(rect), text, label);
        }
    }
}
