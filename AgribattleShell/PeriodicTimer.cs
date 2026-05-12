using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgribattleShell.Engine
{
    class PeriodicTimer: Timer
    {
        public delegate void PeriodicAction (object[] objects, float milliseconds);
        public delegate bool PeriodicCondition(object[] objects);

        PeriodicAction action;
        PeriodicCondition condition;

        public PeriodicAction Action{get{return action;}}
        public PeriodicCondition Condition { get { return condition; } }

        public PeriodicTimer (float time, PeriodicAction act, PeriodicCondition condition, object[] objects)
            :base(time,null,objects)
        {
            this.action = act;
            this.condition = condition;
        }

        public override string ToString()
        {
            return "Periodic";
        }

    }
}
