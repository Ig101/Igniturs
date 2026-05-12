using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgribattleShell.Engine
{
    class Mission
    {
        public delegate Scene SceneCreator(Mission mission, Hashtable natives, Hashtable sprites,
            Player secondPlayer, Player firstPlayer, Crusade crusade);
        public delegate void SceneUpdateMethod(Scene scene);

        string name;
        SceneCreator creator;
        SceneUpdateMethod onStart;
        SceneUpdateMethod onUpdate;
        Player secondPlayer;
        string[,] tileSet;
        int progressFrom;
        int progressTo;
        int[] variations;
        int counter;
        int variationTo;

        public int VariationTo { get { return variationTo; } set { variationTo = value; } }
        public int Counter { get { return counter; } set { counter = value; } }
        public int ProgressFrom { get { return progressFrom; } }
        public int ProgressTo { get { return progressTo; } }
        public int[] Variations { get { return variations; } }
        public string[,] TileSet { get { return tileSet; } }
        public Player SecondPlayer { get { return secondPlayer; } }
        public SceneUpdateMethod OnUpdate { get { return onUpdate; } }
        public SceneUpdateMethod OnStart { get { return onStart; } }
        public string Name { get { return name; } }
        public SceneCreator Creator { get { return creator; } }
        
        public Mission(string[,] tileSet, Player secondPlayer, SceneUpdateMethod onUpdate,
            SceneUpdateMethod onStart, string name, SceneCreator creator, int progressFrom, int progressTo, int[] variations,
            int variationTo, int counter)
        {
            this.variationTo = variationTo;
            this.tileSet = tileSet;
            this.secondPlayer = secondPlayer;
            this.onUpdate = onUpdate;
            this.onStart = onStart;
            this.name = name;
            this.creator = creator;
            this.progressTo = progressTo;
            this.progressFrom = progressFrom;
            this.variations = variations;
            this.counter = counter;
        }
    }
}
