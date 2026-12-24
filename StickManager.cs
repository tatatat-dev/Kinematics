using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace joints
{
    static internal class StickManager
    {
        public static List<(Joint joint1, Joint joint2, int stickLength)> sticks = new List<(Joint joint1, Joint joint2, int stickLength)>();

        public static void AddStick(Joint joint1, Joint joint2, int stickLength)
        {
            sticks.Add((joint1, joint2, stickLength));
        }

        public static void DrawAll()
        {
            for (int i = 0; i < sticks.Count; i++)
            {
                Stick.DrawMe(sticks[i].joint1.pos, sticks[i].joint2.pos);
                sticks[i].joint1.DrawMe();
                sticks[i].joint2.DrawMe();
            }
        }
        public static void UpdateAll()
        {
            UpdateJoints();
            UpdateSticks();
        }
        private static void UpdateJoints()
        {
            for (int i = 0; i < JointManager.joints.Count; i++)
            {
                JointManager.joints[i].Update();
            }
            UpdateNumbers();

        }
        private static void UpdateSticks()
        {
            for (int j = 0; j < sticks.Count + 1; j++)
            {
                for (int i = 0; i < sticks.Count; i++)
                {
                    if ((sticks[i].joint1.pos - sticks[i].joint2.pos).Length() < sticks[i].stickLength+0.01 && (sticks[i].joint1.pos - sticks[i].joint2.pos).Length() > sticks[i].stickLength - 0.01  ) continue;
                    Vector2 pos1 = sticks[i].joint1.number < sticks[i].joint2.number ? sticks[i].joint1.pos : sticks[i].joint2.pos;
                    Vector2 pos2 = sticks[i].joint2.number < sticks[i].joint1.number ? sticks[i].joint1.pos : sticks[i].joint2.pos;
                    Vector2 vector = pos2 - pos1;
                    float CurrentLength = vector.Length();
                    Vector2 vectorNormalized = vector / CurrentLength;
                    Vector2 newPos = sticks[i].stickLength * vectorNormalized;
                    if (sticks[i].joint1.number >  sticks[i].joint2.number) sticks[i].joint1.pos = sticks[i].joint2.pos + newPos;
                    else sticks[i].joint2.pos = sticks[i].joint1.pos + newPos;

                }
            }
        }
        private static void UpdateNumbers()
        {
            int? startJoint = null;
            for (int i = 0; i < JointManager.joints.Count; i++)
            {
                if (JointManager.joints[i].isImMovingNow == true)
                {
                    JointManager.joints[i].number = 0;
                    startJoint = i;
                    continue;
                }
                JointManager.joints[i].number = -1;

            }
            if (startJoint == null) return;

            for (int i = 0; i < JointManager.joints.Count; i++)
            {
                JointManager.joints[i].number = Math.Abs((int)startJoint - i);
            }

        }
    }
}
