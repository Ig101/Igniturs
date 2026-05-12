using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgribattleShell.Engine
{
    static class AIClass
    {
        static Directions GetDirection (Squad squad)
        {
            if (squad.Ai.TempX - squad.Position.X < 0)
            {
                return Directions.Left;
            }
            else if (squad.Ai.TempX - squad.Position.X > 0)
            {
                return Directions.Right;
            }
            else if (squad.Ai.TempY - squad.Position.Y < 0)
            {
                return Directions.Up;
            }
            else if (squad.Ai.TempY - squad.Position.Y > 0)
            {
                return Directions.Down;
            }
            else
            {
                return squad.Direction;
            }
        }

        public static bool CheckCollision (Squad squad, int x, int y, int shiftX, int shiftY)
        {
            int tempX = x + shiftX;
            int tempY = y + shiftY;
            bool b = true;
            for (int i = 0; i < squad.Units.Length; i++)
            {
                if (squad.Units[i] != null)
                {
                    b = b && squad.Units[i].CollisionCheck(tempX, tempY, x, y);
                }
            }
            return b;
        }

        static bool CheckCollision (Squad squad, int x, int y, ref TileObject tempObject)
        {
            //if (tempShift == 0) tempShift = secondShift;
            squad.Ai.TempX = x;
            squad.Ai.TempY = y;
            bool b = true;
            for (int i = 0; i < squad.Units.Length; i++)
            {
                if (squad.Units[i] != null)
                {
                    b = b && squad.Units[i].CollisionCheck(squad.Ai.TempX, squad.Ai.TempY, ref tempObject);
                }
            }
            return b;
        }
        
        static Point FindNearestPoint (Squad squad, Scene scene)
        {
            Vector2 squadPosition = new Vector2(0, 0);
            int number=0;
            for(int i = 0;i<4;i++)
            {
                if(squad.Units[i]!=null)
                {
                    squadPosition += new Vector2(squad.Units[i].X, squad.Units[i].Y);
                    number++;
                }
            }
            squadPosition /= number;
            Point newPosition = new Point((int)(squadPosition.X / Scene.tileSize), (int)(squadPosition.Y / Scene.tileSize));
            Tile newTile = scene.Tiles[newPosition.X, newPosition.Y];
            if ((newTile.TempObject == null || newTile.TempObject==squad)&& !newTile.Unbearable)
            {
                return newPosition;
            }
            else
            {
                return new Point(squad.Position.X, squad.Position.Y);
            }
        }

        static TileObject StandartBehavior (Squad squad, float milliseconds)
        {
            TileObject gottenObject=null;
            AiVars ai = squad.Ai;
            bool b;
            Actions prevAction = ai.TempAction;
            //CheckSituation
            if(ai.TempAction == Actions.Stand)
            {
                b = true;
                foreach (Actor act in squad.Units)
                {
                    if (act != null)
                    {
                        bool move = false;
                        //act.Move = false;
                        act.WantedAngle = squad.Angle;
                        act.PrevDist = -1;
                        Point bestPosition = FindNearestPoint(squad, squad.GetScene());
                        if (bestPosition.X != squad.Position.X || bestPosition.Y != squad.Position.Y)
                        {
                            squad.Position.TempObject = null;
                            squad.Position = squad.GetScene().Tiles[bestPosition.X, bestPosition.Y];
                            ai.TempX = bestPosition.X;
                            ai.TempY = bestPosition.Y;
                            squad.Position.TempObject = squad;
                        }
                        float deltaPosX = Math.Abs((act.OwnPositionX + squad.Position.X) * Scene.tileSize - act.X);
                        float deltaPosY = Math.Abs((act.OwnPositionY + squad.Position.Y) * Scene.tileSize - act.Y);
                        if (deltaPosX > 4f || deltaPosY > 4f)
                        {
                            b = false;
                            bool back = false;
                            act.WantedAngle = Misc.AngleBetween(act, (act.OwnPositionX + squad.Position.X) * Scene.tileSize,
                                (act.OwnPositionY + squad.Position.Y) * Scene.tileSize);
                            if (/*deltaPosX + deltaPosY < 30 &&*/ Math.Abs(act.WantedAngle - act.Angle)>0.05f && Math.Abs(act.WantedAngle - act.Angle) < 6.23)
                            {
                                back = true;
                                act.WantedAngle += MathHelper.Pi;
                            }
                            if (Math.Abs(act.WantedAngle - act.Angle)<0.01f || Math.Abs(act.WantedAngle - act.Angle) > 6.25f)
                            {
                                move = true;
                                act.Back = back;
                            }
                            else
                            {
                                move = false;
                                act.Back = false;
                            }
                        }
                        else if (act.Angle != act.WantedAngle && Math.Abs(act.Angle - act.WantedAngle) < MathHelper.TwoPi)
                        {
                            b = false;
                            move = false;
                            act.X = (act.OwnPositionX + squad.Position.X) * Scene.tileSize;
                            act.Y = (act.OwnPositionY + squad.Position.Y) * Scene.tileSize;
                        }
                        if (move != act.Move) act.Move = move;
                    }
                }
                if ((ai.X != squad.Position.X || ai.Y != squad.Position.Y) && b)
                {
                    if (ai.TempPath!=null && ai.TempPath.Count==0)
                    {
                        squad.GetScene().PathFinder.AddRequest(squad, new Point(ai.X, ai.Y));
                    }
                    else if (ai.TempPath!=null)
                    {
                        APoint nextPoint = ai.TempPath.Peek();
                        if (!CheckCollision(squad, nextPoint.X, nextPoint.Y, ref gottenObject))
                        {
                            if (nextPoint.X == ai.X && nextPoint.Y == ai.Y)
                            {
                                foreach (Actor act in squad.Units)
                                {
                                    if (act != null)
                                    {
                                        act.Move = false;
                                    }
                                }
                                ai.WantedX = squad.Position.X;
                                ai.WantedY = squad.Position.Y;
                                ai.X = squad.Position.X;
                                ai.Y = squad.Position.Y;
                                //ai.FindTarget = true;
                            }
                            else
                            {
                                squad.GetScene().PathFinder.AddRequest(squad, new Point(ai.X, ai.Y));
                            }
                        }
                        else
                        {
                            ai.TempX = nextPoint.X;
                            ai.TempY = nextPoint.Y;
                            Directions tempDirection = GetDirection(squad);
                            if(tempDirection == squad.Direction)
                            {
                                squad.Owner.BattleField.Tiles[ai.TempX, ai.TempY].TempObject = squad;
                                ai.TempAction = Actions.Move;
                                foreach(Actor act in squad.Units)
                                {
                                    if(act!=null && act.Move!=true)
                                    {
                                        act.MoveForAI = true;
                                    }
                                }
                            }
                            else
                            {
                                ai.TempAction = Actions.Rotate;
                                foreach (Actor act in squad.Units)
                                {
                                    if (act != null)
                                    {
                                        act.Move = false;
                                    }
                                }
                            }
                        }
                    }
                }
                else if (b)
                {
                    foreach (Actor act in squad.Units)
                    {
                        if (act != null)
                        {
                            act.Move = false;
                        }
                    }
                    //ai.FindTarget = true;
                }
            }
            switch (ai.TempAction)
            {                    
                case Actions.Move:
                    bool bM = true;
                    bool canMove = true;
                    foreach (Actor act in squad.Units)
                    {
                        if (act != null && act.Sprite.Animation != act.Sprite.StandAnimation)
                        {
                            canMove = false;
                        }
                    }
                    foreach (Actor act in squad.Units)
                    {
                        if (act != null)
                        {
                            act.Back = false;
                            if(canMove) act.Move = true;
                            float dist = Misc.DistanceBetween((ai.TempX + act.OwnPositionX) * Scene.tileSize,
                                (ai.TempY + act.OwnPositionY) * Scene.tileSize, act);
                            if ((dist >= act.PrevDist && act.PrevDist>=0) ||
                                act.Parent.GetTile(act.X, act.Y).TempObject != squad)
                            {
                                if (dist < Scene.tileSize / 2)
                                {
                                    act.X = (ai.TempX + act.OwnPositionX) * Scene.tileSize;
                                    act.Y = (ai.TempY + act.OwnPositionY) * Scene.tileSize;
                                    //StandartBehavior(squad,milliseconds);
                                    act.MoveForAI = false;
                                }
                                else
                                {
                                    act.PrevDist = -1;
                                    bM = false;
                                }
                            }
                            else
                            {
                                act.PrevDist =dist; 
                                bM = false;
                            }
                        }
                    }
                    if (bM)
                    {
                        squad.ChangePosition(ai.TempX, ai.TempY);
                        squad.Ai.TempAction = Actions.Stand;
                        if(ai.TempPath.Count>0) ai.TempPath.Pop();
                    }
                    break;
                case Actions.Rotate:
                    Directions neededDir;
                    if (squad.Ai.TempX - squad.Position.X < 0)
                    {
                        neededDir = Directions.Left;
                    }
                    else if (squad.Ai.TempX - squad.Position.X > 0)
                    {
                        neededDir = Directions.Right;
                    }
                    else if (squad.Ai.TempY - squad.Position.Y < 0)
                    {
                        neededDir = Directions.Up;
                    }
                    else if (squad.Ai.TempY - squad.Position.Y > 0)
                    {
                        neededDir = Directions.Down;
                    }
                    else
                    {
                        neededDir = squad.Direction;
                    }
                    squad.Direction = neededDir;
                    float neededAngle = squad.Angle;
                    b = true;
                    foreach (Actor act in squad.Units)
                    {
                        if (act != null)
                        {
                            act.Move = false;
                            act.WantedAngle = neededAngle;
                            if (Math.Abs(act.Angle - neededAngle) >= 0.03f && Math.Abs(act.Angle - neededAngle) < 6.25f)
                            {
                                b = false;
                            }
                        }
                    }
                    if (b)
                    {
                        ai.TempAction = Actions.Stand;
                    }
                    break;
            }
            if (prevAction != ai.TempAction && prevAction==Actions.Stand && !squad.Owner.SuspendThinking)
            {
                //TODO fixAnimationBugs
                return StandartBehavior(squad, milliseconds);
            }
            else
            {
                return gottenObject;
            }
        }

        static bool FindEnemy (int x, int y, Squad squad, bool heard)
        {
            bool b = true;
            foreach(Actor act in squad.Units)
            {
                if(act!=null)
                {
                    TileObject n=null;
                    b = b && (act.CollisionCheck(x, y, ref n) || n!=null);
                }
            }
            return squad.Ai.FindTarget && b &&
                squad.Owner.BattleField.Tiles[x, y].TempObject != null &&
                squad.Owner.BattleField.Tiles[x,y].TempObject.ToString() == "Squad" &&
                (((Squad)squad.Owner.BattleField.Tiles[x,y].TempObject).Ai.TempAction == Actions.Attack || heard) &&
                squad.Owner.BattleField.Tiles[x, y].TempObject.Owner != squad.Owner;
        }

        public static void ArcherBehavior (Squad squad, float milliseconds)
        {
            if (squad.Ai.TempAction == Actions.Stand)
            {
                if ((squad.Ai.X != squad.Position.X || squad.Ai.Y != squad.Position.Y) &&
                    (squad.Ai.FindTarget || 
                    (squad.Owner.BattleField.Tiles[squad.Ai.X,squad.Ai.Y].TempObject!=null &&
                    squad.Owner.BattleField.Tiles[squad.Ai.X,squad.Ai.Y].TempObject.Owner!=squad.Owner))&&
                    (Misc.DistanceBetween(squad.Position.X,squad.Position.Y,squad.Ai.X,squad.Ai.Y)<=squad.Ai.TempSkills[0].Radius))
                {
                    squad.Ai.TempAction = Actions.Attack;
                }
                else
                {
                    StandartBehavior(squad, milliseconds);
                }
            }
            //Attack, I saaaid attack
            if (squad.Ai.TempAction == Actions.Attack)
            {
                if ((squad.Ai.WantedX != squad.Position.X || squad.Ai.WantedY != squad.Position.Y) &&
                    (squad.Ai.FindTarget ||
                    (squad.Owner.BattleField.Tiles[squad.Ai.WantedX, squad.Ai.WantedY].TempObject != null &&
                    squad.Owner.BattleField.Tiles[squad.Ai.WantedX, squad.Ai.WantedY].TempObject.Owner != squad.Owner))&&
                    (Misc.DistanceBetween(squad.Position.X,squad.Position.Y,squad.Ai.X,squad.Ai.Y)<=squad.Ai.TempSkills[0].Radius))
                {
                    squad.Ai.X = squad.Ai.WantedX;
                    squad.Ai.Y = squad.Ai.WantedY;
                    foreach(Actor act in squad.Units)
                    {
                        if(act!=null)
                        {
                            act.Move = false;
                            float angle = Misc.AngleBetween(act, (squad.Ai.X + act.OwnPositionX) * Scene.tileSize,
                                (squad.Ai.Y + act.OwnPositionY) * Scene.tileSize);
                            act.WantedAngle = angle;
                            if(Math.Abs(act.WantedAngle - act.Angle)<0.05f || Math.Abs(act.WantedAngle-act.Angle)>6.25f)
                            {
                                act.Cast(0, squad.Ai.X, squad.Ai.Y);
                            }
                            else
                            {
                                if (Math.Abs(act.Angle) < 0.2f) squad.Direction = Directions.Right;
                                if(Math.Abs(act.Angle - MathHelper.PiOver2) <0.2f) squad.Direction = Directions.Down;
                                if (Math.Abs(act.Angle + MathHelper.PiOver2) < 0.2f) squad.Direction = Directions.Up;
                                if (Math.Abs(act.Angle + MathHelper.Pi) < 0.2f || Math.Abs(act.Angle - MathHelper.Pi) < 0.2f)
                                    squad.Direction = Directions.Left;
                            }
                        }
                    }
                }
                else
                {
                    if (squad.Ai.WantedX != squad.Position.X || squad.Ai.WantedY != squad.Position.Y)
                    {
                        int deltaX = squad.Ai.TempX - squad.Position.X;
                        int deltaY = squad.Ai.TempY - squad.Position.Y;
                        if (deltaX != 0)
                        {
                            if (deltaX > 0)
                            {
                                squad.Direction = Directions.Right;
                            }
                            else
                            {
                                squad.Direction = Directions.Left;
                            }
                        }
                        if(deltaY !=0)
                        {
                            if (deltaY > 0)
                            {
                                squad.Direction = Directions.Down;
                            }
                            else
                            {
                                squad.Direction = Directions.Up;
                            }
                        }
                    }
                    squad.Ai.TempAction = Actions.Stand;
                }
            }
            else
            {
                StandartBehavior(squad, milliseconds);
            }
        }

        public static void MeleeBehavior(Squad squad, float milliseconds)
        {
            if (squad.Ai.TempAction == Actions.Stand)
            {
                bool enemy = false;
                int enemyXPos = 0;
                int enemyYPos = 0;
                //
                int preferableXShift;
                int preferableYShift;
                switch (squad.Direction)
                {
                    case Directions.Right:
                        preferableXShift = 1;
                        preferableYShift = 0;
                        break;
                    case Directions.Left:
                        preferableXShift = -1;
                        preferableYShift = 0;
                        break;
                    case Directions.Up:
                        preferableXShift = 0;
                        preferableYShift = -1;
                        break;
                    default:
                        preferableXShift = 0;
                        preferableYShift = 1;
                        break;
                }
                if (FindEnemy(squad.Position.X + preferableXShift, squad.Position.Y + preferableYShift, squad, true))
                {
                    enemy = true;
                    enemyXPos = squad.Position.X + preferableXShift;
                    enemyYPos = squad.Position.Y + preferableYShift;
                }
                else if (FindEnemy(squad.Position.X + preferableYShift, squad.Position.Y + preferableXShift, squad, true))
                {
                    enemy = true;
                    enemyXPos = squad.Position.X + preferableYShift;
                    enemyYPos = squad.Position.Y + preferableXShift;
                }
                else if (FindEnemy(squad.Position.X - preferableYShift, squad.Position.Y - preferableXShift, squad, true))
                {
                    enemy = true;
                    enemyXPos = squad.Position.X - preferableYShift;
                    enemyYPos = squad.Position.Y - preferableXShift;
                }
                else if (FindEnemy(squad.Position.X - preferableXShift, squad.Position.Y - preferableYShift, squad, false))
                {
                    enemy = true;
                    enemyXPos = squad.Position.X - preferableXShift;
                    enemyYPos = squad.Position.Y - preferableYShift;
                }
                if (enemy)
                {
                    if (squad.Position.X + preferableXShift == enemyXPos && squad.Position.Y + preferableYShift == enemyYPos)
                    {
                        squad.Ai.TempAction = Actions.Attack;
                        squad.Ai.TempX = enemyXPos;
                        squad.Ai.TempY = enemyYPos;
                        squad.Ai.Target = squad.Owner.BattleField.Tiles[enemyXPos, enemyYPos].TempObject;
                        foreach (Actor act in squad.Units)
                        {
                            if (act != null)
                            {
                                act.Move = false;
                            }
                        }
                    }
                    else
                    {
                        squad.Ai.TempX = enemyXPos;
                        squad.Ai.TempY = enemyYPos;
                        squad.Ai.TempAction = Actions.Rotate;
                    }
                }
                else
                {
                    StandartBehavior(squad, milliseconds);
                }
            }
            //Attack, I saaaid attack
            if (squad.Ai.TempAction == Actions.Attack)
            {
                if ((squad.Ai.WantedX != squad.Position.X || squad.Ai.WantedY != squad.Position.Y) &&
                    (squad.Ai.FindTarget ||
                    (squad.Owner.BattleField.Tiles[squad.Ai.WantedX, squad.Ai.WantedY].TempObject != null &&
                    squad.Owner.BattleField.Tiles[squad.Ai.WantedX, squad.Ai.WantedY].TempObject.Owner != squad.Owner)) &&
                    (Misc.DistanceBetween(squad.Position.X, squad.Position.Y, squad.Ai.X, squad.Ai.Y) <= squad.Ai.TempSkills[0].Radius))
                {
                    squad.Ai.X = squad.Ai.WantedX;
                    squad.Ai.Y = squad.Ai.WantedY;
                    foreach (Actor act in squad.Units)
                    {
                        if (act != null)
                        {
                            act.Move = false;
                            float angle = Misc.AngleBetween(act, (squad.Ai.X + act.OwnPositionX) * Scene.tileSize,
                                (squad.Ai.Y + act.OwnPositionY) * Scene.tileSize);
                            act.WantedAngle = angle;
                            if (Math.Abs(act.WantedAngle - act.Angle) < 0.05f || Math.Abs(act.WantedAngle - act.Angle) > 6.25f)
                            {
                                act.Cast(0, squad.Ai.X, squad.Ai.Y);
                            }
                            else
                            {
                                if (Math.Abs(act.Angle) < 0.2f) squad.Direction = Directions.Right;
                                if (Math.Abs(act.Angle - MathHelper.PiOver2) < 0.2f) squad.Direction = Directions.Down;
                                if (Math.Abs(act.Angle + MathHelper.PiOver2) < 0.2f) squad.Direction = Directions.Up;
                                if (Math.Abs(act.Angle + MathHelper.Pi) < 0.2f || Math.Abs(act.Angle - MathHelper.Pi) < 0.2f)
                                    squad.Direction = Directions.Left;
                            }
                        }
                    }
                }
                else
                {
                    if (squad.Ai.WantedX != squad.Position.X || squad.Ai.WantedY != squad.Position.Y)
                    {
                        int deltaX = squad.Ai.TempX - squad.Position.X;
                        int deltaY = squad.Ai.TempY - squad.Position.Y;
                        if (deltaX != 0)
                        {
                            if (deltaX > 0)
                            {
                                squad.Direction = Directions.Right;
                            }
                            else
                            {
                                squad.Direction = Directions.Left;
                            }
                        }
                        if (deltaY != 0)
                        {
                            if (deltaY > 0)
                            {
                                squad.Direction = Directions.Down;
                            }
                            else
                            {
                                squad.Direction = Directions.Up;
                            }
                        }
                    }
                    squad.Ai.TempAction = Actions.Stand;
                }
            }
            else
            {
                StandartBehavior(squad, milliseconds);
            }
        }

        public static void KnightBehaviorNew(Squad squad, float milliseconds)
        {
            if (squad.Ai.TempAction == Actions.Stand)
            {
                bool enemy = false;
                int enemyXPos = 0;
                int enemyYPos = 0;
                //
                int preferableXShift;
                int preferableYShift;
                switch (squad.Direction)
                {
                    case Directions.Right:
                        preferableXShift = 1;
                        preferableYShift = 0;
                        break;
                    case Directions.Left:
                        preferableXShift = -1;
                        preferableYShift = 0;
                        break;
                    case Directions.Up:
                        preferableXShift = 0;
                        preferableYShift = -1;
                        break;
                    default:
                        preferableXShift = 0;
                        preferableYShift = 1;
                        break;
                }
                if (FindEnemy(squad.Position.X + preferableXShift, squad.Position.Y + preferableYShift, squad, true))
                {
                    enemy = true;
                    enemyXPos = squad.Position.X + preferableXShift;
                    enemyYPos = squad.Position.Y + preferableYShift;
                }
                else if (FindEnemy(squad.Position.X + preferableYShift, squad.Position.Y + preferableXShift, squad, true))
                {
                    enemy = true;
                    enemyXPos = squad.Position.X + preferableYShift;
                    enemyYPos = squad.Position.Y + preferableXShift;
                }
                else if (FindEnemy(squad.Position.X - preferableYShift, squad.Position.Y - preferableXShift, squad, true))
                {
                    enemy = true;
                    enemyXPos = squad.Position.X - preferableYShift;
                    enemyYPos = squad.Position.Y - preferableXShift;
                }
                else if (FindEnemy(squad.Position.X - preferableXShift, squad.Position.Y - preferableYShift, squad, false))
                {
                    enemy = true;
                    enemyXPos = squad.Position.X - preferableXShift;
                    enemyYPos = squad.Position.Y - preferableYShift;
                }
                if (enemy)
                {
                    if (squad.Position.X + preferableXShift == enemyXPos && squad.Position.Y + preferableYShift == enemyYPos)
                    {
                        squad.Ai.TempAction = Actions.Attack;
                        squad.Ai.TempX = enemyXPos;
                        squad.Ai.TempY = enemyYPos;
                        squad.Ai.Target = squad.Owner.BattleField.Tiles[enemyXPos, enemyYPos].TempObject;
                        foreach (Actor act in squad.Units)
                        {
                            if (act != null)
                            {
                                act.Move = false;
                            }
                        }
                    }
                    else
                    {
                        squad.Ai.TempX = enemyXPos;
                        squad.Ai.TempY = enemyYPos;
                        squad.Ai.TempAction = Actions.Rotate;
                    }
                }
                else
                {
                    StandartBehavior(squad, milliseconds);
                }
            }
            //Attack, I saaaid attack
            else if (squad.Ai.TempAction == Actions.Attack)
            {
                if ((squad.Ai.WantedX != squad.Position.X || squad.Ai.WantedY != squad.Position.Y) &&
                    (squad.Ai.FindTarget ||
                    (squad.Owner.BattleField.Tiles[squad.Ai.WantedX, squad.Ai.WantedY].TempObject != null &&
                    squad.Owner.BattleField.Tiles[squad.Ai.WantedX, squad.Ai.WantedY].TempObject.Owner != squad.Owner)) &&
                    (Misc.DistanceBetween(squad.Position.X, squad.Position.Y, squad.Ai.X, squad.Ai.Y) <= squad.Ai.TempSkills[0].Radius))
                {
                    squad.Ai.X = squad.Ai.WantedX;
                    squad.Ai.Y = squad.Ai.WantedY;
                    Vector2 direction;
                    switch (squad.Direction)
                    {
                        case Directions.Right:
                            direction = new Vector2(1, 0);
                            break;
                        case Directions.Left:
                            direction = new Vector2(-1, 0);
                            break;
                        case Directions.Up:
                            direction = new Vector2(0, -1);
                            break;
                        default:
                            direction = new Vector2(0, 1);
                            break;
                    }
                    Actor[] lineActors = new Actor[2];
                    int[] iterations = new int[2];
                    foreach (Actor act in squad.Units)
                    {
                        if (act != null)
                        {
                            act.Move = false;
                            if ((direction.X > 0 && act.OwnPositionX >= 0.5) || (direction.X < 0 && act.OwnPositionX <= 0.5) ||
                                (direction.Y > 0 && act.OwnPositionY >= 0.5) || (direction.Y < 0 && act.OwnPositionY <= 0.5))
                            {
                                if (direction.X != 0)
                                {
                                    if (act.OwnPositionY >= 0.5)
                                    {
                                        lineActors[0] = act;
                                        iterations[0] = 0;
                                    }
                                    if (act.OwnPositionY <= 0.5)
                                    {
                                        lineActors[1] = act;
                                        iterations[1] = 0;
                                    }
                                }
                                else
                                {
                                    if (act.OwnPositionX >= 0.5)
                                    {
                                        lineActors[0] = act;
                                        iterations[0] = 0;
                                    }
                                    if (act.OwnPositionX <= 0.5)
                                    {
                                        lineActors[1] = act;
                                        iterations[1] = 0;
                                    }
                                }
                            }
                        }
                    }
                    for (int i = 0; i < 2; i++)
                    {
                        if (lineActors[i] == null)
                        {
                            //FindAnother
                            foreach (Actor act in squad.Units)
                            {
                                if (act != null && act != lineActors[0] && act != lineActors[1])
                                {
                                    if (direction.X != 0)
                                    {
                                        if (i == 0)
                                        {
                                            if (act.OwnPositionY >= 0.5)
                                            {
                                                lineActors[i] = act;
                                                iterations[i] = 1;
                                            }
                                        }
                                        else
                                        {
                                            if (act.OwnPositionY <= 0.5)
                                            {
                                                lineActors[i] = act;
                                                iterations[i] = 1;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (i == 0)
                                        {
                                            if (act.OwnPositionX >= 0.5)
                                            {
                                                lineActors[i] = act;
                                                iterations[i] = 1;
                                            }
                                        }
                                        else
                                        {
                                            if (act.OwnPositionX <= 0.5)
                                            {
                                                lineActors[i] = act;
                                                iterations[i] = 1;
                                            }
                                        }
                                    }
                                    /*   if ((direction.X!=0 &&(act.OwnPositionY >= 0.5 && i==0) ||
                                           (act.OwnPositionY <= 0.5 && i == 1)) !=
                                           (direction.Y != 0 && (act.OwnPositionX >= 0.5 && i == 0) ||
                                           (act.OwnPositionX <= 0.5 && i == 1)))
                                       {*/
                                    //lineActors[i] = act;
                                    // iterations[i] = 1;
                                    //}
                                }
                            }
                        }
                    }
                    for (int i = 0; i < 2; i++)
                    {
                        if (lineActors[i] == null)
                        {
                            //FindAnother
                            foreach (Actor act in squad.Units)
                            {
                                if (act != null && act != lineActors[0] && act != lineActors[1])
                                {
                                    lineActors[i] = act;
                                    iterations[i] = 2;
                                }
                            }
                        }
                    }
                    for(int i  =0; i<2;i++)
                    {
                        if (lineActors[i] != null)
                        {
                            if (iterations[i] < 2)
                            {
                                if (iterations[i] == 1)
                                {
                                    if (direction.X != 0)
                                    {
                                        if (direction.X > 0)
                                        {
                                            lineActors[i].OwnPositionX = 0.75f;
                                        }
                                        else
                                        {
                                            lineActors[i].OwnPositionX = 0.25f;
                                        }
                                    }
                                    else
                                    {
                                        if (direction.Y > 0)
                                        {
                                            lineActors[i].OwnPositionY = 0.75f;
                                        }
                                        else
                                        {
                                            lineActors[i].OwnPositionY = 0.25f;
                                        }
                                    }
                                }
                                if (Misc.DistanceBetween((lineActors[i].OwnPositionX+squad.Position.X)*Scene.tileSize,
                                    (lineActors[i].OwnPositionY+squad.Position.Y)*Scene.tileSize,lineActors[i])<5)
                                {
                                    lineActors[i].Move = false;
                                    lineActors[i].Cast(0, squad.Ai.TempX, squad.Ai.TempY);
                                }
                                else
                                {
                                    lineActors[i].WantedAngle = (float)Math.Atan2(direction.Y, direction.X);
                                    if (Math.Abs(lineActors[i].WantedAngle - lineActors[i].Angle) < 0.05f || Math.Abs(lineActors[i].WantedAngle - lineActors[i].Angle) > 6.28f)
                                    {
                                        bool b = false;
                                        if (squad.Ai.Target.ToString() == "Squad")
                                        {
                                            foreach (Actor act in ((Squad)squad.Ai.Target).Units)
                                            {
                                                if (act != null)
                                                {
                                                    float f = Math.Abs(Misc.AngleBetween(lineActors[i], act) - lineActors[i].Angle);
                                                    if (direction.X != 0)
                                                    {
                                                        if (Math.Abs(act.OwnPositionY - lineActors[i].OwnPositionY) <= 0.6f
                                                            && (f < 1.1f || f > 5.2f)) b = true;
                                                    }
                                                    else
                                                    {
                                                        if (Math.Abs(act.OwnPositionX - lineActors[i].OwnPositionX) <= 0.6f
                                                            && (f < 1.1f || f > 5.2f)) b = true;
                                                    }
                                                }
                                            }
                                        }
                                        if (b)
                                        {
                                            lineActors[i].Move = true;
                                            lineActors[i].Back = false;
                                        }
                                        else
                                        {
                                            lineActors[i].Move = false;
                                        }
                                    }
                                    else
                                    {
                                        lineActors[i].Move = false;
                                    }
                                }
                            }
                            else
                            {
                                float newOwnPositionX;
                                float newOwnPositionY;
                                if (direction.X != 0)
                                {
                                    newOwnPositionX = lineActors[i].OwnPositionX;
                                    newOwnPositionY = 0.75f - i * 0.5f;
                                }
                                else
                                {
                                    newOwnPositionX = 0.75f - i * 0.5f;
                                    newOwnPositionY = lineActors[i].OwnPositionY;
                                }
                                float angle = Misc.AngleBetween(lineActors[i],
                                    (squad.Position.X + newOwnPositionX) * Scene.tileSize,
                                    (squad.Position.Y + newOwnPositionY) * Scene.tileSize);
                                lineActors[i].WantedAngle = angle;
                                if (angle != lineActors[i].Angle)
                                {
                                    lineActors[i].Move = false;
                                }
                                else
                                {
                                    if (Misc.DistanceBetween((squad.Position.X + newOwnPositionX) * Scene.tileSize,
                                    (squad.Position.Y + newOwnPositionY) * Scene.tileSize, lineActors[i]) <= 5f)
                                    {
                                        lineActors[i].Move = false;
                                        lineActors[i].X = (squad.Position.X + newOwnPositionX) * Scene.tileSize;
                                        lineActors[i].Y = (squad.Position.Y + newOwnPositionY) * Scene.tileSize;
                                        lineActors[i].OwnPositionX = newOwnPositionX;
                                        lineActors[i].OwnPositionY = newOwnPositionY;
                                    }
                                    else
                                    {
                                        lineActors[i].Back = false;
                                        lineActors[i].Move = true;
                                    }
                                }
                            }
                        }
                    }

                  /*  foreach (Actor act in squad.Units)
                    {
                        if (act != null)
                        {
                            act.Move = false;
                            float angle = Misc.AngleBetween(act, (squad.Ai.X + act.OwnPositionX) * Scene.tileSize,
                                (squad.Ai.Y + act.OwnPositionY) * Scene.tileSize);
                            act.WantedAngle = angle;
                            if (Math.Abs(act.WantedAngle - act.Angle) < 0.05f || Math.Abs(act.WantedAngle - act.Angle) > 6.25f)
                            {
                                Point firstCorner;
                                Point secondCorner;
                                switch(squad.Direction)
                                {
                                    case Directions.Down:
                                        firstCorner = new Point(0, 1);
                                        secondCorner = new Point(1, 1);
                                        break;
                                    case Directions.Up:
                                        firstCorner = new Point(0, 0);
                                        secondCorner = new Point(1, 0);
                                        break;
                                    case Directions.Right:
                                        firstCorner = new Point(1, 0);
                                        secondCorner = new Point(1, 1);
                                        break;
                                    default:
                                        firstCorner = new Point(0, 0);
                                        secondCorner = new Point(0, 1);
                                        break;
                                }
                                //act.Cast(0, squad.Ai.X, squad.Ai.Y);
                            }
                            else
                            {
                                if (Math.Abs(act.Angle) < 0.2f) squad.Direction = Directions.Right;
                                if (Math.Abs(act.Angle - MathHelper.PiOver2) < 0.2f) squad.Direction = Directions.Down;
                                if (Math.Abs(act.Angle + MathHelper.PiOver2) < 0.2f) squad.Direction = Directions.Up;
                                if (Math.Abs(act.Angle + MathHelper.Pi) < 0.2f || Math.Abs(act.Angle - MathHelper.Pi) < 0.2f)
                                    squad.Direction = Directions.Left;
                            }
                        }
                    }*/
                }
                else
                {
                    if (squad.Ai.WantedX != squad.Position.X || squad.Ai.WantedY != squad.Position.Y)
                    {
                        int deltaX = squad.Ai.TempX - squad.Position.X;
                        int deltaY = squad.Ai.TempY - squad.Position.Y;
                        if (deltaX != 0)
                        {
                            if (deltaX > 0)
                            {
                                squad.Direction = Directions.Right;
                            }
                            else
                            {
                                squad.Direction = Directions.Left;
                            }
                        }
                        if (deltaY != 0)
                        {
                            if (deltaY > 0)
                            {
                                squad.Direction = Directions.Down;
                            }
                            else
                            {
                                squad.Direction = Directions.Up;
                            }
                        }
                    }
                    squad.Ai.TempAction = Actions.Stand;
                }
            }
            else
            {
                StandartBehavior(squad, milliseconds);
            }
        }
 

        public static void KnightBehavior (Squad squad, float milliseconds)
        {
            squad.Ai.FindTarget = true;
            if (squad.Ai.TempAction == Actions.Stand)
            {
                if(squad.Ai.WantedX == squad.Position.X && squad.Ai.WantedY == squad.Position.Y)
                {
                    squad.Ai.FindTarget = true;
                }
                bool enemy = false;
                int enemyXPos = 0;
                int enemyYPos = 0;
                //
                int preferableXShift;
                int preferableYShift;
                switch (squad.Direction)
                {
                    case Directions.Right:
                        preferableXShift = 1;
                        preferableYShift = 0;
                        break;
                    case Directions.Left:
                        preferableXShift = -1;
                        preferableYShift = 0;
                        break;
                    case Directions.Up:
                        preferableXShift = 0;
                        preferableYShift = -1;
                        break;
                    default:
                        preferableXShift = 0;
                        preferableYShift = 1;
                        break;
                }
                //
                if (FindEnemy(squad.Position.X + preferableXShift, squad.Position.Y + preferableYShift, squad,true))
                {
                    enemy = true;
                    enemyXPos = squad.Position.X + preferableXShift;
                    enemyYPos = squad.Position.Y + preferableYShift;
                }
                else if (FindEnemy(squad.Position.X + preferableYShift, squad.Position.Y + preferableXShift, squad,true))
                {
                    enemy = true;
                    enemyXPos = squad.Position.X + preferableYShift;
                    enemyYPos = squad.Position.Y + preferableXShift;
                }
                else if (FindEnemy(squad.Position.X - preferableYShift, squad.Position.Y - preferableXShift, squad,true))
                {
                    enemy = true;
                    enemyXPos = squad.Position.X - preferableYShift;
                    enemyYPos = squad.Position.Y - preferableXShift;
                }
                else if (FindEnemy(squad.Position.X - preferableXShift, squad.Position.Y - preferableYShift, squad,false))
                {
                    enemy = true;
                    enemyXPos = squad.Position.X - preferableXShift;
                    enemyYPos = squad.Position.Y - preferableYShift;
                }
                if (enemy)
                {
                    if (squad.Position.X + preferableXShift == enemyXPos && squad.Position.Y + preferableYShift == enemyYPos)
                    {
                        squad.Ai.TempAction = Actions.Attack;
                        squad.Ai.TempX = enemyXPos;
                        squad.Ai.TempY = enemyYPos;
                        squad.Ai.Target = squad.Owner.BattleField.Tiles[enemyXPos, enemyYPos].TempObject;
                        foreach(Actor act in squad.Units)
                        {
                            if(act!=null)
                            {
                                act.Move = false;
                            }
                        }
                    }
                    else
                    {
                        squad.Ai.TempX = enemyXPos;
                        squad.Ai.TempY = enemyYPos;
                        squad.Ai.TempAction = Actions.Rotate;
                    }
                }
                else
                {
                    StandartBehavior(squad, milliseconds);
                }
            }
            //Attack, I saaaid attack
            else if (squad.Ai.TempAction == Actions.Attack)
            {
                TileObject obj = squad.Owner.BattleField.Tiles[squad.Ai.TempX, squad.Ai.TempY].TempObject;
                if(obj == null || obj.Owner == squad.Owner || obj!=squad.Ai.Target)
                {
                    squad.Ai.Target = null;
                    squad.Ai.TempAction = Actions.Stand;
                }
                else
                {
                    Vector2 direction;
                    switch (squad.Direction)
                    {
                        case Directions.Right:
                            direction = new Vector2(1, 0);
                            break;
                        case Directions.Left:
                            direction = new Vector2(-1, 0);
                            break;
                        case Directions.Up:
                            direction = new Vector2(0, -1);
                            break;
                        default:
                            direction = new Vector2(0, 1);
                            break;
                    }
                    Actor[] lineActors = new Actor[2];
                    int[] iterations = new int[2];
                    foreach(Actor act in squad.Units)
                    {
                        if(act!=null)
                        {
                            act.Move = false;
                            if((direction.X>0 && act.OwnPositionX >= 0.5) || (direction.X<0 && act.OwnPositionX<=0.5) ||
                                (direction.Y > 0 && act.OwnPositionY >= 0.5) || (direction.Y < 0 && act.OwnPositionY <= 0.5))
                            {
                                if(direction.X!=0)
                                {
                                    if(act.OwnPositionY>=0.5)
                                    {
                                        lineActors[0] = act;
                                        iterations[0] = 0;
                                    }
                                    if(act.OwnPositionY<=0.5)
                                    {
                                        lineActors[1] = act;
                                        iterations[1] = 0;
                                    }
                                }
                                else
                                {
                                    if (act.OwnPositionX >= 0.5)
                                    {
                                        lineActors[0] = act;
                                        iterations[0] = 0;
                                    }
                                    if (act.OwnPositionX <= 0.5)
                                    {
                                        lineActors[1] = act;
                                        iterations[1] = 0;
                                    }
                                }
                            }
                        }
                    }
                    for(int i = 0; i<2;i++)
                    {
                        if(lineActors[i]==null)
                        {
                            //FindAnother
                            foreach(Actor act in squad.Units)
                            {
                                if(act!=null && act!=lineActors[0] && act!=lineActors[1])
                                {
                                    if(direction.X!=0)
                                    {
                                        if(i==0)
                                        {
                                            if(act.OwnPositionY>=0.5)
                                            {
                                                lineActors[i] = act;
                                                iterations[i] = 1;
                                            }
                                        }
                                        else
                                        {
                                            if(act.OwnPositionY<=0.5)
                                            {
                                                lineActors[i] = act;
                                                iterations[i] = 1;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (i == 0)
                                        {
                                            if (act.OwnPositionX >= 0.5)
                                            {
                                                lineActors[i] = act;
                                                iterations[i] = 1;
                                            }
                                        }
                                        else
                                        {
                                            if (act.OwnPositionX <= 0.5)
                                            {
                                                lineActors[i] = act;
                                                iterations[i] = 1;
                                            }
                                        }
                                    }
                                 /*   if ((direction.X!=0 &&(act.OwnPositionY >= 0.5 && i==0) ||
                                        (act.OwnPositionY <= 0.5 && i == 1)) !=
                                        (direction.Y != 0 && (act.OwnPositionX >= 0.5 && i == 0) ||
                                        (act.OwnPositionX <= 0.5 && i == 1)))
                                    {*/
                                        //lineActors[i] = act;
                                       // iterations[i] = 1;
                                    //}
                                }
                            }
                        }
                    }
                    for (int i = 0; i < 2; i++)
                    {
                        if (lineActors[i] == null)
                        {
                            //FindAnother
                            foreach (Actor act in squad.Units)
                            {
                                if (act != null && act != lineActors[0] && act != lineActors[1])
                                {
                                    lineActors[i] = act;
                                    iterations[i] = 2;
                                }
                            }
                        }
                    }
                    for (int i = 0; i < 2; i++)
                    {
                        if (lineActors[i] != null)
                        {
                            if(iterations[i]<2)
                            {
                                if(iterations[i]==1)
                                {
                                    if(direction.X!=0)
                                    {
                                        if(direction.X>0)
                                        {
                                            lineActors[i].OwnPositionX = 0.75f;
                                        }
                                        else
                                        {
                                            lineActors[i].OwnPositionX = 0.25f;
                                        }
                                    }
                                    else
                                    {
                                        if(direction.Y>0)
                                        {
                                            lineActors[i].OwnPositionY = 0.75f;
                                        }
                                        else
                                        {
                                            lineActors[i].OwnPositionY = 0.25f;
                                        }
                                    }
                                }
                                float range = 20;
                                Actor target = null;
                                if(squad.Ai.Target.ToString() == "Squad")
                                {
                                    foreach(Actor act in ((Squad)squad.Ai.Target).Units)
                                    {
                                        if(act!=null)
                                        {
                                            float r2 = Misc.DistanceBetween(act, lineActors[i]) - act.CollRad - lineActors[i].CollRad;
                                            if (r2 < range)
                                            {
                                                target = act;
                                                range = r2;
                                            }
                                            if(r2<0 && 
                                                Misc.DistanceBetween((squad.Position.X + act.OwnPositionX) * Scene.tileSize, 
                                                (squad.Position.Y + act.OwnPositionY) * Scene.tileSize, lineActors[i] )>5f)
                                            {
                                                lineActors[i].X -= act.Speed * direction.X * milliseconds / 1000;
                                                lineActors[i].Y -= act.Speed * direction.Y * milliseconds / 1000;
                                            }
                                        }
                                    }
                                }
                                if (target != null)
                                {
                                    lineActors[i].Move = false;
                                    lineActors[i].WantedAngle = Misc.AngleBetween(lineActors[i], target);
                                    if(Math.Abs(lineActors[i].WantedAngle - lineActors[i].Angle)<0.05f || 
                                        Math.Abs(lineActors[i].WantedAngle - lineActors[i].Angle)>6.25f)
                                    {
                                        lineActors[i].Cast(0,target.TempSquad.Position.X,target.TempSquad.Position.Y);
                                    }
                                }
                                else
                                {
                                    lineActors[i].WantedAngle = (float)Math.Atan2(direction.Y, direction.X);
                                    if (Math.Abs(lineActors[i].WantedAngle - lineActors[i].Angle) < 0.05f || Math.Abs(lineActors[i].WantedAngle-lineActors[i].Angle)>6.28f)
                                    {
                                        bool b = false;
                                        if(squad.Ai.Target.ToString() == "Squad")
                                        { 
                                            foreach(Actor act in ((Squad)squad.Ai.Target).Units)
                                            {
                                                if(act!=null)
                                                {
                                                    float f = Math.Abs(Misc.AngleBetween(lineActors[i], act) - lineActors[i].Angle);
                                                    if(direction.X!=0)
                                                    {
                                                        if (Math.Abs(act.OwnPositionY - lineActors[i].OwnPositionY) <= 0.6f
                                                            && (f < 1.1f || f > 5.2f)) b = true;
                                                    }
                                                    else
                                                    {
                                                        if (Math.Abs(act.OwnPositionX - lineActors[i].OwnPositionX) <= 0.6f
                                                            && (f < 1.1f || f > 5.2f)) b = true;
                                                    }
                                                }
                                            }
                                        }
                                        if (b)
                                        {
                                            lineActors[i].Move = true;
                                            lineActors[i].Back = false;
                                        }
                                        else
                                        {
                                            lineActors[i].Move = false;
                                        }
                                    }
                                    else
                                    {
                                        lineActors[i].Move = false;
                                    }
                                }
                                //TrueAttack;
                            }
                            else
                            {
                                float newOwnPositionX;
                                float newOwnPositionY;
                                if (direction.X != 0)
                                {
                                    newOwnPositionX = lineActors[i].OwnPositionX;
                                    newOwnPositionY = 0.75f - i*0.5f;
                                }
                                else
                                {
                                    newOwnPositionX = 0.75f - i*0.5f;
                                    newOwnPositionY = lineActors[i].OwnPositionY;
                                }
                                float angle = Misc.AngleBetween(lineActors[i],
                                    (squad.Position.X + newOwnPositionX) * Scene.tileSize,
                                    (squad.Position.Y + newOwnPositionY) * Scene.tileSize);
                                lineActors[i].WantedAngle = angle;
                                if(angle!=lineActors[i].Angle)
                                {
                                    lineActors[i].Move = false;
                                }
                                else
                                {
                                    if(Misc.DistanceBetween((squad.Position.X + newOwnPositionX) * Scene.tileSize,
                                    (squad.Position.Y + newOwnPositionY) * Scene.tileSize,lineActors[i])<=5f)
                                    {
                                        lineActors[i].Move = false;
                                        lineActors[i].X = (squad.Position.X + newOwnPositionX) * Scene.tileSize;
                                        lineActors[i].Y = (squad.Position.Y + newOwnPositionY) * Scene.tileSize;
                                        lineActors[i].OwnPositionX = newOwnPositionX;
                                        lineActors[i].OwnPositionY = newOwnPositionY;
                                    }
                                    else
                                    {
                                        lineActors[i].Back = false;
                                        lineActors[i].Move = true;
                                    }
                                }
                            }
                        }
                    }
                    int preferableXShift;
                    int preferableYShift;
                    switch (squad.Direction)
                    {
                        case Directions.Right:
                            preferableXShift = 1;
                            preferableYShift = 0;
                            break;
                        case Directions.Left:
                            preferableXShift = -1;
                            preferableYShift = 0;
                            break;
                        case Directions.Up:
                            preferableXShift = 0;
                            preferableYShift = -1;
                            break;
                        default:
                            preferableXShift = 0;
                            preferableYShift = 1;
                            break;
                    }
                    foreach(Actor unit in squad.Units)
                    {
                        if(unit!=null && unit!=lineActors[0] && unit!=lineActors[1])
                        {
                            GameObject targ = null;
                            if (FindEnemy(squad.Position.X + preferableYShift, squad.Position.Y + preferableXShift, squad, true))
                            {
                                TileObject objTile = squad.Owner.BattleField.Tiles[squad.Position.X + preferableYShift,
                                    squad.Position.Y + preferableXShift].TempObject;
                                if (objTile.ToString() == "Squad")
                                {
                                    foreach (Actor act in ((Squad)objTile).Units)
                                    {
                                        if(act !=null && Misc.DistanceBetween(unit,act)<100)
                                        {
                                            targ = act;
                                            break;
                                        }
                                    }
                                }
                            }
                            if (targ == null &&
                                FindEnemy(squad.Position.X - preferableYShift, squad.Position.Y - preferableXShift, squad, true))
                            {
                                TileObject objTile = squad.Owner.BattleField.Tiles[squad.Position.X - preferableYShift,
                                    squad.Position.Y - preferableXShift].TempObject;
                                if (objTile.ToString() == "Squad")
                                {
                                    foreach (Actor act in ((Squad)objTile).Units)
                                    {
                                        if (act!=null &&Misc.DistanceBetween(unit, act) < 100)
                                        {
                                            targ = act;
                                            break;
                                        }
                                    }
                                }
                            }
                            if (targ == null &&
                                FindEnemy(squad.Position.X - preferableXShift, squad.Position.Y - preferableYShift, squad, false))
                            {
                                TileObject objTile = squad.Owner.BattleField.Tiles[squad.Position.X - preferableXShift,
                                    squad.Position.Y - preferableYShift].TempObject;
                                if (objTile.ToString() == "Squad")
                                {
                                    foreach (Actor act in ((Squad)objTile).Units)
                                    {
                                        if (act!= null && Misc.DistanceBetween(unit, act) < 100)
                                        {
                                            targ = act;
                                            break;
                                        }
                                    }
                                }
                            }
                            if(targ!=null)
                            {
                                unit.WantedAngle = Misc.AngleBetween(unit, targ);
                                if(Math.Abs(unit.Angle - unit.WantedAngle)<0.1f)
                                {
                                    unit.Cast(0, 0, 0);
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                StandartBehavior(squad, milliseconds);
            }
        }
    }
}
