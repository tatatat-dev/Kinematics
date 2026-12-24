using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace joints
{
    static internal class JointManager
    {
        public static Dictionary<int, Joint> joints = new Dictionary<int, Joint>();
       
        public static void addJoint(int number, Vector2 pos)
        {
            joints.Add(number, new Joint(pos));
        }
    }
}
