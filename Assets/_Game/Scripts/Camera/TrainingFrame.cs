using UnityEngine;

namespace Coop
{
    // Work in 16 PPU artwork pixels, including any extra space on wider or taller screens.
    public readonly struct TrainingFrame
    {
        private const int PixelsPerUnit = 16;
        private readonly Camera camera;
        public readonly float Scale;
        public readonly float Width;
        public readonly float Height;
        public float HudTop => Height - 32;

        public TrainingFrame(Camera camera)
        {
            this.camera = camera;
            Scale = camera.pixelHeight / (2 * camera.orthographicSize * PixelsPerUnit);
            Width = camera.pixelWidth / Scale;
            Height = camera.pixelHeight / Scale;
        }

        // Pixel Perfect Camera bottoms out at 1x. Keep the whole room on smaller viewports too.
        public static void Fit(Camera camera)
        {
            float minimum = Mathf.Max(270, 480 / camera.aspect) / (2 * PixelsPerUnit);
            if (camera.orthographicSize < minimum)
                camera.orthographicSize = minimum;
        }

        public Vector2 Project(Vector3 feet)
        {
            Vector3 point = camera.WorldToScreenPoint(feet);
            return new Vector2(Mathf.Round(point.x / Scale), Mathf.Round(Height - point.y / Scale));
        }
    }
}
