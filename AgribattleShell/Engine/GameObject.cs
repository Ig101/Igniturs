using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ignitus;

namespace AgribattleShell.Engine
{
    delegate void DamagedEvent (GameObject obj);

    class GameObject
    {
        float viewZ;

        Scene parent;

        bool alive;

        float x;
        float y;
        float z;
        float angle; //8 directions

        int collRad;
        int height;

        Sprite sprite;
        Color color;
        float size;
        string name;
        float shadow;

        bool immortal;
        bool ignored;

        #region properties
        public Color Color { get { return color; } }
        public float ViewZ { get { return viewZ; } set { viewZ = value; } }
        public bool Alive { get { return alive; } set { alive = value; } }
        public Scene Parent { get { return parent; } }
        public string Name { get { return name; } set { name = value; } }
        public float X { get { return x; } set { x = value; } }
        public float Y { get { return y; } set { y = value; } }
        public float Z { get 
        { return z; } 
            set { z = value; } }
        public float Angle { get { return angle; } set { 
            angle = value>Math.PI?value-2*(float)Math.PI:value<-(float)Math.PI?value + 2*(float)Math.PI:value; 
        } }
        public int Height { get { return height; } }
        public int CollRad { get { return collRad; } }
        public Sprite Sprite { get { return sprite; } }
        public float Size { get { return size; } }
        public float Shadow { get { return shadow; } }
        public bool Ignored { get { return ignored; } set { ignored = value; } }
        public bool Immortal { get { return immortal; } set { immortal = value; } }
        public bool Fly { get { return Z > 5; } }
        #endregion

        //ObjectConstructor
        public GameObject (Scene parent, int x, int y, float angle, GameObject native, float size, Color color)
        {
            this.color = color;
            this.parent = parent;
            this.x = x;
            this.y = y;
            this.angle = angle;
            this.z = 0;
            this.height = 0;
            this.collRad = native.CollRad;
            this.sprite = new Sprite(native.Sprite.Info,color);
            this.size = native.Size * size;
            ignored = true;
            this.alive = true;
            this.viewZ = GetZ();
        }
        //NativeConstructor
        public GameObject (SpriteInfo sprite, float size, int collRad)
        {
            this.collRad = collRad;
            this.sprite = new Sprite(sprite, Color.White);
            this.size = size;
            this.alive = true;
        }

        //LegacyConstructor
        public GameObject (Scene parent, float x, float y, float z, float angle, int height, int collRad, float size, 
            SpriteInfo sprite, float shadow, Color color)
        {
            this.color = color;
            this.parent = parent;
            this.shadow = shadow;
            this.x=x;
            this.y=y;
            this.angle=angle;
            this.z=z;
            this.height = height;
            this.collRad = collRad;
            this.size = size;
            this.sprite = new Sprite(sprite, color);
            this.alive = true;
            if(Parent!=null) this.viewZ = GetZ();
        }

