using Ignitus;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgribattleShell.Engine
{
    class Actor:GameObject
    {
        Squad tempSquad;
        float ownPositionX;
        float ownPositionY;
        Class unitClass;
        AIBehavior nativeBehavior;

        DamagedEvent damageEffect;
        DamagedEvent evasionEffect;
        DamagedEvent deathEffect;

        float stunned;

        int value;
        string deathSound;

        bool back;
        bool move;
        float action;
        float cd;
        int tempSkill;
        int skillX;
        int skillY;

        float speed;
        int hp;
        int maxHp;
        int stealth;
        Skill[] skills;

        float wantedAngle;
        float angleSpeed;

        byte[] defence;
        byte[] maxDefence;
        float prevDist;
        int number;

        #region properties
        public DamagedEvent DeathEffect { get { return deathEffect; } }
        public int Number { get { return number; } set { number = value; } }
        public AIBehavior NativeBehavior { get { return nativeBehavior; } }
        public int MaxHp { get { return maxHp; } set { maxHp = value; } }
        public float PrevDist { get { return prevDist; } set { prevDist = value; } }
        public bool Back { get { return back; } set { back = value; } }
        public Class UnitClass { get { return unitClass; } set { unitClass = value; } }
        public Warlord Owner
        {
            get
            {
                if(tempSquad!=null)
                {
                    return tempSquad.Owner;
                }
                return null;
            }
        }
        public float OwnPositionX { get { return ownPositionX; } set { ownPositionX = value; } }
        public float OwnPositionY { get { return ownPositionY; } set { ownPositionY = value; } }
        public Squad TempSquad { get { return tempSquad; } set { tempSquad = value; } }
        public DamagedEvent DamageEffect { get { return damageEffect; } }
        public DamagedEvent EvasionEffect { get { return evasionEffect; } }
        public float Stunned { get { return stunned; }
            set
            {
                stunned = value;
                if(stunned>0)
                {
                    move = false;
                    this.Sprite.StandAnimation = Ignitus.Animation.Stand;
                }
                else
                {
                    this.Sprite.StandAnimation = Ignitus.Animation.Stand;
                    Move = move;
                }
            }
        }
        public byte[] Defence { get { return defence; } }
        public byte[] MaxDefence { get { return maxDefence; } }
        public float WantedAngle { get { return wantedAngle; } set { wantedAngle = value; } }
        public float AngleSpeed { get { return angleSpeed; } set { angleSpeed = value; } }
        public float Action{get{return action;}set{action=value;}}
        public int Value { get { return value; } }
        public string DeathSound { get { return deathSound; } }
        public bool MoveForAI { set { if(Stunned<=0) move = value; } }
        public bool Move { get { return move; } set {
            if (Stunned <= 0)
            {
                move = value;
                if ((byte)Sprite.StandAnimation <= 3)
                {
                    if (!move)
                    {
                        if (cd <= 0)
                        {
                            Sprite.StandAnimation = Ignitus.Animation.Stand;
                        }
                        else
                        {
                            Sprite.StandAnimation = Ignitus.Animation.Stand;
                        }
                    }
                    else
                    {
                        if (cd <= 0)
                        {
                            Sprite.StandAnimation = Ignitus.Animation.Move;
                        }
                        else
                        {
                            Sprite.StandAnimation = Ignitus.Animation.Move;
                        }
                    }
                }
            }
        } }
        public float Cd { get { return cd; } set { cd = value; } }
        public int TempSkill { get { return tempSkill; } set { tempSkill = value; } }
        public float Speed { get {
            if (Parent != null)
            {
                Tile tile = Parent.GetTile(X, Y);
                if (tile.CheckUnit(this))
                {
                    return speed * (tile.SpeedBonus + 1) * (cd > 0 ? 0.6f : 1);
                }
                else
                {
                    return speed * (cd > 0 ? 0.6f : 1);
                }
            }
            else
            {
                return speed;
            }
        } set { speed = value; } }
        public float SpeedView { get { return speed; } }
        public float SpeedMod
        {
            get
            {
                return Speed / speed / (cd > 0 ? 0.6f : 1);
            }
        }
        public int Hp
        {
            get { return hp; }
        }
        public Skill[] Skills { get { return skills; } set { skills = value; } }
        public int Stealth { get {
            if (Parent != null)
            {
                Tile tile = Parent.GetTile(X, Y);
                if (tile.CheckUnit(this))
                {
                    return stealth + tile.StealthBonus;
                }
                else
                {
                    return stealth;
                }
            }
            else
            {
                return stealth;
            }
        } set { stealth = value; } }
        #endregion

        //ObjectConstructor
        public Actor (Scene parent, int x, int y, float angle, Actor native, float ownPositionX, float ownPositionY)
            : base(parent, x, y, native.Z, angle, native.Height, native.CollRad, native.Size, native.Sprite.Info, 
                  native.Shadow, Color.White)
        {
            this.deathEffect = native.DeathEffect;
            this.wantedAngle = angle;
            this.Name = native.Name;
            this.ownPositionX = ownPositionX;
            this.ownPositionY = ownPositionY;
            this.damageEffect = native.DamageEffect;
            this.evasionEffect = native.EvasionEffect;
            this.hp = native.Hp;
            this.maxHp = native.Hp;
            this.speed = native.Speed;
            this.stealth = native.Stealth;
            this.deathSound = native.DeathSound;
            this.value = native.Value;
            this.maxDefence = (byte[])native.MaxDefence.Clone();
            this.defence = (byte[])native.Defence.Clone();
            this.angleSpeed = 5f;
            this.number = native.Number;
            if(native.Skills!=null)
            {
                skills = new Skill[native.Skills.Length];
                for(int i = 0; i<native.Skills.Length;i++)
                {
                    skills[i] = new Skill(native.Skills[i], this);
                }
            }
            if (Owner != null)
            {
                ChangeEmittersStartingColor(Owner.Color);
            }
        }

        //NativeConstructor
        public Actor (string name, Class unitClass, int z, int height, int collRad, float size, SpriteInfo sprite,
            int hp, float speed, int stealth, string deathSound, int value,
            byte closeDef, byte rangeDef, byte magicDef, byte assaultDef,
            DamagedEvent damageEffect, DamagedEvent evasionEffect, DamagedEvent deathEffect,
            Skill[] skills, AIBehavior nativeBehavior, int number, float shadow)
            :base(0,0,z,0,height,collRad,size,sprite,shadow, Color.White)
        {
            this.deathEffect = deathEffect;
            this.number = number;
            this.nativeBehavior = nativeBehavior;
            this.UnitClass = unitClass;
            this.Name = name;
            this.skills = skills;
            this.damageEffect = damageEffect;
            this.evasionEffect = evasionEffect;
            this.hp = hp;
            this.speed = speed;
            this.stealth = stealth;
            this.deathSound = deathSound;
            this.value = value;
            this.maxDefence = new byte[] { closeDef, rangeDef, magicDef, assaultDef, 0 };
            this.defence = new byte[] { closeDef, rangeDef, magicDef, assaultDef, 0 };
        }

        public override string ToString()
        {
            return "Actor";
        }
        //
        public void Update(float milliseconds)
        {
            if(Stunned<=0 && this.WantedAngle != this.Angle && this.Sprite.Animation==this.Sprite.StandAnimation)
            {
                float angSpeed = AngleSpeed * milliseconds/1000;
                if (Math.Abs(WantedAngle - Angle) > angSpeed && Math.Abs(WantedAngle-Angle) < Math.PI*2-angSpeed)
                {
                    bool b = WantedAngle > Angle;
                    if (Math.Abs(WantedAngle - Angle) > Math.PI) b = !b;
                    float angleBefore = Angle;
                    Angle += (b ? angSpeed : -angSpeed);
                    if (Math.Abs(angleBefore - Angle) > angSpeed * 4 && Math.Abs(WantedAngle - Angle) <= angSpeed)
                        Angle = WantedAngle;
                }
                else
                {
                    Angle = WantedAngle;
                }
            }
            if (this.Action > 0)
            {
                this.Action -= milliseconds / 1000f;
                if(this.Action<=0)
                {
                    skills[tempSkill].Action(skillX, skillY, skills[tempSkill]);
                    this.Cd = skills[tempSkill].Cd;
                    if (skills[tempSkill].Channeling)
                    {
                        this.Sprite.StandAnimation = Ignitus.Animation.Stand;
                    }
                    Move = move;
                }
            }
            if(Stunned>0)
            {
                this.Stunned -= (float)milliseconds / 1000f;
            }
            if (this.Cd > 0)
            {
                this.Cd -= (float)milliseconds / 1000f;
            }
            base.Update(milliseconds);
        }
        //
        public bool Cast(int skillNum, int x, int y)
        {
            if (Stunned<=0 && skillNum>=0 && skillNum<skills.Length && this.Cd <= 0 && this.Action <=0 && this.Sprite.Animation==this.Sprite.StandAnimation)
            {
                this.Cd = skills[skillNum].Cd;
                //this.Sprite.SetAnimation(skills[skillNum].Animation);
                this.Sprite.Animation = skills[skillNum].Animation;
                if (skills[skillNum].Channeling) this.Sprite.StandAnimation = skills[skillNum].Animation;
                this.Action = skills[skillNum].CastTime;
                this.TempSkill = skillNum;
                this.skillX = x;
                this.skillY = y;
                return true;
            }
            else return false;
        }

        public void MoveIt (float milliseconds)
        {
            if(this.Move)
            {
                float speed = Sprite.Animation == Animation.Move || Sprite.Animation == Animation.Move ? tempSquad.SquadSpeed : 1f;
                this.X += (float)Math.Cos(Angle) * speed * milliseconds / 1000 * (back?-1:1);
                this.Y += (float)Math.Sin(Angle) * speed * milliseconds / 1000 * (back?-1:1);
            }
        }

        public override bool Damage(int damage, AttackType type)
        {
            if (defence[(byte)type] > 0)
            {
                defence[(byte)type]--;
                if (evasionEffect != null) evasionEffect(this);
                return false;
            }
            if (damage >= 0)
            {
                Tile tile = Parent.GetTile(X, Y);
                if (tile.CheckUnit(this))
                {

                    damage -= tile.DamageAbsorb[(int)type];
                }
                damage = Math.Max(1, damage);
                this.hp -= damage;
                if (hp <= 0)
                {
                    hp = 0;
                    Parent.DestroyObjectWithCorpse(this);
                }
                defence[(byte)type] = maxDefence[(byte)type];
                if (damageEffect != null) damageEffect(this);
            }
            else
            {
                hp = Math.Min(maxHp, hp - damage);
            }
            return true;
        }

        public override void SetHp(int value)
        {
            hp = value;
            if (hp <= 0)
            {
                hp = 0;
                Parent.DestroyObjectWithCorpse(this);
            }
        }

        public override Warlord GetOwner()
        {
            if(tempSquad!=null)
            {
                return tempSquad.Owner;
            }
            return null;
        }

        public override Microsoft.Xna.Framework.Color GetColor()
        {
            return Owner == null ? Color.White : Owner.Color;
        }

        public static void BloodEffect (GameObject obj)
        {
            obj.Parent.CreateEffect((int)(obj.X), (int)(obj.Y), 25, 0.9f,
                "blood_effect", 0.05f, 0, obj.GetOwner(), false);
        }

        public static void ShieldEffect(GameObject obj)
        {
            obj.Parent.PlaySound(obj, "shield_sound");
            obj.Parent.CreateEffect((int)(obj.X), (int)(obj.Y), 25, 0.7f,
                "shield_effect", 0.1f, 0, obj.GetOwner(), false);
        }

        public static void CreateHeroGrave (object[] objs)
        {
            GameObject obj =(GameObject)objs[0];
            Warlord owner = (Warlord)objs[1];
            Tile tile = (Tile)objs[2];
            GameObject grave = new GameObject(obj.Parent, (int)obj.X, (int)obj.Y,
                obj.Angle, (GameObject)obj.Parent.Natives["hero_grave"], 1f, owner.Color);
            grave.Z = obj.Z;
            grave.ViewZ = obj.Z;
            obj.Parent.Objects.Add(grave);
            tile.Unbearable = false;
            tile.TempObject = new Barrier(new GameObject[] { grave }, tile, owner, Barrier.HeroResurrection);
        }

        public static void SpawnHeroGrave (GameObject obj)
        {
            Scene scene = obj.Parent;
            Squad tempSquad = ((Actor)obj).tempSquad;
            if(scene.GetTile(obj.X,obj.Y)!=tempSquad.Position)
            {
                obj.X = (tempSquad.Position.X + ((Actor)obj).OwnPositionX) * Scene.tileSize;
                obj.Y = (tempSquad.Position.Y + ((Actor)obj).OwnPositionY) * Scene.tileSize;
            }
            scene.CreateEffect((int)obj.X, (int)obj.Y, (int)obj.Z, obj.Size, "hero_grave_animation", 0.45f, 
                obj.Angle, obj.GetOwner(), false);
            Tile tile = tempSquad.Position;
            tile.Unbearable = true;
            scene.Timers.Add(new Timer(0.45f, CreateHeroGrave, new object[] { obj, obj.GetOwner(), tile }));
        }
    }
}
