using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace joints

{
    internal class Stick
    {
        static private float stickWidth = 20;
        static private Color color = Color.White;
        public static void DrawMe(Vector2 pos1, Vector2 pos2)
        {
            float dx = pos2.X - pos1.X;
            float dy = pos2.Y - pos1.Y;
            float angleRad = MathF.Atan2(dy, dx);
            float stickLength = new Vector2(dx, dy).Length();
            float centerXCoor = (pos1.X + pos2.X) / 2;
            float centerYCoor = (pos1.Y + pos2.Y) / 2;
            float centerX = stickLength / 2;
            float centerY = stickWidth / 2;

            Rectangle rec = new Rectangle(centerXCoor, centerYCoor, new Vector2(stickLength, stickWidth));
            Vector2 origin = new Vector2(centerX, centerY);

            DrawRectanglePro(rec, origin, angleRad * MyMethods.radToDeg, color);
        }
    }
}
