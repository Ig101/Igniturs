using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgribattleLogic
{
    class Crusade
    {
        int progress;
        int variation;
        CrusadesGenerator generator;
        Random randForGeneration;

        Warlord player;
        Scene tempScene;
        Scene futureScene;
        
        public int Progress { get { return progress; } }
        public int Variation { get { return variation; } }
        public CrusadesGenerator Generator { get { return generator; } }
        public Random RandForGeneration { get { return randForGeneration; } }
        public Warlord Player { get { return player; } }
        public Scene TempScene { get { return tempScene; } }
        public Scene FutureScene { get { return futureScene; } }
    }
}
