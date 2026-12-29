using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.XInput;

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
                float height = Mathf.Clamp(feet.y - 23, 7, 11);
                Rect badge = new Rect(feet.x - 8, Mathf.Max(1, feet.y - 35), 16, height);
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

            if (session.Phase == RoundPhase.Fighting)
                DrawCombat();

            Box(new Rect(0, frame.HudTop, frame.Width, 32), Ink);
            DrawStatus();
            foreach (var player in session.Party.Players)
            {
                Color color = PlayerColor(player.Index);
                Rect badge = Marker(player.Index);
                Box(new Rect(badge.xMin - 1, badge.yMin - 1, badge.width + 2, badge.height + 2), Ink);
                Box(badge, color);
                SmallText(badge, $"P{player.Index + 1}", Ink, Mathf.Min(10, (int)badge.height));
                DrawSlot(player, color);
            }
        }

        private void DrawSlot(Novice player, Color color)
        {
            var health = player.GetComponent<Health>();
            float x = Mathf.Round((frame.Width - 480) / 2) + player.Index * 120;
            float y = frame.HudTop + 11;
            Box(new Rect(x + 1, y, 118, 20), Panel);
            Box(new Rect(x + 2, y + 1, 15, 8), color);
            SmallText(new Rect(x + 2, y + 1, 15, 8), $"P{player.Index + 1}", Ink, 7);
            bool ready = session.Phase != RoundPhase.Lobby;
            string resource = ready ? $"{SlotButton(player, 1)}:{player.Skills.Charges}" : "--";
            string dodge = player.DodgeCooldown > 0 ? player.DodgeCooldown.ToString("0.0") : "OK";
            string defense = player.Guarding ? "LT/L2" : $"{(IsPlayStation(player) ? "×" : "A")} {dodge}";
            SmallText(new Rect(x + 18, y, 99, 9),
                $"HP {health.Current}/{health.Maximum}  {resource}  {defense}", Color.white, 7);

            for (int i = 0; i < 4; i++)
                DrawSkill(player, i, x + 2 + i * 29, y + 9, color, ready);
        }

        private void DrawSkill(Novice player, int slot, float x, float y, Color color, bool ready)
        {
            var state = player.Skills;
            var definition = ready ? state.Definition(slot) : null;
            string reason = ready ? state.BlockReason(slot) : "--";
            bool selected = ready && state.Selected == slot;
            var rect = new Rect(x, y, 28, 10);
            Box(rect, selected ? color : Ink);
            Box(new Rect(x + 1, y + 1, 26, 8), Panel);
            string icon = definition == null ? "-" : definition.Type switch
            {
                SkillType.Projectile => ">",
                SkillType.TargetedArea => "O",
                SkillType.Melee => "/",
                SkillType.SelfCast => "+",
                _ => "?"
            };
            string button = SlotButton(player, slot);
            string status = icon;
            if (selected)
                status = state.Valid ? icon + "*" : "!";
            else if (reason == "CD")
                status = state.Remaining(slot).ToString("0.0");
            else if (reason != null && reason != "--" && reason != "\u2013")
                status = reason;
            SmallText(rect, button + " " + status, reason == null || selected ? Color.white : Gold, 7);
            if (reason == "CD" && definition.Cooldown > 0)
            {
                float progress = Mathf.Clamp01(1 - state.Remaining(slot) / definition.Cooldown);
                Box(new Rect(x + 1, y + 9, 26 * progress, 1), color);
            }
        }

        private static bool IsPlayStation(Novice player) =>
            player.Input.devices.Count > 0 && player.Input.devices[0] is DualShockGamepad;

        private static bool IsXbox(Novice player) =>
            player.Input.devices.Count > 0 && player.Input.devices[0] is XInputController;

        private static readonly string[] PsButtons = { "□", "△", "○", "R1" };
        private static readonly string[] XboxButtons = { "X", "Y", "B", "RB" };
        private static readonly string[] NeutralButtons = { "W", "N", "E", "R" };

        private static string SlotButton(Novice player, int slot)
        {
            if (IsPlayStation(player))
                return PsButtons[slot];
            if (IsXbox(player))
                return XboxButtons[slot];
            return NeutralButtons[slot];
        }

        private void SmallText(Rect rect, string text, Color color, int size)
        {
            int previous = label.fontSize;
            label.fontSize = Mathf.Max(1, Mathf.RoundToInt(size * frame.Scale));
            Text(rect, text, color);
            label.fontSize = previous;
        }

        private void DrawStatus()
        {
            var line = new Rect(0, frame.HudTop, frame.Width, 11);
            int missing = session.Party.MissingIndex;
            if (missing >= 0)
            {
                Text(line, $"Brak pada P{missing + 1}     Menu/Options Przypisz    B/O Wszyscy do lobby", Gold);
                return;
            }
            if (session.Paused)
            {
                Text(line, "Pauza     Menu/Options Wznów    B/O Wszyscy do lobby", Gold);
                return;
            }

            switch (session.Phase)
            {
                case RoundPhase.Lobby:
                    int count = session.Party.Players.Count;
                    if (count == 0)
                        Text(line, "Próba gildii     Menu/Options Dołącz padem", Gold);
                    else
                        Text(line, (count < 4 ? "Menu/Options Dołącz     " : "") + "Lewy analog  Ruch     A/× Start    B/O Wyjdź", Gold);
                    break;
                case RoundPhase.Fighting:
                    bool preview = false;
                    foreach (var member in session.Party.Players)
                        preview |= member.Skills.Targeting;
                    string hint = preview ? "RT/R2 OK    LB/L1 Anuluj    A/× Unik" : "RT/R2 Atak   A/× Unik   LT/L2 Osłona";
                    SmallText(new Rect(0, line.y, frame.Width / 2, line.height), hint, Color.white, 9);
                    var health = session.Combat.GuardHealth;
                    Text(new Rect(frame.Width / 2, line.y, 100, line.height), $"Strażnik  {health.Current}/{health.Maximum}", Gold);
                    float width = frame.Width / 2 - 110;
                    Box(new Rect(frame.Width / 2 + 100, line.y + 4, width, 5), Panel);
                    Box(new Rect(frame.Width / 2 + 100, line.y + 4, width * health.Current / health.Maximum, 5), Gold);
                    break;
                default:
                    string result = session.Phase == RoundPhase.Victory ? "Zwycięstwo!" : "Porażka";
                    Text(line, result + "     A/× Ponów    B/O Wszyscy do lobby", Gold);
                    break;
            }
        }

        private void DrawCombat()
        {
            var guard = session.Combat.Telegraph;
            if (guard.Warning || guard.Active)
            {
                Vector2 center = frame.Project(guard.Origin);
                float radius = guard.Radius * 16;
                float alpha = guard.Active ? .48f : .1f + .2f * guard.WarningProgress;
                Ring(center, radius, new Color(1, .2f, .05f, alpha), 0);
                Ring(center, radius, guard.Active ? Color.white : new Color(1, .38f, .07f), guard.Active ? 4 : 2);
                if (guard.Warning)
                    Ring(center, radius * guard.WarningProgress, Gold, 1);
                Vector2 tip = center + ScreenDirection(guard.Direction) * (radius - 6);
                Box(new Rect(tip.x - 3, tip.y - 5, 7, 11), Ink);
                SmallText(new Rect(tip.x - 3, tip.y - 5, 7, 11), guard.Active ? "*" : "!", Gold, 9);
            }

            foreach (var player in session.Party.Players)
            {
                if (!player.Alive)
                    continue;
                var state = player.Skills;
                Color color = PlayerColor(player.Index);
                Vector2 feet = frame.Project(player.transform.position);
                if (state.Flying)
                {
                    Vector2 head = frame.Project(state.ProjectilePosition);
                    Vector2 axis = ScreenDirection(state.ProjectileDirection);
                    for (int i = 3; i > 0; i--)
                        Dot(head - axis * (3 * i), 4 - i, color);
                    Dot(head, 7, Ink);
                    Dot(head, 5, color);
                    Dot(head, 2, Color.white);
                }
                if (state.ImpactTime > 0)
                    Ring(frame.Project(state.ImpactPoint), state.ImpactRadius * 16, color, 2);

                if (state.Targeting || state.PreparingArea)
                {
                    DrawArea(player, feet, color);
                    continue;
                }

                Vector2 facing = state.Casting ? state.CastDirection : player.Facing;
                Vector2 direction = ScreenDirection(facing);
                Vector2 pointer = feet + direction * 14;
                Dot(pointer, 5, Ink);
                Dot(pointer, 3, color);
                Dot(pointer + direction * 3, 2, Color.white);
                if (player.Guarding)
                {
                    for (int i = -10; i <= 10; i++)
                    {
                        Vector2 ray = Quaternion.Euler(0, 0, player.GuardAngle * i / 20) * direction;
                        Dot(feet + ray * 17, 3, Ink);
                        Dot(feet + ray * 17, 2, Color.cyan);
                    }
                }
            }
        }

        private void DrawArea(Novice player, Vector2 feet, Color color)
        {
            var state = player.Skills;
            bool preview = state.Targeting;
            var skill = preview ? state.Definition(state.Selected) : null;
            Vector2 point = frame.Project(preview ? state.Point : state.CastPoint);
            bool valid = !preview || state.Valid;
            float radius = (preview ? skill.Radius : state.CastRadius) * 16;
            if (preview)
                Ring(feet, skill.Range * 16, new Color(color.r, color.g, color.b, .4f), 1);

            // Each owner gets a different quarter and a different label anchor even on one point.
            int index = player.Index;
            Vector2 corner = new Vector2(index % 2 == 0 ? -1 : 1, index < 2 ? -1 : 1);
            if (valid)
                Ring(point, radius, color, preview ? 1 : 2);
            for (int i = -5; i <= 5; i++)
            {
                Vector2 dir = Quaternion.Euler(0, 0, i * 8) * corner.normalized;
                if (valid || i % 2 == 0)
                    Dot(point + dir * radius, 3, valid ? color : Gold);
            }
            Dot(point, 3, Ink);
            Dot(point, 1, Color.white);
            Rect box = default;
            for (int step = 0; step < 8; step++)
            {
                Vector2 anchor = point + corner * (radius * .72f + 6 + step * 6);
                box = new Rect(Mathf.Clamp(anchor.x - 9, 0, frame.Width - 18),
                    Mathf.Clamp(anchor.y - 5, 0, frame.HudTop - 10), 18, 10);
                bool overlap = false;
                foreach (var member in session.Party.Players)
                {
                    Rect marker = Marker(member.Index);
                    marker.xMin -= 2;
                    marker.xMax += 2;
                    marker.yMin -= 2;
                    marker.yMax += 2;
                    overlap |= box.Overlaps(marker);
                }
                if (!overlap)
                    break;
            }
            Box(box, Ink);
            SmallText(box, $"P{index + 1}{(valid ? "+" : "x")}", valid ? color : Gold, 8);
        }

        private static Vector2 ScreenDirection(Vector2 axis) => new Vector2(axis.x, -axis.y);

        private void Dot(Vector2 point, int size, Color color) =>
            Box(new Rect(Mathf.Round(point.x - size * .5f), Mathf.Round(point.y - size * .5f), size, size), color);

        private void Ring(Vector2 center, float radius, Color color, float thickness)
        {
            if (radius > 0)
                Box(new Rect(center.x - radius, center.y - radius, radius * 2, radius * 2),
                    color, thickness, radius);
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
