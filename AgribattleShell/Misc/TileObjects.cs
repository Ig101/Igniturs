using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ignitus;

namespace AgribattleShell.Engine
{
    delegate void AIBehavior(Squad actor, float milliseconds);
    class AiVars
    {
        Point edge;
        Role role;
        State state;

        Stack<APoint> tempPath;

        int wantedX;
        int wantedY;

        int x;
        int y;
        AIBehavior behavior;

        Actions tempAction;
        int tempX;
        int tempY;

        bool findTarget;
        TileObject target;
        Tile tileTarget;
        Skill[] tempSkills;

        public Tile TileTarget { get { return tileTarget; } set { tileTarget = value; } }
        public Role Role { get { return role; } set { role = value; } }
        public State State { get { return state; } set { state = value; } }
        public Stack<APoint> TempPath { get { return tempPath; } set { tempPath = value; } }
        public Skill[] TempSkills { get { return tempSkills; } }
        public int WantedX { get { return wantedX < 0 ? 0 : wantedX > edge.Y ? edge.Y : wantedX; } set { wantedX = value; } }
        public int WantedY { get { return wantedY < 0 ? 0 : wantedY > edge.Y ? edge.Y : wantedY; } set { wantedY = value; } }
        public Actions TempAction { get { return tempAction; } set { 
            tempAction = value; 
        } }
        public int TempX { get { return tempX; } set { tempX = value; } }
        public int TempY { get { return tempY; } 
            set { tempY = value; } }
        public int X
        {
            get { return x < 0 ? 0 : x > edge.X ? edge.X : x; } 
            set { x = value; } }
        public int Y { get { return y<0?0:y>edge.Y?edge.Y:y; } set { y = value; } }
        public AIBehavior Behavior { get { return behavior; } }
        public bool FindTarget { get { return findTarget; } set 
        { 
            findTarget = value; } 
        }
        public TileObject Target { get { return target; } set {
            //if (target!=null && target.ToString() == "Squad")
                target = value;
            //else target = null;
        }
        }

        public AiVars(Squad owner, AIBehavior behavior, Skill[] tempSkills, Role role)
        {
            edge = new Point(owner.Owner.BattleField.Tiles.GetLength(0)-1, owner.Owner.BattleField.Tiles.GetLength(1)-1);
            this.State = State.MoveForward;
            this.Role = role;
            this.tempPath = new Stack<APoint>();
            this.tempSkills = tempSkills;
            this.behavior = behavior;
            this.x = owner.Position.X;
            this.y = owner.Position.Y;
            this.tempX = x;
            this.tempY = y;
            tempAction = Actions.Stand;
            this.FindTarget = true;
        }

        public void Update()
        {
            if(tempAction == Actions.Stand)
            {
                this.X = this.WantedX;
                this.Y = this.WantedY;
            }
        }
    }

    class Squad: TileObject
    {
        AiVars ai;
        Actor[] units = new Actor[4];
        Class unitClass;
        Directions direction;

        public float SquadSpeed
        {
            get
            {
                float min = float.MaxValue;
                for(int i = 0; i<units.Length;i++)
                {
                    if(units[i]!=null && units[i].Speed<min)
                    {
                        min = units[i].Speed;
                    }
                }
                return min;
            }
        }
        public Directions Direction { get { return direction; } set { direction = value; } }
        public float Angle
        {
            get
            {
                switch (Direction)
                {
                    case Directions.Right:
                        return 0f;
                    case Directions.Down:
                        return MathHelper.PiOver2;
                    case Directions.Up:
                        return -MathHelper.PiOver2;
                    default:
                        return MathHelper.Pi;
                }
            }
        }
        public Class UnitClass { get { return unitClass; } }
        public AiVars Ai { get { return ai; } }
        public Actor[] Units { get { return units; } }

