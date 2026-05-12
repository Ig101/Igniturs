using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AgribattleShell.Engine
{
    struct TilePriotity
    {
        int warriorPriority;
        int archerPriority;
        int magePriority;
        int leftAddition;
        int rightAddition;
        int mainAddition;

        public int WarriorPriority { get { return warriorPriority; } }
        public int ArcherPriority { get { return archerPriority; } }
        public int MagePriority { get { return magePriority; } }
        public int LeftAddition { get { return leftAddition; } }
        public int RightAddition { get { return rightAddition; } }
        public int MainAddition { get { return mainAddition; } }

        public TilePriotity (int warrior, int archer, int mage, int left, int right, int main)
        {
            this.mainAddition = main;
            this.rightAddition = right;
            this.leftAddition = left;
            this.warriorPriority = warrior;
            this.archerPriority = archer;
            this.magePriority = mage;
        }
    }

    struct WarlordOrder
    {
        OrderType type;
        int targetX;
        int targetY;
        Squad actor;

        public OrderType Type { get { return type; } }
        public int TargetX { get { return targetX; } }
        public int TargetY { get { return targetY; } }
        public Squad Actor { get { return actor; } }

        public WarlordOrder (OrderType type, int targetX, int targetY, Squad actor)
        {
            this.type = type;
            this.targetX = targetX;
            this.targetY = targetY;
            this.actor = actor;
        }
    }

    class EnemySquad
    {
        Squad squad;
        float visibility;
        bool visibilitySpeed;

        public Squad Squad { get { return squad; } }
        public float Visibility { get { return visibility; } set { visibility = value>1?1:value<0?0:value; } }
        public bool VisibilitySpeed { get { return visibilitySpeed; } set { visibilitySpeed = value; } }

        public EnemySquad (Squad squad)
        {
            visibility = 0;
            visibilitySpeed = true;
            this.squad = squad;
        }

        public void IncreaseVisibility (int milliseconds)
        {
            Visibility += milliseconds / 200f;
        }

        public void DecreaseVisibility(int milliseconds)
        {
            Visibility -= milliseconds / 200f;
        }
    }

    class Warlord
    {
        const int genesCount = 5;
        //ГЕны определяют распределение сил в деке
        public delegate void AIUpdate(int step);
        public delegate int[,] AllocationMethod(float[] genes, int number, out int prior, out int middle, out int lowest);

        Thread threadAI;
        AIUpdate behavior;
        bool thinking;
        bool suspendThinking;
        bool beforeStart;

        Stack<WarlordOrder> orders = new Stack<WarlordOrder>(); 

        Color color;
        Texture2D replaceableTexture;

        Scene battleField;
        bool side;
        int limitPlus;

        List<Squad> squads = new List<Squad>();
        List<Squad> mainGroup = new List<Squad>();
        List<Squad> leftGroup = new List<Squad>();
        List<Squad> rightGroup = new List<Squad>();

        List<EnemySquad> visibleEnemies = new List<EnemySquad>();
        List<Point> searchedFields = new List<Point>();

        bool readyToSendArmy;

        #region properties
        public bool BeforeStart { get { return beforeStart; } set { beforeStart = value; } }
        public AIUpdate Behavior { get { return behavior; } }
        public int LimitPlus { get { return limitPlus; } set { limitPlus = value; } }
        public bool SuspendThinking { get { return suspendThinking; } set { suspendThinking = value; } }
        public bool Thinking { get { return thinking; } set { thinking = value; } }
        public List<EnemySquad> VisibleEnemies { get { return visibleEnemies; } }
        public bool Side { get { return side; } }
        public Texture2D ReplaceableTexture { get { return replaceableTexture; } set { replaceableTexture = value; } }
        public Color Color { get { return color; } }
        public List<Squad> Squads { get { return squads; } }
        public List<Squad> LeftGroup { get { return leftGroup; } }
        public List<Squad> MainGroup { get { return mainGroup; } }
        public List<Squad> RightGroup { get { return rightGroup; } }
        public Scene BattleField { get { return battleField; } }
        #endregion

        public Warlord (Scene battleField, Color color, bool side)
        {
            this.readyToSendArmy = false;
            this.side = side;
            this.color = color;
            this.battleField = battleField;
            this.behavior = OrderUpdate;
            this.thinking = true;
            this.suspendThinking = false;
            
            this.threadAI = new Thread(new ThreadStart(OrderUpdate));
            threadAI.IsBackground = true;
            threadAI.Priority = ThreadPriority.Lowest;
            threadAI.Start();
        }
        //

        public void AddNewSearchedPoint (int x, int y)
        {
            searchedFields.Add(new Point(x, y));
            if(searchedFields.Count>80)
            {
                searchedFields.RemoveAt(0);
            }
        }

        public void WarlordUpdate(float milliseconds)
        {
            //
            while(orders.Count>0)
            {
                WarlordOrder order = orders.Pop();
                switch(order.Type)
                {
                    case OrderType.Attack:
                        order.Actor.IssueAttackOrder(order.TargetX, order.TargetY);
                        break;
                    case OrderType.Move:
                        order.Actor.IssueMoveOrder(order.TargetX, order.TargetY);
                        break;
                    default:

                        break;
                }
            }
            //
            foreach (Squad squad in squads)
            {
                squad.Ai.Update();
                squad.Ai.Behavior(squad, milliseconds);
            }
            UpdateInvisibleList();
            for (int i = 0; i < visibleEnemies.Count;i++ )
            {
                if (i < visibleEnemies.Count && visibleEnemies[i] != null)
                {
                    visibleEnemies[i].Visibility += (visibleEnemies[i].VisibilitySpeed ? milliseconds : -milliseconds) / 400;
                    if (visibleEnemies[i].Visibility <= 0)
                    {
                        visibleEnemies.RemoveAt(i);
                        i--;
                    }
                }
            }
        }

        public Squad CreateSquad (Actor native, int x, int y, Directions direction, Role role)
        {
            return CreateSquad(native, x, y, direction, role, Squad.StandartDamage);
        }

        public Squad CreateSquad (Actor native, int x, int y, Directions direction, Role role, TileObject.DamagedEvent damagedEffect)
        {
            if (battleField.Tiles[x, y].TempObject == null)
            {
                int number = native.Number;
                Squad squad = new Squad(battleField, this, native, battleField.Tiles[x, y], number, direction, role, damagedEffect);
                squads.Add(squad);
                switch (role)
                {
                    case Role.Main:
                        mainGroup.Add(squad);
                        break;
                    case Role.Left:
                        leftGroup.Add(squad);
                        break;
                    case Role.Right:
                        rightGroup.Add(squad);
                        break;
                }
                battleField.Tiles[x, y].TempObject = squad;
                return squad;
            }
            else
            {
                return null;
            }
        }

        public Squad CreateSquad(string name, int x, int y, Directions direction, Role role)
        {
            return CreateSquad(name, x, y, direction, role, Squad.StandartDamage);
        }

        public Squad CreateSquad(string name, int x, int y, Directions direction, Role role, TileObject.DamagedEvent damagedEffect)
        {
            if (x<battleField.Tiles.GetLength(0) && x>=0 && 
                y<battleField.Tiles.GetLength(1) && y>=0 &&
                battleField.Tiles[x, y].TempObject == null)
            {
                int number = ((Actor)(battleField.Natives[name])).Number;
                Squad squad = new Squad(battleField, this, (Actor)(battleField.Natives[name]), battleField.Tiles[x, y], number, direction, role, 
                    damagedEffect);
                squads.Add(squad);
                switch (role)
                {
                    case Role.Main:
                        mainGroup.Add(squad);
                        break;
                    case Role.Left:
                        leftGroup.Add(squad);
                        break;
                    case Role.Right:
                        rightGroup.Add(squad);
                        break;
                }
                battleField.Tiles[x, y].TempObject = squad;
                return squad;
            }
            else
            {
                return null;
            }
        }

        #region AI
        void UpdateInvisibleList()
        {
            Warlord player = this==battleField.FirstLord?battleField.SecondLord:battleField.FirstLord;
            for (int i = 0; i < visibleEnemies.Count;i++ )
            {
                if(player.Squads.Find(x=>x==visibleEnemies[i].Squad)==null)
                {
                    visibleEnemies.RemoveAt(i);
                    i--;
                }
            }
                for (int i = 0; i < player.Squads.Count; i++)
                {
                    bool visible = false;
                    int visibilityRadius = 0;
                    //CheckVisRad
                    foreach (Actor act in player.Squads[i].Units)
                    {
                        if (act != null)
                        {
                            if ((15 - act.Stealth) > visibilityRadius)
                            {
                                visibilityRadius = 15 - act.Stealth;
                            }
                        }
                    }
                    //CalculateVisibility
                    for (int j = 0; j < squads.Count; j++)
                    {
                        float dist = Misc.DistanceBetween(player.Squads[i], squads[j]);
                        if (dist <= visibilityRadius)
                        {
                            visible = true;
                        }
                    }
                    //CheckList
                    EnemySquad thisSquad = visibleEnemies.Find(x => x != null && x.Squad == player.Squads[i]);
                    if (thisSquad == null)
                    {
                        if (visible)
                        {
                            visibleEnemies.Add(new EnemySquad(player.Squads[i]));
                        }
                    }
                    else
                    {
                        if (visible)
                        {
                            thisSquad.VisibilitySpeed = true;
                        }
                        else
                        {
                            thisSquad.VisibilitySpeed = false;
                        }
                    }
                }
        }

        public TilePriotity[,] CalculatePriorityMap(List<Squad> squads, List<Squad> enemySquads, List<EnemySquad> visibleEnemies,
            List<Point> searchedFields)
        {
            //CreateMap
            TilePriotity[,] map = new TilePriotity[battleField.Tiles.GetLength(0), battleField.Tiles.GetLength(1)];
            for (int x = 0; x < map.GetLength(0);x++ )
            {
                for(int y=0;y<map.GetLength(1);y++)
                {
                    int priority = 100;
                    //For searched
                    float rangeToSearched = 4080;
                    for(int i = 0; i<searchedFields.Count-1;i++)
                    {
                        if (i < searchedFields.Count)
                        {
                            float tempRange = 10*Math.Max(80, Misc.DistanceBetween(x, y, searchedFields[i].X, searchedFields[i].Y) * 20) +
                                Math.Min(80, searchedFields.Count - i);
                            if (rangeToSearched > tempRange)
                            {
                                rangeToSearched = tempRange; //- (tempRange<10 && (searchedFields.Count-i)<7?40:0);
                            }
                        }
                    }
                    priority += (int)rangeToSearched*5;
                    //For visibles
                    float minDistance = 6;
                    for (int i = 0; i < visibleEnemies.Count;i++ )
                    {
                        if(i<visibleEnemies.Count && visibleEnemies[i]!=null)
                        { 
                            float tempDistance = Misc.DistanceBetween(x, y, i<visibleEnemies.Count?visibleEnemies[i].Squad:visibleEnemies[0].Squad);
                            if(tempDistance<minDistance)
                            {
                                minDistance = tempDistance;
                            }
                        }
                    }
                    priority -= (int)minDistance*10;
                    priority *= 10;
                    //For enemies
                    Warlord enemy = this.BattleField.FirstLord!=this?this.BattleField.FirstLord:this.BattleField.SecondLord;
                    for (int i = 0; i < enemySquads.Count;i++ )
                    {
                        if(i<enemySquads.Count)
                        {
                            priority -= (int)Misc.DistanceBetween(x, y, enemySquads[i]);
                        }
                    }
                    //For types
                    priority += priority + (battleField.Tiles[x, y].Type == TileType.allMinus ? -20 : 0) +
                        (battleField.Tiles[x, y].Type == TileType.unbearable ? -100000 : 0);
                    map[x, y] = new TilePriotity(priority +
                        (battleField.Tiles[x, y].Type == TileType.warriorPlus ? 20 : 0), priority +
                        (battleField.Tiles[x, y].Type == TileType.archerPlus ? 20 : 0), priority +
                        (battleField.Tiles[x, y].Type == TileType.magePlus ? 20 : 0),
                        (battleField.Tiles.GetLength(1)-y)*4, y*4,
                        -Math.Abs(battleField.Tiles.GetLength(1)/2-y)*4);

                }
            }
            return map;
        }
        //
        bool CompareStrength (Squad attacker, Squad enemy)
        {
            int attackerValue = 0;
            for(int i = 0; i<attacker.Units.Length;i++)
            {
                if(attacker.Units[i]!=null)
                {
                    attackerValue+=attacker.Units[i].Value;
                }
            }
            int enemyValue = 0;
            for (int i = 0; i < enemy.Units.Length;i++ )
            {
                if (enemy.Units[i] != null)
                {
                    enemyValue += enemy.Units[i].Value;
                }
            }
          /*  if (attacker.UnitClass == Class.Melee && enemy.UnitClass == Class.Mage
                || attacker.UnitClass == Class.Mage && enemy.UnitClass == Class.Archer
                || attacker.UnitClass == Class.Archer && enemy.UnitClass == Class.Melee) attackerValue *= 2;
            if (attacker.UnitClass == Class.Mage && enemy.UnitClass == Class.Melee
                || attacker.UnitClass == Class.Archer && enemy.UnitClass == Class.Mage
                || attacker.UnitClass == Class.Melee && enemy.UnitClass == Class.Archer) enemyValue *= 2;*/
            if (enemy.Ai.Target != attacker) enemyValue /= 4;
            /*if (attacker.UnitClass == Class.Melee)*/ attackerValue *= 10;
            return attackerValue >= enemyValue;
        }
        
        int GetValue(Squad squad, TilePriotity priorValue)
        {
            return (squad.UnitClass == Class.Melee ? priorValue.WarriorPriority :
                squad.UnitClass == Class.Archer ? priorValue.ArcherPriority :
                squad.UnitClass == Class.Mage ? priorValue.MagePriority :  0)+
                (squad.Ai.Role == Role.Left?priorValue.LeftAddition:
                squad.Ai.Role == Role.Main?priorValue.MainAddition:
                squad.Ai.Role == Role.Right?priorValue.RightAddition:0);
        }

        bool CheckForNearbyEnemies(Squad squad, int dist, List<EnemySquad> visibleEnemies)
        {
            Squad enemy = null;
            float distance = float.MaxValue;
            if (visibleEnemies.Count > 0)
            {
                readyToSendArmy = true;
            }
            for (int j = 0; j < visibleEnemies.Count; j++)
            {
                if (j < visibleEnemies.Count)// && visibleEnemies[j] != null)
                {
                    float tempDist = Misc.DistanceBetween(squad, visibleEnemies[j].Squad);
                    if (tempDist < distance)
                    {
                        distance = tempDist;
                        enemy = visibleEnemies[j].Squad;
                    }
                }
            }
            if (distance <= dist)
            {
                squad.Ai.Target = enemy;
                bool cd = false;
                if(squad.UnitClass!=Class.Melee)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        if (squad.Units[i] != null && squad.Units[i].Cd > 0.3) cd = true;
                    }
                }
                if (CompareStrength(squad, enemy) && !cd || squad.Owner.Squads.Count <= 2)
                {
                    squad.Ai.State = State.Beat;
                }
                else
                {
                    squad.Ai.State = State.Flee;
                    Squad helper = null;
                    distance = 10;
                    for (int j = 0; j < squads.Count; j++)
                    {
                        if (squads[j].Ai.State == State.Find || squads[j].Ai.State == State.Wait)
                        {
                            float tempDist = Misc.DistanceBetween(squad, squads[j]);
                            if (tempDist < distance)
                            {
                                helper = squads[j];
                                distance = tempDist;
                            }
                        }
                    }
                    if (helper != null)
                    {
                        helper.Ai.State = State.Help;
                        helper.Ai.Target = squad;
                    }
                }
                return true;
            }
            else return false;
        }

        WarlordOrder AttackPoint (Squad squad, TileObject target)
        {
            if ((squad.UnitClass == Class.Archer || squad.UnitClass == Class.Mage) && target.ToString()=="Squad")
            {
                Squad targetSquad = (Squad)target;
                if(targetSquad.Ai.TempAction == Actions.Move || 
                    (targetSquad.Ai.TempAction!=Actions.Attack &&
                    (targetSquad.Ai.X != targetSquad.Position.X ||
                    targetSquad.Position.Y!=targetSquad.Ai.Y)))
                {
                    float speed = -100;
                    for(int i = 0; i<3;i++)
                    {
                        if(((Squad)target).Units[i]!=null)
                        {
                            speed = ((Squad)target).Units[i].Speed;
                            break;
                        }
                    }
                    int shift = squad.UnitClass == Class.Archer?3:1;
                    if(speed>=0)
                    {
                        shift = (int)(speed / (squad.UnitClass == Class.Archer?120:180));
                    }
                    int x = targetSquad.Position.X;
                    int y = targetSquad.Position.Y;
                    switch (targetSquad.Direction)
                    {
                        case Directions.Down:
                            y += shift;
                            break;
                        case Directions.Left:
                            x -= shift;
                            break;
                        case Directions.Right:
                            x += shift;
                            break;
                        case Directions.Up:
                            y -= shift;
                            break;

                    }
                    return new WarlordOrder(OrderType.Attack,x, y,squad);
                }
                else
                {
                    return new WarlordOrder(OrderType.Attack, target.Position.X, target.Position.Y,squad);
                }
            }
            else
            {
                return new WarlordOrder(OrderType.Attack, target.Position.X, target.Position.Y, squad);
            }
        }

        TilePriotity[,] priorityMap;
        public void OrderUpdate(int step)
        {
            Warlord enemy = this == battleField.FirstLord ? battleField.SecondLord : battleField.FirstLord;
            int[] aliveFlangs = new int[3];
            aliveFlangs[0] = LeftGroup.Count;
            aliveFlangs[1] = MainGroup.Count;
            aliveFlangs[2] = RightGroup.Count;
            if(step==0)
            {
                    UpdateInvisibleList();
                    priorityMap = CalculatePriorityMap(squads, enemy.Squads,
                        visibleEnemies, searchedFields);
                    if (visibleEnemies.Count > 0)
                    {
                        readyToSendArmy = true;
                    }
            }
            else
            {
                int i = step-1;
                float proportion = squads[i].Ai.Role != Role.Summoned ? (float)aliveFlangs[(int)squads[i].Ai.Role] /
                    Math.Max(1, aliveFlangs[0] + aliveFlangs[1] + aliveFlangs[2]) : -1;
                switch (squads[i].Ai.State)
                {
                    case State.Find:
                        if (!CheckForNearbyEnemies(squads[i], 12, visibleEnemies))
                        {
                            Point preferedDirection = new Point(squads[i].Position.X, squads[i].Position.Y);
                            int dirValue = int.MinValue;
                            if (AIClass.CheckCollision(squads[i], squads[i].Position.X, squads[i].Position.Y, 2, 0))
                            {
                                preferedDirection.X = squads[i].Position.X + 2;
                                preferedDirection.Y = squads[i].Position.Y;
                                dirValue = GetValue(squads[i],
                                    priorityMap[squads[i].Position.X + 2, squads[i].Position.Y]);// +
                                //Directions.Right==squads[i].Direction?40:0;
                            }
                            if (AIClass.CheckCollision(squads[i], squads[i].Position.X, squads[i].Position.Y, -2, 0))
                            {
                                int tempValue = GetValue(squads[i],
                                    priorityMap[squads[i].Position.X - 2, squads[i].Position.Y]);// +
                                //Directions.Left == squads[i].Direction ? 40 : 0;
                                if (tempValue > dirValue)
                                {
                                    dirValue = tempValue;
                                    preferedDirection.X = squads[i].Position.X - 2;
                                    preferedDirection.Y = squads[i].Position.Y;
                                }
                            }
                            if (AIClass.CheckCollision(squads[i], squads[i].Position.X, squads[i].Position.Y, 0, 2))
                            {
                                int tempValue = GetValue(squads[i],
                                    priorityMap[squads[i].Position.X, squads[i].Position.Y + 2]);// +
                                //Directions.Down == squads[i].Direction ? 40 : 0;
                                if (tempValue > dirValue)
                                {
                                    dirValue = tempValue;
                                    preferedDirection.X = squads[i].Position.X;
                                    preferedDirection.Y = squads[i].Position.Y + 2;
                                }
                            }
                            if (AIClass.CheckCollision(squads[i], squads[i].Position.X, squads[i].Position.Y, 0, -2))
                            {
                                int tempValue = GetValue(squads[i],
                                    priorityMap[squads[i].Position.X, squads[i].Position.Y - 2]);// +
                                // Directions.Up == squads[i].Direction ? 40 : 0;
                                if (tempValue > dirValue)
                                {
                                    dirValue = tempValue;
                                    preferedDirection.X = squads[i].Position.X;
                                    preferedDirection.Y = squads[i].Position.Y - 2;
                                }
                            }
                            #region Unluck
                            if (preferedDirection.X == squads[i].Position.X &&
                                preferedDirection.Y == squads[i].Position.Y)
                            {
                                if (AIClass.CheckCollision(squads[i], squads[i].Position.X, squads[i].Position.Y, 1, 0))
                                {
                                    preferedDirection.X = squads[i].Position.X + 1;
                                    preferedDirection.Y = squads[i].Position.Y;
                                    dirValue = GetValue(squads[i],
                                        priorityMap[squads[i].Position.X + 1, squads[i].Position.Y]);// +
                                    //Directions.Right==squads[i].Direction?40:0;
                                }
                                if (AIClass.CheckCollision(squads[i], squads[i].Position.X, squads[i].Position.Y, -1, 0))
                                {
                                    int tempValue = GetValue(squads[i],
                                        priorityMap[squads[i].Position.X - 1, squads[i].Position.Y]);// +
                                    //Directions.Left == squads[i].Direction ? 40 : 0;
                                    if (tempValue > dirValue)
                                    {
                                        dirValue = tempValue;
                                        preferedDirection.X = squads[i].Position.X - 1;
                                        preferedDirection.Y = squads[i].Position.Y;
                                    }
                                }
                                if (AIClass.CheckCollision(squads[i], squads[i].Position.X, squads[i].Position.Y, 0, 1))
                                {
                                    int tempValue = GetValue(squads[i],
                                        priorityMap[squads[i].Position.X, squads[i].Position.Y + 1]);// +
                                    //Directions.Down == squads[i].Direction ? 40 : 0;
                                    if (tempValue > dirValue)
                                    {
                                        dirValue = tempValue;
                                        preferedDirection.X = squads[i].Position.X;
                                        preferedDirection.Y = squads[i].Position.Y + 1;
                                    }
                                }
                                if (AIClass.CheckCollision(squads[i], squads[i].Position.X, squads[i].Position.Y, 0, -1))
                                {
                                    int tempValue = GetValue(squads[i],
                                        priorityMap[squads[i].Position.X, squads[i].Position.Y - 1]);// +
                                    // Directions.Up == squads[i].Direction ? 40 : 0;
                                    if (tempValue > dirValue)
                                    {
                                        dirValue = tempValue;
                                        preferedDirection.X = squads[i].Position.X;
                                        preferedDirection.Y = squads[i].Position.Y - 1;
                                    }
                                }
                            }
                            #endregion
                            if (preferedDirection.X == squads[i].Position.X &&
                                preferedDirection.Y == squads[i].Position.Y)
                            {
                                squads[i].Ai.State = State.Wait;
                            }
                            else
                            {
                                orders.Push(new WarlordOrder(OrderType.Move, preferedDirection.X,
                                    preferedDirection.Y, squads[i]));
                            }
                        }
                        break;
                    case State.Beat:
                        if (visibleEnemies.Find(x => x.Squad == squads[i].Ai.Target) != null)
                        {
                            bool cd = false;
                            if (squads[i].UnitClass != Class.Melee)
                            {
                                for (int j = 0; j < 4; j++)
                                {
                                    if (squads[i].Units[j] != null && squads[i].Units[j].Cd > 0.3) cd = true;
                                }
                            }
                            if (cd)
                            {
                                squads[i].Ai.State = State.Flee;
                            }
                            else
                            {
                                orders.Push(AttackPoint(squads[i], squads[i].Ai.Target));
                            }
                        }
                        else
                        {
                            squads[i].Ai.State = State.Find;
                        }
                        break;
                    case State.Flee:
                        if (visibleEnemies.Find(x => x.Squad == squads[i].Ai.Target) != null &&
                            Misc.DistanceBetween(squads[i], squads[i].Ai.Target) < 8 &&
                            ((Squad)(squads[i].Ai.Target)).Ai.State == State.Beat)
                        {
                            orders.Push(new WarlordOrder(OrderType.Move, Math.Min(battleField.Tiles.GetLength(0) - 1,
                                Math.Max(0, -squads[i].Ai.Target.Position.X + 2 * squads[i].Position.X)),
                                Math.Min(battleField.Tiles.GetLength(1), Math.Max(0,
                                -squads[i].Ai.Target.Position.Y + 2 * squads[i].Position.Y)), squads[i]));

                            if (squads[i].Ai.X == squads[i].Position.X && squads[i].Ai.Y == squads[i].Position.Y)
                            {
                                squads[i].Ai.State = State.Beat;
                            }
                        }
                        else
                        {
                            squads[i].Ai.State = State.Find;
                        }
                        break;
                    case State.Help:
                        if (squads[i].Ai.Target != null &&
                            visibleEnemies.Find(x => x.Squad == ((Squad)squads[i].Ai.Target).Ai.Target) != null &&
                            ((Squad)(squads[i].Ai.Target)).Ai.State == State.Flee)
                        {
                            orders.Push(AttackPoint(squads[i], ((Squad)squads[i].Ai.Target).Ai.Target));
                        }
                        else
                        {
                            squads[i].Ai.State = State.Find;
                        }
                        break;
                    case State.Hold:
                        //CheckForNearbyEnemies(tempSquads[i], 4, tempVisibleEnemies);
                        //TODO selfcheck
                        if (squads[i].UnitClass != Class.Melee)
                        {
                            if (Misc.DistanceBetween(squads[i].Ai.Target, squads[i]) > 4)
                            {
                                squads[i].Ai.Target = null;
                                for (int j = 0; j < visibleEnemies.Count; j++)
                                {
                                    if (Misc.DistanceBetween(squads[i], visibleEnemies[j].Squad) <= 4)
                                    {
                                        squads[i].Ai.Target = visibleEnemies[j].Squad;
                                        break;
                                    }
                                }
                            }
                            if (squads[i].Ai.Target != null)
                            {
                                orders.Push(AttackPoint(squads[i], squads[i].Ai.Target));
                            }
                            else
                            {
                                orders.Push(new WarlordOrder(OrderType.Move, squads[i].Position.X,
                                    squads[i].Position.Y, squads[i]));
                            }
                        }
                        break;
                    case State.Wait:
                        CheckForNearbyEnemies(squads[i], 12, visibleEnemies);
                        break;
                    case State.MoveForward:
                        if (readyToSendArmy)
                        {
                            orders.Push(new WarlordOrder(OrderType.Move, battleField.Tiles.GetLength(0) / 7 *
                                (side ? 6 : 1), squads[i].Position.Y, squads[i]));
                            if (!CheckForNearbyEnemies(squads[i], 12, visibleEnemies) &&
                                (Math.Abs(squads[i].Position.X - battleField.Tiles.GetLength(0) / 7 * (side ? 6 : 1)) <= 5))
                            {
                                squads[i].Ai.State = State.Find;
                            }
                        }
                        break;
                }
            }
        }
        
        
        void OrderUpdate()
        {
            while (thinking)
            {
                if (battleField.FirstLord != null && battleField.SecondLord != null)
                {
                    if (!suspendThinking && !beforeStart)
                    {
                        bool b = true;
                        Warlord enemy = this == battleField.FirstLord ? battleField.SecondLord : battleField.FirstLord;
                        List<Squad> tempSquads = new List<Squad>();
                        List<Squad> tempEnemySquads = new List<Squad>();
                        List<EnemySquad> tempVisibleEnemies = new List<EnemySquad>();
                        List<Point> tempSearchedFields = new List<Point>();
                        try
                        {
                            tempSquads.AddRange(this.squads);
                            tempEnemySquads.AddRange(enemy.Squads);
                            tempVisibleEnemies.AddRange(this.visibleEnemies);
                            tempSearchedFields.AddRange(this.searchedFields);
                        }
                        catch
                        {
                            b = false;
                        }
                        Thread.Sleep(30);
                        if (b)
                        {
                            Stack<WarlordOrder> orders = new Stack<WarlordOrder>();
                            TilePriotity[,] priorityMap = CalculatePriorityMap(tempSquads, tempEnemySquads,
                                tempVisibleEnemies, tempSearchedFields);
                            //
                            int[] aliveFlangs = new int[3];
                            aliveFlangs[0] = LeftGroup.Count;
                            aliveFlangs[1] = MainGroup.Count;
                            aliveFlangs[2] = RightGroup.Count;
                            // continue;
                            Thread.Sleep(30);
                            if (tempVisibleEnemies.Count > 0)
                            {
                                readyToSendArmy = true;
                            }
                            for (int i = 0; i < tempSquads.Count; i++)
                            {
                                float proportion = tempSquads[i].Ai.Role != Role.Summoned ? (float)aliveFlangs[(int)tempSquads[i].Ai.Role] /
                                    Math.Max(1, aliveFlangs[0] + aliveFlangs[1] + aliveFlangs[2]) : -1;
                                //TODO main logic
                                switch (tempSquads[i].Ai.State)
                                {
                                    //TODO state logic
                                    case State.Find:
                                        if (!CheckForNearbyEnemies(tempSquads[i], 12, tempVisibleEnemies))
                                        {
                                            Point preferedDirection = new Point(tempSquads[i].Position.X, tempSquads[i].Position.Y);
                                            int dirValue = int.MinValue;
                                            if (AIClass.CheckCollision(tempSquads[i], tempSquads[i].Position.X, tempSquads[i].Position.Y, 2, 0))
                                            {
                                                preferedDirection.X = tempSquads[i].Position.X + 2;
                                                preferedDirection.Y = tempSquads[i].Position.Y;
                                                dirValue = GetValue(tempSquads[i],
                                                    priorityMap[tempSquads[i].Position.X + 2, tempSquads[i].Position.Y]);// +
                                                //Directions.Right==squads[i].Direction?40:0;
                                            }
                                            if (AIClass.CheckCollision(tempSquads[i], tempSquads[i].Position.X, tempSquads[i].Position.Y, -2, 0))
                                            {
                                                int tempValue = GetValue(tempSquads[i],
                                                    priorityMap[tempSquads[i].Position.X - 2, tempSquads[i].Position.Y]);// +
                                                //Directions.Left == squads[i].Direction ? 40 : 0;
                                                if (tempValue > dirValue)
                                                {
                                                    dirValue = tempValue;
                                                    preferedDirection.X = tempSquads[i].Position.X - 2;
                                                    preferedDirection.Y = tempSquads[i].Position.Y;
                                                }
                                            }
                                            if (AIClass.CheckCollision(tempSquads[i], tempSquads[i].Position.X, tempSquads[i].Position.Y, 0, 2))
                                            {
                                                int tempValue = GetValue(tempSquads[i],
                                                    priorityMap[tempSquads[i].Position.X, tempSquads[i].Position.Y + 2]);// +
                                                //Directions.Down == squads[i].Direction ? 40 : 0;
                                                if (tempValue > dirValue)
                                                {
                                                    dirValue = tempValue;
                                                    preferedDirection.X = tempSquads[i].Position.X;
                                                    preferedDirection.Y = tempSquads[i].Position.Y + 2;
                                                }
                                            }
                                            if (AIClass.CheckCollision(tempSquads[i], tempSquads[i].Position.X, tempSquads[i].Position.Y, 0, -2))
                                            {
                                                int tempValue = GetValue(tempSquads[i],
                                                    priorityMap[tempSquads[i].Position.X, tempSquads[i].Position.Y - 2]);// +
                                                // Directions.Up == squads[i].Direction ? 40 : 0;
                                                if (tempValue > dirValue)
                                                {
                                                    dirValue = tempValue;
                                                    preferedDirection.X = tempSquads[i].Position.X;
                                                    preferedDirection.Y = tempSquads[i].Position.Y - 2;
                                                }
                                            }
                                            #region Unluck
                                            if (preferedDirection.X == tempSquads[i].Position.X &&
                                                preferedDirection.Y == tempSquads[i].Position.Y)
                                            {
                                                if (AIClass.CheckCollision(tempSquads[i], tempSquads[i].Position.X, tempSquads[i].Position.Y, 1, 0))
                                                {
                                                    preferedDirection.X = tempSquads[i].Position.X + 1;
                                                    preferedDirection.Y = tempSquads[i].Position.Y;
                                                    dirValue = GetValue(tempSquads[i],
                                                        priorityMap[tempSquads[i].Position.X + 1, tempSquads[i].Position.Y]);// +
                                                    //Directions.Right==squads[i].Direction?40:0;
                                                }
                                                if (AIClass.CheckCollision(tempSquads[i], tempSquads[i].Position.X, tempSquads[i].Position.Y, -1, 0))
                                                {
                                                    int tempValue = GetValue(tempSquads[i],
                                                        priorityMap[tempSquads[i].Position.X - 1, tempSquads[i].Position.Y]);// +
                                                    //Directions.Left == squads[i].Direction ? 40 : 0;
                                                    if (tempValue > dirValue)
                                                    {
                                                        dirValue = tempValue;
                                                        preferedDirection.X = tempSquads[i].Position.X - 1;
                                                        preferedDirection.Y = tempSquads[i].Position.Y;
                                                    }
                                                }
                                                if (AIClass.CheckCollision(tempSquads[i], tempSquads[i].Position.X, tempSquads[i].Position.Y, 0, 1))
                                                {
                                                    int tempValue = GetValue(tempSquads[i],
                                                        priorityMap[tempSquads[i].Position.X, tempSquads[i].Position.Y + 1]);// +
                                                    //Directions.Down == squads[i].Direction ? 40 : 0;
                                                    if (tempValue > dirValue)
                                                    {
                                                        dirValue = tempValue;
                                                        preferedDirection.X = tempSquads[i].Position.X;
                                                        preferedDirection.Y = tempSquads[i].Position.Y + 1;
                                                    }
                                                }
                                                if (AIClass.CheckCollision(tempSquads[i], tempSquads[i].Position.X, tempSquads[i].Position.Y, 0, -1))
                                                {
                                                    int tempValue = GetValue(tempSquads[i],
                                                        priorityMap[tempSquads[i].Position.X, tempSquads[i].Position.Y - 1]);// +
                                                    // Directions.Up == squads[i].Direction ? 40 : 0;
                                                    if (tempValue > dirValue)
                                                    {
                                                        dirValue = tempValue;
                                                        preferedDirection.X = tempSquads[i].Position.X;
                                                        preferedDirection.Y = tempSquads[i].Position.Y - 1;
                                                    }
                                                }
                                            }
                                            #endregion
                                            if (preferedDirection.X == tempSquads[i].Position.X &&
                                                preferedDirection.Y == tempSquads[i].Position.Y)
                                            {
                                                tempSquads[i].Ai.State = State.Wait;
                                            }
                                            else
                                            {
                                                orders.Push(new WarlordOrder(OrderType.Move, preferedDirection.X,
                                                    preferedDirection.Y, tempSquads[i]));
                                            }
                                        }

                                        break;
                                    case State.Beat:
                                        if (tempVisibleEnemies.Find(x => x.Squad == tempSquads[i].Ai.Target) != null)
                                        {
                                            bool cd = false;
                                            if (tempSquads[i].UnitClass != Class.Melee)
                                            {
                                                for (int j = 0; j < 4; j++)
                                                {
                                                    if (tempSquads[i].Units[j] != null && tempSquads[i].Units[j].Cd > 0.3) cd = true;
                                                }
                                            }
                                            if (cd)
                                            {
                                                tempSquads[i].Ai.State = State.Flee;
                                            }
                                            else
                                            {
                                                orders.Push(AttackPoint(tempSquads[i], tempSquads[i].Ai.Target));
                                            }
                                        }
                                        else
                                        {
                                            tempSquads[i].Ai.State = State.Find;
                                        }
                                        break;
                                    case State.Flee:
                                        if (tempVisibleEnemies.Find(x => x.Squad == tempSquads[i].Ai.Target) != null &&
                                            Misc.DistanceBetween(tempSquads[i], tempSquads[i].Ai.Target) < 8 &&
                                            ((Squad)(tempSquads[i].Ai.Target)).Ai.State == State.Beat)
                                        {
                                            orders.Push(new WarlordOrder(OrderType.Move, Math.Min(battleField.Tiles.GetLength(0) - 1,
                                                Math.Max(0, -tempSquads[i].Ai.Target.Position.X + 2 * tempSquads[i].Position.X)),
                                                Math.Min(battleField.Tiles.GetLength(1), Math.Max(0,
                                                -tempSquads[i].Ai.Target.Position.Y + 2 * tempSquads[i].Position.Y)), tempSquads[i]));

                                            if (tempSquads[i].Ai.X == tempSquads[i].Position.X && tempSquads[i].Ai.Y == tempSquads[i].Position.Y)
                                            {
                                                tempSquads[i].Ai.State = State.Beat;
                                            }
                                        }
                                        else
                                        {
                                            tempSquads[i].Ai.State = State.Find;
                                        }
                                        break;
                                    case State.Help:
                                        if (tempSquads[i].Ai.Target != null &&
                                            tempVisibleEnemies.Find(x => x.Squad == ((Squad)tempSquads[i].Ai.Target).Ai.Target) != null &&
                                            ((Squad)(tempSquads[i].Ai.Target)).Ai.State == State.Flee)
                                        {
                                            orders.Push(AttackPoint(tempSquads[i], ((Squad)tempSquads[i].Ai.Target).Ai.Target));
                                        }
                                        else
                                        {
                                            tempSquads[i].Ai.State = State.Find;
                                        }
                                        break;
                                    case State.Hold:
                                        //CheckForNearbyEnemies(tempSquads[i], 4, tempVisibleEnemies);
                                        //TODO selfcheck
                                        if (tempSquads[i].UnitClass != Class.Melee)
                                        {
                                            if (Misc.DistanceBetween(tempSquads[i].Ai.Target, tempSquads[i]) > 4)
                                            {
                                                tempSquads[i].Ai.Target = null;
                                                for (int j = 0; j < tempVisibleEnemies.Count; j++)
                                                {
                                                    if (Misc.DistanceBetween(tempSquads[i], tempVisibleEnemies[j].Squad) <= 4)
                                                    {
                                                        tempSquads[i].Ai.Target = tempVisibleEnemies[j].Squad;
                                                        break;
                                                    }
                                                }
                                            }
                                            if (tempSquads[i].Ai.Target != null)
                                            {
                                                orders.Push(AttackPoint(tempSquads[i], tempSquads[i].Ai.Target));
                                            }
                                            else
                                            {
                                                orders.Push(new WarlordOrder(OrderType.Move, tempSquads[i].Position.X,
                                                    tempSquads[i].Position.Y, tempSquads[i]));
                                            }
                                        }
                                        break;
                                    case State.Wait:
                                        CheckForNearbyEnemies(tempSquads[i], 12, tempVisibleEnemies);
                                        break;
                                    case State.MoveForward:
                                        if (readyToSendArmy)
                                        {
                                            orders.Push(new WarlordOrder(OrderType.Move, battleField.Tiles.GetLength(0) / 7 *
                                                (side ? 6 : 1), tempSquads[i].Position.Y, tempSquads[i]));
                                            if (!CheckForNearbyEnemies(tempSquads[i], 12, tempVisibleEnemies) &&
                                                (Math.Abs(tempSquads[i].Position.X - battleField.Tiles.GetLength(0) / 7 * (side ? 6 : 1)) <= 5))
                                            {
                                                tempSquads[i].Ai.State = State.Find;
                                            }

                                        }
                                        break;
                                }
                                Thread.Sleep(6);
                            }
                            if (this.orders.Count == 0)
                            {
                                this.orders = orders;
                            }
                        }
                    }
                    else
                    {
                        Thread.Sleep(100);
                    }
                }
            }
        }
        #endregion
    }
}
