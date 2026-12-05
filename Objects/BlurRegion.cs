using System;
using System.Drawing;

namespace WebMConverter.Objects
{
    public class BlurRegion
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public int Strength { get; set; }
        public bool UseFrameRange { get; set; }
        public int StartFrame { get; set; }
        public int EndFrame { get; set; }

        public Rectangle Bounds => new Rectangle(X, Y, Width, Height);

        public BlurRegion(int x, int y, int width, int height, int strength = 15, bool useFrameRange = false, int startFrame = 0, int endFrame = 0)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
            Strength = Math.Max(1, Math.Min(50, strength));
            UseFrameRange = useFrameRange;
            StartFrame = Math.Max(0, startFrame);
            EndFrame = Math.Max(StartFrame, endFrame);
        }

        public BlurRegion Clone()
        {
            return new BlurRegion(X, Y, Width, Height, Strength, UseFrameRange, StartFrame, EndFrame);
        }

        public void ClampAndAlign(Size resolution)
        {
            if (resolution.Width < 2 || resolution.Height < 2)
                return;

            int x = Utility.Mod2(Math.Max(0, Math.Min(resolution.Width - 2, X)));
            int y = Utility.Mod2(Math.Max(0, Math.Min(resolution.Height - 2, Y)));
            int w = Utility.Mod2(Math.Max(2, Math.Min(resolution.Width - x, Width)));
            int h = Utility.Mod2(Math.Max(2, Math.Min(resolution.Height - y, Height)));

            X = x;
            Y = y;
            Width = w;
            Height = h;
        }
    }
}