        public GameObject(float x, float y, float z, float angle, int height, int collRad, float size,
            SpriteInfo sprite, float shadow, Color color)
        {
            this.color = color;
            this.shadow = shadow;
            this.x = x;
            this.y = y;
            this.angle = angle;
            this.z = z;
            this.height = height;
            this.collRad = collRad;
            this.size = size;
            this.sprite = new Sprite(sprite, color);
            this.alive = true;
            if (Parent != null) this.viewZ = GetZ();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>

        public float GetZ ()
        {
            bool condition = this.ToString() == "Missle" || (this.ToString() == "Effect" && this.Z > 50);
            float z = Z + (condition ? 0 : parent.GetTile(x, y).Height);
            return Fly?Math.Max(10,z):z;
        }

        public float GetZ(Tile tile)
        {
            bool condition = this.ToString() == "Missle" || (this.ToString() == "Effect" && this.Z > 50);
            float z = Z + (condition ? 0 : tile.Height);
            return Fly ? Math.Max(10, z) : z;
        }

        protected void ChangeEmittersStartingColor (Color color)
        {
            if (sprite.Info.Emitters != null)
            {
                for (int i = 0; i < sprite.Info.Emitters.Length; i++)
                {
                    if (sprite.Info.Emitters[i].Colorisation)
                    {
                        sprite.Info.Emitters[i].Color = new Color((byte)(Math.Min(255, sprite.Info.Emitters[i].Color.R * color.R / 255 + 100)),
                        (byte)(Math.Min(255,sprite.Info.Emitters[i].Color.G * color.G / 255+100)),
                        (byte)(Math.Min(255, sprite.Info.Emitters[i].Color.B * color.B / 255 + 100)));
                    }
                }
            }
        }

        //CollisionCheck
        public bool CollisionCheck (int x, int y, ref TileObject tempObject)
        {
            if(x<0 ||y<0 || y>=parent.Tiles.GetLength(1) || x>=parent.Tiles.GetLength(0))
            {
                return false;
            }
            Tile tempTile = parent.Tiles[x, y];
            if (tempTile == null || GetZ(tempTile) <= -10 || (Math.Abs(GetZ(tempTile) - GetZ()) > 17 && !this.Fly) ||
                    GetZ(tempTile) < tempTile.Height || (tempTile.Unbearable) || (tempTile.TempObject!=null))
            {
                if(tempTile.TempObject!=null) tempObject = tempTile.TempObject;
                return false;
            }
            return true;
        }

        public bool CollisionCheck(int x, int y, int xS, int yS)
        {
            if (x < 0 || y < 0 || y >= parent.Tiles.GetLength(1) || x >= parent.Tiles.GetLength(0))
            {
                return false;
            }
            Tile tempTile = parent.Tiles[x, y];
            Tile newTile = parent.Tiles[xS, yS];
            if (tempTile == null || GetZ(tempTile) <= -10 || (Math.Abs(GetZ(tempTile) - GetZ(newTile)) > 17 && !this.Fly) ||
                    GetZ(tempTile) < tempTile.Height || (tempTile.Unbearable) || (tempTile.TempObject != null))
            {
                return false;
            }
            return true;
        }
      /*  public bool CollisionCheck (float x, float y, float z, out GameObject target, bool tileCheck)
        {
            target = null;
            Tile tempTile = parent.GetTile(x + collRad*0.8f, y);
            if (tileCheck)
            {
                if (tempTile == null || GetZ(tempTile) <= 0 || (Math.Abs(GetZ(tempTile) - GetZ()) > 10 && !this.Fly) ||
                    GetZ(tempTile) < tempTile.Height || (!this.Fly && tempTile.Unbearable))
                {
                    return true;
                }
                tempTile = parent.GetTile(x - collRad*0.8f, y);
                if (tempTile == null || GetZ(tempTile) <= 0 || (Math.Abs(GetZ(tempTile) - GetZ()) > 10 && !this.Fly) ||
                    GetZ(tempTile) < tempTile.Height || (!this.Fly && tempTile.Unbearable))
                {
                    return true;
                }
                tempTile = parent.GetTile(x, y + collRad*0.8f);
                if (tempTile == null || GetZ(tempTile) <= 0 || (Math.Abs(GetZ(tempTile) - GetZ()) > 10 && !this.Fly) ||
                    GetZ(tempTile) < tempTile.Height || (!this.Fly && tempTile.Unbearable))
                {
                    return true;
                }
                tempTile = parent.GetTile(x, y - collRad*0.8f);
                if (tempTile == null || GetZ(tempTile) <= 0 || (Math.Abs(GetZ(tempTile) - GetZ()) > 10 && !this.Fly) ||
                    GetZ(tempTile) < tempTile.Height || (!this.Fly && tempTile.Unbearable))
                {
                    return true;
                }
            }
            if (!ignored)
            {
                foreach (GameObject obj in parent.Units)
                {
                    if(this.ToString()!="Missle" || ((Missle)this).Master!=obj)
                        if (obj!=this && CollisionCheckInner(x, y, GetZ(tempTile), obj))
                        {
                            target = obj;
                            return true;
                        }
                }
                foreach (GameObject obj in parent.Buildings)
                {
                    if (CollisionCheckInner(x, y, GetZ(tempTile), obj))
                    {
                        target = obj;
                        return true;
                    }
                }
            }
            return false;
        }

        bool CollisionCheckInner (float x, float y, float z, GameObject target)
        {
            float newZ = target.GetZ();
            float distance = Misc.DistanceBetween(x, y, target);
            if (!target.Ignored && ((z<=newZ+target.Height && z>=newZ) || (z+Height<=newZ+target.Height && z+Height>=newZ)) &&
                distance < (target.CollRad + this.CollRad))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        */


        public void Update(float milliseconds)
        {
            float tempZ = GetZ();
            float speed = this.ToString() == "Missle" ? 100000 : 300;
            if(tempZ < viewZ)
            {
                viewZ -= milliseconds / 1000f * speed;
                if (tempZ > viewZ)
                {
                    viewZ = tempZ;
                }
            }
            if(tempZ > viewZ)
            {
                viewZ += milliseconds/1000f * speed;
                if(tempZ < viewZ)
                {
                    viewZ = tempZ;
                }
            }
        }

        //ToString

        public override string ToString()
        {
            return "GameObject";
        }

        public virtual bool Damage (int damage, AttackType type)
        {
            return false;
        }

        public virtual void SetHp (int value)
        {
            
        }

        public virtual Warlord GetOwner()
        {
            return null;
        }

        public virtual Color GetColor()
        {
            return color;
        }
    }
}
