using System.Numerics;
using joints;
using Raylib_cs;
using static Raylib_cs.Raylib;

int windowHeight = 900;
int windowWidth = 1600;
string windowName = "Joints";

Color backGroundColor = new Color(22, 25, 33, 255);
Color gridColor = new Color(34, 39, 51, 255);

InitWindow(windowWidth, windowHeight, windowName);

StickWithJoints slavik = new StickWithJoints(new Vector2(600, 450), new Vector2(1000, 450), 400);

while (!WindowShouldClose())
{
    slavik.Update();

    BeginDrawing();

    ClearBackground(backGroundColor);
    MyMethods.DrawGrid2D(50, gridColor);
    slavik.DrawMe();
    EndDrawing();
}

CloseWindow();