        public Squad (Scene parent, Warlord owner, Actor native, Tile position, int number, Directions direction, Role role, 
            DamagedEvent onDamage):
            base (position, owner, onDamage)
        {
            this.direction = direction;
            this.ai = new AiVars(this, native.NativeBehavior, native.Skills, role);
            /*switch(native.Name)
            {
                case "order_warrior":
                    this.ai = new AiVars(this, AIClass.KnightBehavior,native.Skills,role);
                    break;
                case "order_archer":
                    this.ai = new AiVars(this, AIClass.ArcherBehavior,native.Skills,role);
                    break;
                case "order_mage":
                    this.ai = new AiVars(this, AIClass.ArcherBehavior,native.Skills,role);
                    break;
            }*/
            ai.X = position.X;
            ai.Y = position.Y;
            ai.WantedX = position.X;
            ai.WantedY = position.Y;
            this.unitClass = native.UnitClass;
            for(int i = 0; i<number;i++)
            {
                int x = 0;
                int y = 0;
                float ownX = 0;
                float ownY = 0;
                float angle=0;
                switch(number)
                {
                    case 2:
                        if (direction == Directions.Left || direction == Directions.Right)
                        {
                            switch (i)
                            {
                                case 1:
                                    x = (int)(Scene.tileSize * (position.X + 0.25f));
                                    y = (int)(Scene.tileSize * (position.Y + 0.5f));
                                    ownX = 0.25f;
                                    ownY = 0.5f;
                                    break;
                                default:
                                    ownX = 0.75f;
                                    ownY = 0.5f;
                                    x = (int)(Scene.tileSize * (position.X + 0.75f));
                                    y = (int)(Scene.tileSize * (position.Y + 0.5f));
                                    break;
                            }
                        }
                        else
                        {
                            switch (i)
                            {
                                case 1:
                                    ownX = 0.5f;
                                    ownY = 0.25f;
                                    x = (int)(Scene.tileSize * (position.X + 0.5f));
                                    y = (int)(Scene.tileSize * (position.Y + 0.25f));
                                    break;
                                default:
                                    ownX = 0.5f;
                                    ownY = 0.75f;
                                    x = (int)(Scene.tileSize * (position.X + 0.5f));
                                    y = (int)(Scene.tileSize * (position.Y + 0.75f));
                                    break;
                            }
                        }
                        break;
                    case 3:
                    case 4:
                        switch(i)
                        { 
                            case 0:
                                ownX = 0.75f;
                                ownY = 0.25f;
                                x = (int)(Scene.tileSize * (position.X + 0.75f));
                                y = (int)(Scene.tileSize * (position.Y + 0.25f));
                                break;
                            case 1:
                                ownX = 0.25f;
                                ownY = 0.25f;
                                x = (int)(Scene.tileSize * (position.X + 0.25f));
                                y = (int)(Scene.tileSize * (position.Y + 0.25f));
                                break;
                            case 2:
                                ownX = 0.75f;
                                ownY = 0.75f;
                                x = (int)(Scene.tileSize * (position.X + 0.75f));
                                y = (int)(Scene.tileSize * (position.Y + 0.75f));
                                break;
                            default:
                                ownX = 0.25f;
                                ownY = 0.75f;
                                x = (int)(Scene.tileSize * (position.X + 0.25f));
                                y = (int)(Scene.tileSize * (position.Y + 0.75f));
                                break;
                        }
                        break;
                    default:
                        ownX = 0.5f;
                        ownY = 0.5f;
                        x = (int)(Scene.tileSize * (position.X + 0.5f));
                        y = (int)(Scene.tileSize * (position.Y + 0.5f));
                        break;
                }
                switch(direction)
                {
                    case Directions.Right:
                        angle = 0;
                        break;
                    case Directions.Left:
                        angle = MathHelper.Pi;
                        break;
                    case Directions.Up:
                        angle = MathHelper.PiOver2;
                        break;
                    case Directions.Down:
                        angle = -MathHelper.PiOver2;
                        break;
                }
                this.direction = direction;
                units[i] = new Actor(parent, x, y, angle, native,ownX,ownY);
                units[i].TempSquad = this;
                parent.Units.Add(units[i]);
            }
        }

        public void ChangePosition(int x, int y)
        {
            Position.TempObject = null;
            Position = Owner.BattleField.Tiles[x, y];
            Owner.BattleField.Tiles[x, y].TempObject = this;
        }


