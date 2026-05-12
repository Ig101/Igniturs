using Microsoft.Xna.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgribattleShell.Engine
{
    public enum TypeOfReserve { Unit, Spell };
    public enum Role { Main, Left, Right, Summoned };
    public enum Actions { Stand, Move, Attack, Rotate };
    public enum State { Find, Beat, Flee, Help, Hold, Wait, MoveForward };
    enum OrderType { Move, Attack, Hold };
    public enum Tactics { Order };
    public enum Gene : byte { Grass, Forest, Water, Magic, Ruins };
    public enum VertexPatternType { forest };
    public enum TileType { warriorPlus, archerPlus, magePlus, allMinus, neutral, unbearable };
    public enum Directions { Right, Up, Left, Down, No };
    public enum Winner { No, First, Second };
    enum AttackType : byte { PhysClose, PhysRange, Magic, Assault, Universal };
    public enum Class { Melee, Archer, Mage, Support };
    public enum MissionCreators { simple };

    static class Misc
    {

 //       public static int TrueAngle (float angle)
 //       {
 //           return (int)((angle + Math.PI*9/8) * 4 / Math.PI);
 //       }
        public static float DistanceBetween (GameObject obj1, GameObject obj2)
        {
            return (float)Math.Sqrt((obj1.X - obj2.X) * (obj1.X - obj2.X) + (obj1.Y - obj2.Y) * (obj1.Y - obj2.Y));
        }
        public static float DistanceBetween(float x1, float y1, GameObject obj2)
        {
            return (float)Math.Sqrt((x1 - obj2.X) * (x1 - obj2.X) + (y1 - obj2.Y) * (y1 - obj2.Y));
        }
        public static float DistanceBetween(float x1, float y1, float x2, float y2)
        {
            return (float)Math.Sqrt((x1 - x2) * (x1 - x2) + (y1 - y2) * (y1 - y2));
        }
        public static float DistanceBetween(TileObject obj1, TileObject obj2)
        {
            return (float)Math.Sqrt((obj1.Position.X - obj2.Position.X) * (obj1.Position.X - obj2.Position.X)
                + (obj1.Position.Y - obj2.Position.Y) * (obj1.Position.Y - obj2.Position.Y));
        }
        public static float DistanceBetween(int x1, int y1, TileObject obj2)
        {
            return (float)Math.Sqrt((x1 - obj2.Position.X) * (x1 - obj2.Position.X) + 
                (y1 - obj2.Position.Y) * (y1 - obj2.Position.Y));
        }
        public static float DistanceBetween(int x1, int y1, int x2, int y2)
        {
            return (float)Math.Sqrt((x1 - x2) * (x1 - x2) + (y1 - y2) * (y1 - y2));
        }
        public static float AngleBetween(GameObject obj1, GameObject obj2)
        {
            return (float)Math.Atan2(obj2.Y - obj1.Y, obj2.X - obj1.X);
        }
        public static float AngleBetween(float x1, float y1, GameObject obj2)
        {
            return (float)Math.Atan2(obj2.Y - y1, obj2.X - x1);
        }
        public static float AngleBetween(GameObject obj1, float x2, float y2)
        {
            return (float)Math.Atan2(y2 - obj1.Y, x2 - obj1.X);
        }
        public static float AngleBetween(float x1, float y1, float x2, float y2)
        {
            return (float)Math.Atan2(y2 - y1, x2 - x1);
        }

        public static Directions GetDirection(float angle)
        {
            if (angle >= -MathHelper.PiOver4 && angle < MathHelper.PiOver4)
            {
                return Directions.Right;
            }
            else if (angle >= MathHelper.PiOver4 && angle < MathHelper.PiOver4 * 3)
            {
                return Directions.Up;
            }
            else if (angle < -MathHelper.PiOver4 && angle >= -MathHelper.PiOver4 * 2)
            {
                return Directions.Down;
            }
            else return Directions.Left;
        }
    }
}
