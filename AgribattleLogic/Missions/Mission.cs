using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgribattleLogic
{
    class Mission
    {
        public delegate void UpdateMethod(Scene scene);


        int progressFrom;
        int progressTo;
        int[] variations;
        string[] seasons;
        //
        UpdateMethod onCreation;
        UpdateMethod onUpdate;
        //
        string[,] tiles;
        Warlord enemyWarlord;
        string[] tilesToChangeForPlayer;
        
        public string[] TilesToChangeForPlayer { get { return tilesToChangeForPlayer; } }
        public int ProgressFrom { get { return progressFrom; } }
        public int ProgressTo { get { return progressTo; } }
        public int[] Variations { get { return variations; } }
        public string[] Seasons { get { return seasons; } }
        public string[,] Tiles { get { return tiles; } }
        public Warlord EnemyWarlord { get { return enemyWarlord; } }
        public UpdateMethod OnUpdate { get { return onUpdate;  } }
        public UpdateMethod OnCreation { get { return onCreation; } }

    }
}
