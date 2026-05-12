using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ignitus;

namespace AgribattleShell.Engine
{
    delegate void ActionOnHit (Missle missle, float x, float y, float z);
    delegate Vector3 MoveRule (Missle missle, float milliseconds);

    class Missle:GameObject
    {
        ActionOnHit effect;
        MoveRule rule;
        float speed;
        float mastery;
        float range;
        Actor master;
        AttackType type;
        float attribute;

        #region properties
        public float Attribute { get { return attribute; } set { attribute = value; } }
        public AttackType Type { get { return type; } set { type = value; } }
        public Actor Master { get { return master; } set { master = value; } }
        public ActionOnHit Effect { get { return effect; } set { effect = value; } }
        public MoveRule Rule { get { return rule; } set { rule = value; } }
        public float Speed { get { return speed; } set { speed = value; }}
        public float Mastery { get { return mastery; } set { mastery = value; } }
        public float Range { get { return range; } set { range = value; } }
        #endregion

        //ObjectConstructor
        public Missle (Scene parent, float x, float y, float angle, Missle native, Actor master)
            : base(parent, x, y, native.Z + master.GetZ(), angle, native.Height, native.CollRad, native.Size, 
                  native.Sprite.Info, native.Shadow, master.Owner == null ? Color.White : master.Owner.Color)
        {
            this.master = master;
            this.speed = native.Speed;
            this.mastery = native.Mastery;
            this.range = native.Range;
            this.rule = native.Rule;
            this.effect = native.Effect;
            this.type = native.Type;
            if (master.Owner != null)
            {
                ChangeEmittersStartingColor(Color);
            }
        }

        //NAtiveConstructor
        public Missle (int z, int collRad, float size, SpriteInfo sprite, float shadow,
             float speed, float mastery, float range, MoveRule rule, ActionOnHit effect, AttackType type)
            :base(0,0,z,0,(int)(collRad*0.8f),collRad,size,sprite,shadow, Color.White)
        {
            this.type = type;
            this.speed = speed;
            this.mastery = mastery;
            this.range = range;
            this.rule = rule;
            this.effect = effect;
        }

        public override Warlord GetOwner()
        {
            return this.Master.Owner;
        }

        public override string ToString()
        {
            return "Missle";
        }

        public override Color GetColor()
        {
            return Color;
        }

        public void MoveIt(float milliseconds)
        {
            Vector3 pos = Rule(this, milliseconds);
            this.X = pos.X;
            this.Y = pos.Y;
            this.Z = pos.Z;
            if (this.GetZ() < this.Parent.GetTile(this.X,this.Y).Height || this.Range < 0)
            {
                this.Alive = false;
                this.Effect(this, this.X, this.Y, this.Z);
            }
        }


        ///
        public static Vector3 ArrowMove(Missle missle, float milliseconds)
        {
            float speed = missle.Speed * milliseconds / 1000;
            missle.Range -= speed;
            return new Vector3(missle.X + (float)(Math.Cos(missle.Angle) * speed),
                missle.Y + (float)(Math.Sin(missle.Angle) * speed),
                missle.Z);
        }

        public static Vector3 BulletMove (Missle missle, float milliseconds)
        {
            float speed = missle.Speed * milliseconds / 1000;
            missle.Range -= milliseconds / 1000;
            float time = missle.Attribute - missle.Range;
            float deltaZ = (float)Math.Sin(0.5f) * speed - time * 1000 * milliseconds / 1000;
            float deltaX = (float)Math.Cos(0.5f) * speed;
            if (missle.Z <= missle.Parent.GetTile(missle.X, missle.Y).Height)
                missle.Range = -1;
            return new Vector3(missle.X + (float)(Math.Cos(missle.Angle) * deltaX),
                missle.Y + (float)(Math.Sin(missle.Angle) * deltaX),
                missle.Z + deltaZ);
        }

        /// <summary>
        /// 
        /// </summary>
        public static void AssaultDamage(Missle missle, float x, float y, float z)
        {
            Tile tile = missle.Parent.GetTile(x, y);
            int xCor = (int)((tile.X + 0.5f) * Scene.tileSize);
            int yCor = (int)((tile.Y + 0.5f) * Scene.tileSize);
            missle.Parent.CreateEffect(xCor, yCor, 35, 1.5f,
                "explosion", 0.6f, 0, missle.GetOwner(), false);
            missle.Parent.CreateEffect(xCor+(int)(0.49f*Scene.tileSize), yCor+(int)(0.49f*Scene.tileSize), 34, 1.5f,
                "explosion", 0.6f, 0, missle.GetOwner(), false);
            missle.Parent.CreateEffect(xCor + (int)(0.49f * Scene.tileSize), yCor, 34, 1.5f,
                "explosion", 0.6f, 0, missle.GetOwner(), false);
            missle.Parent.CreateEffect(xCor, yCor + (int)(0.49f * Scene.tileSize), 34, 1.5f,
                "explosion", 0.6f, 0, missle.GetOwner(), false);
         /*   missle.Parent.CreateEffect(xCor, yCor + Scene.tileSize / 4, 50, 1.5f,
                (Sprite)missle.Parent.Natives["explosion"], 0.6f, 0, missle.GetOwner(), false);*/
            missle.Parent.PlaySound(xCor, yCor, 0, "explosion");
            if (tile.TempObject != null)
            {
                TileObject impacter = tile.TempObject;
                missle.Parent.Timers.Add(new Timer(0.05f, Skills.TimedAreaDamage, new object[] { impacter, (int)missle.Mastery, missle.Type }));
            }
        }

        public static void ArrowDamage(Missle missle, float x, float y, float z)
        {
            Tile tile = missle.Parent.GetTile(x, y);
            if(tile!=null && tile.TempObject!=null)
            {
                missle.Parent.PlaySound(missle, "range_pierce");
                if(tile.TempObject.ToString() == "Squad")
                {
                    Squad squad = (Squad)tile.TempObject;
                    float range = float.MaxValue;
                    Actor target = null;
                    foreach(Actor act in squad.Units)
                    {
                        if(act!=null)
                        {
                            float r2;
                            if ((r2 = Misc.DistanceBetween(x, y, act)) < act.CollRad + 80)
                            {
                                if(r2<range)
                                {
                                    range = r2;
                                    target = act;
                                }
                            }
                        }
                    }
                    if(target!=null)
                    {
                        int damage = (int)missle.Mastery;
                        if (squad.Units[0] != null && squad.Units[0].Number <= 2)
                            damage/=2;
                        target.Damage(damage, missle.Type);
                    }
                }
                else
                {

                }
            }
        }
    }
}
