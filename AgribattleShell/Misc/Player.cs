using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgribattleShell.Engine
{
    class ReserveUnit
    {
        public delegate void Action(Warlord owner, int x, int y, string name, TileObject.DamagedEvent damagedEffect);

        string name;
        string iconName;
        TileObject.DamagedEvent damagedEffect;
        Action action;

        public Action ActionOnPlay { get { return action; } }
        public TileObject.DamagedEvent DamagedEffect { get { return damagedEffect; } set { damagedEffect = value; } }
        public string Name { get { return name; } }
        public string IconName { get { return iconName; } }

        //Object

        public ReserveUnit(ReserveUnit native)
        {
            this.damagedEffect = native.DamagedEffect;
            this.iconName = native.IconName;
            this.action = native.ActionOnPlay;
            this.name = native.Name;
        }

        //Native
        public ReserveUnit(string name, string iconName, Action action, TileObject.DamagedEvent damagedEffect)
        {
            this.damagedEffect = damagedEffect;
            this.name = name;
            this.iconName = iconName;
        }

        //
        public static Directions CalculatePreferableDirection (List<EnemySquad> visibles, bool side, int x, int y)
        {
            float maxRange = float.MaxValue;
            Point tempPoint = new Point(0, 0);
            for (int i = 0; i < visibles.Count;i++ )
            {
                float tempRange = Misc.DistanceBetween(x, y, visibles[i].Squad);
                if(tempRange<maxRange)
                {
                    tempPoint = new Point(visibles[i].Squad.Position.X, visibles[i].Squad.Position.Y);
                    maxRange = tempRange;
                }
            }
            if (maxRange <= 5)
            {
                float angle = Misc.AngleBetween(x, y, tempPoint.X, tempPoint.Y);
                if(angle<-MathHelper.Pi+MathHelper.PiOver4 || angle>MathHelper.Pi-MathHelper.PiOver4)
                {
                    return Directions.Left;
                }
                else if (angle<-MathHelper.PiOver4)
                {
                    return Directions.Up;
                }
                else if (angle<MathHelper.PiOver4)
                {
                    return Directions.Right;
                }
                else
                {
                    return Directions.Down;
                }
            }
            else
            {
                return side ? Directions.Right : Directions.Left;
            }
        }
        //
        public static void SpawnUnitTimer (object[] objects, float milliseconds)
        {
            Warlord owner = (Warlord)objects[0];
            int x = (int)objects[1];
            int y = (int)objects[2];
            string name = (string)objects[3];
            bool unbearablePrevState = (bool)objects[4];
            int heightPrevState = (int)objects[5];
            bool direction = (bool)objects[6];
            bool changeToGrass = (bool)objects[8];
            TileObject.DamagedEvent damagedEffect = (TileObject.DamagedEvent)objects[7];
            if(direction)
            {
                owner.BattleField.Tiles[x, y].Height -= (0.15f * milliseconds);
                if(heightPrevState - owner.BattleField.Tiles[x, y].Height > 70)
                {
                    Actor native = (Actor)owner.BattleField.Natives[name];
                    string tileName = "tile_ground";
                    objects[6] = false;
                    owner.BattleField.Tiles[x, y].Unbearable = unbearablePrevState;
                    float height = owner.BattleField.Tiles[x, y].Height;
                    if(changeToGrass) owner.BattleField.SetTile(x, y, tileName);
                    owner.BattleField.Tiles[x, y].Height = height;
                    owner.LimitPlus--;
                    owner.CreateSquad((Actor)owner.BattleField.Natives[name], x, y,
                        CalculatePreferableDirection(owner.VisibleEnemies, owner.Side, x, y), Role.Summoned, damagedEffect);
                    
                }
            }
            else
            {
                owner.BattleField.Tiles[x, y].Height += (0.15f * milliseconds);
                if(owner.BattleField.Tiles[x, y].Height>=heightPrevState)
                {
                    owner.BattleField.Tiles[x, y].Height = heightPrevState;
                }
            }
        }

        public static bool SpawnUnitCondition (object[] objects)
        {
            Warlord owner = (Warlord)objects[0];
            int x = (int)objects[1];
            int y = (int)objects[2];
            string name = (string)objects[3];
            bool unbearablePrevState = (bool)objects[4];
            int heightPrevState = (int)objects[5];
            bool direction = (bool)objects[6];
            if(direction == false && owner.BattleField.Tiles[x,y].Height == heightPrevState)
            {
                return true;
            }
            return false;
        }

        public static void SpawnOrderUnit(Warlord owner, int x, int y, string name, TileObject.DamagedEvent damagedEffect)
        {
            owner.LimitPlus++;
            owner.BattleField.Timers.Add(new PeriodicTimer(50000f, SpawnUnitTimer, SpawnUnitCondition, new object[] 
            { owner, x, y, name, owner.BattleField.Tiles[x,y].Unbearable, Math.Max(1,(int)owner.BattleField.Tiles[x,y].Height),true, 
                damagedEffect, owner.BattleField.Tiles[x,y].Height<=0 }));
            owner.BattleField.Tiles[x, y].Unbearable = true;
        }

        public static void SpawnScenarioUnit (Warlord owner, int x, int y, string name, TileObject.DamagedEvent damagedEffect)
        {
            owner.LimitPlus++;
            owner.BattleField.Timers.Add(new PeriodicTimer(50000f, SpawnUnitTimer, SpawnUnitCondition, new object[] 
            { owner, x, y, name, owner.BattleField.Tiles[x,y].Unbearable, Math.Max(1,(int)owner.BattleField.Tiles[x,y].Height),true, 
                damagedEffect, owner.BattleField.Tiles[x,y].Height<=0 }));
            owner.BattleField.Tiles[x, y].Unbearable = true;
        }
        //
    }

    class Player
    {
        public Random r;
        public delegate void AIMode();

        AIMode mode;
        bool aiControl;

        bool controlled;

        Warlord warlord;
        string[,] tileSet;
        Color color;
        int armyCount;
        //
        int limit;
        ReserveUnit[] reserve;
        //
        bool allowed;
        Point tempPosition;
        //
        TileObject tempObject;
        public int Limit { get { return limit; } set { limit = value; } }
        public ReserveUnit[] Reserve { get { return reserve; } }
        public TileObject TempObject { get { return tempObject; } set { tempObject = value; } }
        public bool Allowed { get { return allowed; } set { allowed = value; } }
        public Point TempPosition { get { return tempPosition; } set { tempPosition = value; } }
        public bool Controlled { get { return controlled; } set { controlled = value; } }
        public bool AIControl { get { return aiControl; } }
        public int ArmyCount { get { return armyCount; } set { armyCount = value; } }
        public Color Color { get { return color; } set { color = value; } }
        public Warlord Warlord { get { return warlord; } }
        public string[,] TileSet { get { return tileSet; } set { tileSet = value; } }

        public Player (Color color, Random r, int armySize, int limit, 
            ReserveUnit warrior, ReserveUnit archer, ReserveUnit mage, ReserveUnit ex1, ReserveUnit ex2, 
            bool aiControl)
        {
            //
            controlled = true;
            this.aiControl = aiControl;
            this.mode = null;
            this.r = r;
            this.color = color;
            this.warlord = null;
            this.tileSet = new string[30, 30];
            for (int x = 0; x < 30; x++)
            {
                for (int y = 0; y < 30; y++)
                {
                    tileSet[x, y] = "nothing";
                }
            }
            this.armyCount = armySize;
            //int[,] array = warlord.CalculateReserve(armySize);
            this.reserve = new ReserveUnit[] { warrior==null?null:new ReserveUnit(warrior), 
                archer == null?null:new ReserveUnit(archer), 
                mage == null?null:new ReserveUnit(mage), 
                ex1 == null?null:new ReserveUnit(ex1), 
                ex2==null?null:new ReserveUnit(ex2) };
            this.limit = limit;
        }

        public void CreateWarlordObject(Scene battleField, bool side)
        {
            warlord = new Warlord(battleField, color, side);
        }
        //
        public void PlayReserve(int number, int x, int y)
        {
            reserve[number].ActionOnPlay(warlord, x, y, reserve[number].Name,reserve[number].DamagedEffect);
        }
    }
}
