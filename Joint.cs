using System.Numerics;
using System.Security.Cryptography.X509Certificates;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace joints
{

    internal class Joint
    {
        public int number = -1;
        public bool isImMovingNow = false;
        public Vector2 pos;
        private float radius = 20;
        public Joint(Vector2 pos)
        {
            this.pos = pos;
        }
        public void Update()
        {
            MoveMe();
        }

        public void DrawMe()
        {
            DrawCircleV(pos, radius, Color.Red);
        }
        private void MoveMe()
        {
            if (IsMouseButtonPressed(MouseButton.Left) && CheckCollisionPointCircle(MyMethods.GetMousePos(),pos,radius)) isImMovingNow = true;
            if (!IsMouseButtonDown(MouseButton.Left)) isImMovingNow = false;

            if (isImMovingNow) pos = MyMethods.GetMousePos();
        }
    }
}
