using System.Numerics;
using Raylib_cs;
using static Raylib_cs.Raylib;

namespace joints
{
    internal class StickWithJoints
    {
        private Stick stick;
        private Joint joint1;
        private Joint joint2;

        private Vector2 center;
        private float stickLength;
        public StickWithJoints(Vector2 pos1, Vector2 pos2, float stickLength)
        {
            center = new Vector2((pos1.X + pos2.X) / 2,(pos1.Y + pos2.Y) / 2);
            this.stickLength = stickLength;
            stick = new Stick(center);
            joint1 = new Joint(pos1);
            joint2 = new Joint(pos2);
        }

        public void Update()
        {
            joint1.Update();
            joint2.Update();
            UpdateJointsPoses();
            stick.Update(joint1.pos, joint2.pos);
        }

        public void DrawMe()
        {
            stick.DrawMe();
            joint1.DrawMe();
            joint2.DrawMe();
        }
        private void UpdateJointsPoses()
        {
            //переписать получше
            bool isFirstJointDom;
            Vector2 submissiveJoint;
            Vector2 dominantJoint;
            if (!joint1.isImMovingNow && !joint2.isImMovingNow) return;
            if (joint1.isImMovingNow)
            {
                dominantJoint = joint1.pos;
                submissiveJoint = joint2.pos;
                isFirstJointDom = true;
            }
            else
            {
                dominantJoint = joint2.pos;
                submissiveJoint = joint1.pos;
                isFirstJointDom = false;
            }

            float dx = submissiveJoint.X - dominantJoint.X;
            float dy = submissiveJoint.Y - dominantJoint.Y;
            float currentLength = new Vector2(dx, dy).Length();

            float coefX = dx / currentLength;
            float coefY = dy / currentLength;

            float newX = stickLength * coefX;
            float newY = stickLength * coefY;

            submissiveJoint = new Vector2(dominantJoint.X + newX, dominantJoint.Y + newY);
            
            if (isFirstJointDom)
            {
                joint2.pos = submissiveJoint;
            }
            else
            {
                joint1.pos = submissiveJoint;
            }
        }
    }
}
