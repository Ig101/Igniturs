using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgribattleShell.Engine
{
    class Timer
    {
        public delegate void Action (object[] objects);

        Action act;
        float time;
        object[] objects;

        public Action Act { get { return act; } set { act = value; } }
        public float Time { get { return time; } set { time = value; } }
        public object[] Objects { get { return objects; } set { objects = value; } }

        public Timer (float time, Action act, object[] objects)
        {
            this.time = time;
            this.act = act;
            this.objects = objects;
        }

    }
}
