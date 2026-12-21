using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace joints

{
    internal class Stick
    {
        private Vector2 pos1;
        private Vector2 pos2;
        private Vector2 center;
        private Color color = Color.Beige;

        private float stickLength;
        private float stickWidth = 20;
        public Stick(Vector2 center)
        {
            this.pos1 = new Vector2(center.X - stickLength/2, center.Y);
            this.pos2 = new Vector2(center.X + stickLength / 2, center.Y);
            this.center = center;
        }

        public void Update(Vector2 pos1, Vector2 pos2)
        {
            this.pos1 = pos1;
            this.pos2 = pos2;
            center = new Vector2((pos1.X + pos2.X) / 2, (pos1.Y + pos2.Y) / 2);
        }
        public void DrawMe()
        {
            float dx = pos2.X - pos1.X;
            float dy = pos2.Y - pos1.Y;
            float angleRad = MathF.Atan2(dy, dx);
            float stickLength = new Vector2(dx, dy).Length();
            float centerX = stickLength / 2;
            float centerY = stickWidth / 2;

            Rectangle rec = new Rectangle(center.X, center.Y, new Vector2(stickLength, stickWidth));
            Vector2 origin = new Vector2(centerX, centerY);

            DrawRectanglePro(rec, origin, angleRad * MyMethods.radToDeg, color);
        }
    }
}