        public void IssueMoveOrder (int x, int y)
        {
            ai.WantedX = x;
            ai.WantedY = y;
            ai.FindTarget = false;
            if(ai.TempPath!=null) ai.TempPath.Clear();
        }

        public void IssueAttackOrder(int x, int y)
        {
            ai.WantedX = x;
            ai.WantedY = y;
            ai.FindTarget = true;
            if(ai.TempPath!=null) ai.TempPath.Clear();
        }

        public Scene GetScene ()
        {
            for (int i=0; i<4;i++)
            {
                if (units[i] != null) return units[i].Parent;
            }
            return null;
        }

        public override string ToString()
        {
            return "Squad";
        }

        //DamageMethods
        public static void StandartDamage (int damage, AttackType type, TileObject obj)
        {
            for(int i = 0; i<4;i++)
            {
                Squad squad = (Squad)obj;
                if(squad.Units[i] != null)
                {
                    squad.Units[i].Damage(damage, type);
                    if(damage<0)
                    {
                        squad.Owner.BattleField.CreateEffect((int)squad.Units[i].X, (int)squad.Units[i].Y, (int)squad.Units[i].Z, 1f,
                            "heal_effect", 0.2f, 0, squad.Owner, false);
                    }
                }
            }
        }
    }

    class Barrier: TileObject
    {
        GameObject[] objects;

        public GameObject[] Objects { get { return objects; } set { objects = value; } }

        public Barrier (GameObject[] objects, Tile position, Warlord owner, DamagedEvent onDamage)
            :base(position,owner,onDamage)
        {
            this.objects = objects;
        }

        public void DestroyIt()
        {
            for(int i = 0; i<objects.Length;i++)
            {
                Owner.BattleField.DestroyObjectWithoutCorpse(objects[i]);
            }
        }

        public override string ToString()
        {
            return "Barrier";
        }

        public static void HeroResurrectionTimer (object[] objs)
        {
            Barrier barrier = ((Barrier)objs[0]);
            barrier.Position.TempObject = null;
            barrier.Owner.CreateSquad((Actor)barrier.Owner.BattleField.Natives["hero"], barrier.Position.X,
                barrier.Position.Y, ReserveUnit.CalculatePreferableDirection(barrier.Owner.VisibleEnemies, barrier.Owner.Side,
                barrier.Position.X, barrier.Position.Y), Role.Summoned);
        }

        public static void HeroResurrection(int damage, AttackType type, TileObject obj)
        {
            if (damage < 0)
            {
                Barrier barrier = ((Barrier)obj);
                obj.Owner.BattleField.PlaySound(barrier.Objects[0], "hero_resurrection");
                barrier.DestroyIt();
               /* for (int i = 0; i < barrier.Objects.Length; i++)
                {
                    barrier.Objects[i].Parent.DestroyObjectWithoutCorpse(barrier.Objects[i]);
                }*/
                barrier.Owner.BattleField.CreateEffect((int)((barrier.Position.X + 0.5f) * Scene.tileSize), 
                    (int)((barrier.Position.Y + 0.5f) * Scene.tileSize), 0, 0.9f,
                    "resurrection_effect", 0.2f, 0, barrier.Owner, false);
                barrier.Owner.BattleField.Timers.Add(new Timer(0.1f, HeroResurrectionTimer, new object[] { barrier }));
            }
        }
    }

    abstract class TileObject
    {
        public delegate void DamagedEvent(int damage, AttackType type, TileObject obj);

        Tile position;
        Warlord owner;
        DamagedEvent onDamage;

        public DamagedEvent OnDamage { get { return onDamage; } }
        public Warlord Owner { get { return owner; } set { owner = value; } }
        public Tile Position { get { return position; } set 
        { 
            position = value; 
            if(owner!=null)
            {
                owner.AddNewSearchedPoint(position.X, position.Y);
            }
        } }

        public TileObject (Tile position, Warlord owner, DamagedEvent onDamage)
        {
            this.onDamage = onDamage;
            this.owner = owner;
            this.position=position;
        }
    }
}
