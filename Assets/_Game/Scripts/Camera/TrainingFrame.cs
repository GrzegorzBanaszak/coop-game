using UnityEngine;
using UnityEngine.Rendering.Universal;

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

        public static void Fit(Camera camera, PixelPerfectCamera pixelCamera)
        {
            // Unity's pixel grid needs even dimensions and at least one full reference frame.
            int width = camera.pixelWidth;
            int height = camera.pixelHeight;
            bool aligned = width % 2 == 0 && height % 2 == 0;
            pixelCamera.enabled = aligned && width >= pixelCamera.refResolutionX &&
                height >= pixelCamera.refResolutionY;
            if (pixelCamera.enabled)
                return;

            float zoom = Mathf.Min((float)width / pixelCamera.refResolutionX,
                (float)height / pixelCamera.refResolutionY);
            if (zoom >= 1)
                zoom = Mathf.Floor(zoom);
            camera.orthographicSize = height / (2 * pixelCamera.assetsPPU * zoom);
        }

        public Vector2 Project(Vector3 feet)
        {
            Vector3 point = camera.WorldToScreenPoint(feet);
            return new Vector2(Mathf.Round(point.x / Scale), Mathf.Round(Height - point.y / Scale));
        }
    }
}
