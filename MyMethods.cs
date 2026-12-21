using System.Numerics;
using System.Xml.Linq;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace joints
{
    static class MyMethods
    {
        public static float radToDeg = 180 / MathF.PI;
        public static float degToRad = MathF.PI / 180;
        public static void DrawGrid2D(int step, Color color)
        {
            int lineWidth = 3;
            int screenWidth = GetScreenWidth();
            int screenHeight = GetScreenHeight();

            for (int x = 0; x < screenWidth; x += step)
            {
                DrawRectangle(x, 0, lineWidth, screenHeight, color);
            }
            for (int y = 0; y < screenHeight; y += step)
            {
                DrawRectangle(0, y,screenWidth,lineWidth,color);
            }
            
        }

        public static Vector2 GetMousePos()
        {
            return new Vector2(GetMouseX(), GetMouseY());
        }
    }
}
