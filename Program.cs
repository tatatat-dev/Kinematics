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

JointManager.joints.Add(0, new Joint(new Vector2(400,450)));
JointManager.joints.Add(1, new Joint(new Vector2(800, 450)));
JointManager.joints.Add(2, new Joint(new Vector2(1100, 450)));
JointManager.joints.Add(3, new Joint(new Vector2(1300, 450)));
JointManager.joints.Add(4, new Joint(new Vector2(1400, 450)));

StickManager.AddStick(JointManager.joints[0], JointManager.joints[1], 400);
StickManager.AddStick(JointManager.joints[1], JointManager.joints[2], 300);
StickManager.AddStick(JointManager.joints[2], JointManager.joints[3], 200);
StickManager.AddStick(JointManager.joints[3], JointManager.joints[4], 100);

while (!WindowShouldClose())
{
    StickManager.UpdateAll();
    BeginDrawing();

    ClearBackground(backGroundColor);
    MyMethods.DrawGrid2D(50, gridColor);
    StickManager.DrawAll();
    EndDrawing();
}

CloseWindow();

