using Ignitus;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgribattleShell.Engine
{
    delegate void ActionOnSkill(int x, int y, Skill skill);
    class Skill
    {
        Actor master;
        float cd;
        float castTime;
        bool channeling;
        Animation animation;
        ActionOnSkill action;
        float mastery;
        bool spell;
        int radius;

        public int Radius { get { return radius; } }
        public bool Spell { get { return spell; } }
        public float Mastery { get 
        {
            if (master != null)
            {
                Tile tile = master.Parent.GetTile(master.X, master.Y);
                if (tile.CheckUnit(this.master))
                {
                    return mastery * (1 + (spell ? tile.SpellMasteryBonus : tile.SkillMasteryBonus));
                }
                else
                {
                    return mastery;
                }
            }
            else
            {
                return mastery;
            }
        } set { mastery = value; } }
        public ActionOnSkill Action { get { return action; } set { action = value; } }
        public Actor Master { get { return master; } set { master = value; } }
        public float Cd { get {
            if (spell)
            {
                if (Master != null)
                {
                    Tile tile = Master.Parent.GetTile(Master.X, Master.Y);
                    if (tile.CheckUnit(this.Master))
                    {
                        return cd / (1 + tile.CdBonus);
                    }
                }
            }
            return cd;

        }
            set { cd = value; }
        }
        public float CastTime { get { return castTime; } set { castTime = value; } }
        public bool Channeling { get { return channeling; } set { channeling = value; } }
        public Animation Animation{get{return animation;}}

        //ObjectConstructor
        public Skill (Skill native, Actor owner)
        {
            this.mastery = native.Mastery;
            this.castTime = native.CastTime;
            this.animation = native.Animation;
            this.action = native.Action;
            this.channeling = native.Channeling;
            this.cd = native.Cd;
            this.master = owner;
            this.spell = native.Spell;
            this.radius = native.Radius;
        }

        //NativeConstructor
        public Skill (float castTime, Animation animation, ActionOnSkill action, bool channeling, float cd, bool spell, int radius, int mastery)
        {
            this.mastery = mastery;
            this.radius = radius;
            this.castTime = castTime;
            this.animation = animation;
            this.action = action;
            this.channeling = channeling;
            this.cd = cd;
            this.spell = spell;
        }
    }

    static class Skills
    {
        public static void TimedDamage (object[] objs)
        {
            GameObject target = (GameObject)objs[0];
            int damage = (int)objs[1];
            AttackType attackType = (AttackType)objs[2];
            if (target.Alive)
            {
                target.Damage(damage, attackType);
            }
        }

        public static void TimedAreaDamage (object[] objs)
        {
            TileObject impacter = (TileObject)objs[0];
            int damage = (int)objs[1];
            AttackType attackType = (AttackType)objs[2];
            if (impacter.OnDamage != null)
            {
                impacter.OnDamage(damage, attackType, impacter);
            }
        }

        public static void DualWieldAttack(int x, int y, Skill skill)
        {
            GameObject target = null;
            TileObject targetObject = skill.Master.TempSquad.Ai.Target;
            skill.Master.Parent.PlaySound(skill.Master, "metal_double_cut");
            if (targetObject != null)
            {
                if (targetObject.ToString() == "Squad")
                {
                    float range = float.MaxValue;
                    Squad impacter = (Squad)targetObject;
                    for (int i = 0; i < 4; i++)
                    {
                        if (impacter.Units[i] != null/* && (((int)(impacter.Units[i].X / Scene.tileSize) == impacter.Position.X) &&
                            ((int)(impacter.Units[i].Y / Scene.tileSize) == impacter.Position.Y) ||
                            ((int)(impacter.Units[i].X / Scene.tileSize) == skill.Master.TempSquad.Position.X &&
                            ((int)(impacter.Units[i].Y / Scene.tileSize) == skill.Master.TempSquad.Position.Y)))*/)
                        {
                            float tempRange = Misc.DistanceBetween(skill.Master, impacter.Units[i]);
                            if (tempRange < range)
                            {
                                target = impacter.Units[i];
                                range = tempRange;
                            }
                        }
                    }
                }
            }
            if (target != null)
            {
                skill.Master.Parent.Timers.Add(new Timer(0.25f, TimedDamage, new object[] { target, (int)skill.Mastery, AttackType.PhysClose }));
                skill.Master.Parent.Timers.Add(new Timer(0.55f, TimedDamage, new object[] { target, (int)skill.Mastery, AttackType.PhysClose }));
            }
        }

        public static void AttackWithSword (int x, int y, Skill skill)
        {
            GameObject target=null;
            TileObject targetObject = skill.Master.TempSquad.Ai.Target;
            skill.Master.Parent.PlaySound(skill.Master, "metal_cut");
            if(targetObject!=null)
            {
                if(targetObject.ToString() == "Squad")
                {
                    float range = float.MaxValue;
                    Squad impacter = (Squad)targetObject;
                    for (int i = 0; i < 4;i++ )
                    {
                        if (impacter.Units[i] != null/* && (((int)(impacter.Units[i].X / Scene.tileSize) == impacter.Position.X) &&
                            ((int)(impacter.Units[i].Y / Scene.tileSize) == impacter.Position.Y) ||
                            ((int)(impacter.Units[i].X / Scene.tileSize) == skill.Master.TempSquad.Position.X &&
                            ((int)(impacter.Units[i].Y / Scene.tileSize) == skill.Master.TempSquad.Position.Y)))*/)
                        {
                            float tempRange = Misc.DistanceBetween(skill.Master, impacter.Units[i]);
                            if(tempRange<range)
                            {
                                target = impacter.Units[i];
                                range = tempRange;
                            }
                        }
                    }
                }
            }
            if(target!=null)
            {
                skill.Master.Parent.Timers.Add(new Timer(0.45f, TimedDamage, new object[] { target, (int)skill.Mastery, AttackType.PhysClose}));
            }
        }

        public static void HeroStrike(int x, int y, Skill skill)
        {
            skill.Master.Parent.PlaySound(skill.Master, "heroic_force");
            if (skill.Master.Parent.Tiles[x, y].TempObject != null && skill.Master.Parent.Tiles[x, y].TempObject.ToString() == "Squad")
            {
                Squad impacter = (Squad)skill.Master.Parent.Tiles[x, y].TempObject;
                int number = 0;
                for (int i = 0; i < 4;i++ )
                {
                    if (impacter.Units[i] != null && (((int)(impacter.Units[i].X/Scene.tileSize)==impacter.Position.X &&
                        ((int)(impacter.Units[i].Y / Scene.tileSize) == impacter.Position.Y))||
                        ((int)(impacter.Units[i].X / Scene.tileSize) == skill.Master.TempSquad.Position.X &&
                        ((int)(impacter.Units[i].Y / Scene.tileSize) == skill.Master.TempSquad.Position.Y)))) number++;
                }
                for (int i = 0; i < 4; i++)
                {
                    if (impacter.Units[i] != null && (((int)(impacter.Units[i].X / Scene.tileSize) == impacter.Position.X) &&
                        ((int)(impacter.Units[i].Y / Scene.tileSize) == impacter.Position.Y) ||
                        ((int)(impacter.Units[i].X / Scene.tileSize) == skill.Master.TempSquad.Position.X &&
                        ((int)(impacter.Units[i].Y / Scene.tileSize) == skill.Master.TempSquad.Position.Y))))
                    {
                        skill.Master.Parent.Timers.Add(new Timer(0.25f, TimedDamage, new object[]
                        { impacter.Units[i], (int)(skill.Mastery/number), AttackType.PhysClose }));
                    }
                }
            }
        }

        public static void MindBlast(int x, int y, Skill skill)
        {
            int xCor = (int)((x + 0.5f) * Scene.tileSize);
            int yCor = (int)((y + 0.5f) * Scene.tileSize);
            skill.Master.Parent.CreateEffect(xCor, yCor, 0, 0.9f,
                "mind_blast_effect", 0.5f, 0, skill.Master.Owner,false);
            skill.Master.Parent.PlaySound(xCor,yCor,0, "magic_splash");
            if(skill.Master.Parent.Tiles[x,y].TempObject!=null)
            {
                TileObject impacter = skill.Master.Parent.Tiles[x, y].TempObject;
                if (impacter.OnDamage != null)
                {
                    impacter.OnDamage((int)skill.Mastery, AttackType.Magic, impacter);
                }
            }
        }

        public static void SwampBlast(int x, int y, Skill skill)
        {
            int xCor = (int)((x + 0.5f) * Scene.tileSize);
            int yCor = (int)((y + 0.5f) * Scene.tileSize);
            skill.Master.Parent.CreateEffect(xCor, yCor, 0, 0.9f,
                "swamp_blast_effect", 0.5f, 0, skill.Master.Owner, false);
            skill.Master.Parent.PlaySound(xCor, yCor, 0, "swamp_splash");
            if (skill.Master.Parent.Tiles[x, y].TempObject != null)
            {
                TileObject impacter = skill.Master.Parent.Tiles[x, y].TempObject;
                if (impacter.OnDamage != null)
                {
                    int damage = (int)skill.Mastery;
                    if (skill.Master.Parent.Tiles[x, y].Height <= 0) damage++;
                    impacter.OnDamage(damage, AttackType.Magic, impacter);
                }
            }
        }

        public static void Harm(int x, int y, Skill skill)
        {
            int xCor = (int)((x + 0.5f) * Scene.tileSize);
            int yCor = (int)((y + 0.5f) * Scene.tileSize);
            /*skill.Master.Parent.CreateEffect(xCor, yCor, 0, 0.9f,
                (Sprite)skill.Master.Parent.Natives["harm_effect"], 0.5f, 0, skill.Master.Owner, false);*/
            skill.Master.Parent.PlaySound((int)skill.Master.X, (int)skill.Master.Y, (int)skill.Master.Z, "small_bell_ring");
            skill.Master.Parent.PlaySound(xCor, yCor, 0, "harm");
            if (skill.Master.Parent.Tiles[x, y].TempObject != null)
            {
                TileObject impacter = skill.Master.Parent.Tiles[x, y].TempObject;
                if (impacter.ToString() == "Squad")
                {
                    if (impacter.OnDamage != null)
                    {
                        impacter.OnDamage((int)skill.Mastery, AttackType.Universal, impacter);
                    }
                    for (int i = 0; i < 4; i++)
                    {
                        if(((Squad)impacter).Units[i]!=null)
                        {
                            skill.Master.Parent.CreateEffect((int)((Squad)impacter).Units[i].X, (int)((Squad)impacter).Units[i].Y, 0, 0.9f,
                                "harm_effect", 0.2f, 0, skill.Master.Owner, false);
                        }
                    }
                }
            }
        }

        public static void CrusherBlow(int x, int y, Skill skill)
        {
            Point shift = new Point(x - skill.Master.TempSquad.Position.X, y - skill.Master.TempSquad.Position.Y);
            for (int i = 0; i < 2; i++)
            {
                int xCalc = x + i * shift.X;
                int yCalc = y + i * shift.Y;
                if (!(xCalc < 2 || xCalc > skill.Master.Parent.Tiles.GetLength(0) - 3 ||
                    yCalc < 2 || yCalc > skill.Master.Parent.Tiles.GetLength(1) - 3))
                {
                    int xCor = (int)((xCalc + 0.5f) * Scene.tileSize);
                    int yCor = (int)((yCalc + 0.5f) * Scene.tileSize);
                    skill.Master.Parent.PlaySound((int)skill.Master.X, (int)skill.Master.Y, (int)skill.Master.Z, "hammer_rock");
                    skill.Master.Parent.CreateEffect(xCor, yCor, -10, 0.9f,
                        "digging_effect", 0.3f, 0, skill.Master.Owner, false);
                    if (skill.Master.Parent.Tiles[xCalc, yCalc].TempObject != null)
                    {
                        TileObject impacter = skill.Master.Parent.Tiles[xCalc, yCalc].TempObject;
                        if (impacter.OnDamage != null)
                        {
                            impacter.OnDamage((int)skill.Mastery, AttackType.Assault, impacter);
                        }
                    }
                }
            }
        }

        public static void SpearThrow (int x, int y, Skill skill)
        {
            Missle missle;
            float deltaAngle = ((int)Misc.GetDirection(skill.Master.Angle))%2==1?-2.2f:2.2f;
            skill.Master.Parent.CreateMissle(out missle,
                (int)(skill.Master.X + Math.Cos(skill.Master.Angle + deltaAngle)*28), 
                (int)(skill.Master.Y + Math.Sin(skill.Master.Angle + deltaAngle)*28), skill.Master.Angle, 
                (Missle)(skill.Master.Parent.Natives["dart"]),skill.Master);
            missle.Range = Misc.DistanceBetween(skill.Master.X, skill.Master.Y, 
                (x+skill.Master.OwnPositionX)*Scene.tileSize, (y+skill.Master.OwnPositionY)*Scene.tileSize);
            missle.Attribute = missle.Range;
            missle.Mastery *= skill.Mastery;
        }

        public static void MortarShot (int x, int y, Skill skill)
        {
            Missle missle;
            Point misslePoint = new Point((int)skill.Master.X, (int)skill.Master.Y);
            if (skill.Master.Angle >= -MathHelper.PiOver4 && skill.Master.Angle < MathHelper.PiOver4)
            {
                // direction = Directions.Right;
                misslePoint += new Point(15, -15);
            }
            else if (skill.Master.Angle >= MathHelper.PiOver4 && skill.Master.Angle < MathHelper.PiOver4*3)
            {
                //  direction = Directions.Up;
                misslePoint += new Point(15,-15);
            }
            else if (skill.Master.Angle < -MathHelper.PiOver4 && skill.Master.Angle >= -MathHelper.PiOver4*3)
            {
                //  direction = Directions.Down;
                misslePoint += new Point(-15, 15);
            }
            else
            {
                //direction = Directions.Left;
                misslePoint += new Point(-15, 15);
            }
            skill.Master.Parent.CreateMissle(out missle,
                misslePoint.X, misslePoint.Y, skill.Master.Angle,
                (Missle)(skill.Master.Parent.Natives["mortar_bullet"]), skill.Master);
            missle.Range = Misc.DistanceBetween(skill.Master.X, skill.Master.Y,
                (x + 0.5f) * Scene.tileSize, (y + 0.5f) * Scene.tileSize) - Scene.tileSize/3;
            missle.Speed = (float)Math.Sqrt(missle.Range * 500 / Math.Sin(0.5f) / Math.Cos(0.5f));
            missle.Range = (float)Math.Sqrt(missle.Range * Math.Sin(0.5f) / Math.Cos(0.5f) / 500) * 1.4f;
            missle.Attribute = missle.Range;
            missle.Mastery *= skill.Mastery;
        }

        public static void GunShoot(int x, int y, Skill skill)
        {
            Missle missle;
            Point misslePoint = new Point((int)skill.Master.X, (int)skill.Master.Y);
            if (skill.Master.Angle >= 0 && skill.Master.Angle < MathHelper.PiOver2)
            {
               // direction = Directions.Right;
                misslePoint += new Point(-20, 0);
            }
            else if (skill.Master.Angle >= MathHelper.PiOver2 && skill.Master.Angle < MathHelper.Pi)
            {
              //  direction = Directions.Up;
                misslePoint += new Point(0, 20);
            }
            else if (skill.Master.Angle < 0 && skill.Master.Angle >= -MathHelper.PiOver2)
            {
                //  direction = Directions.Down;
                misslePoint += new Point(0, -20);
            }
            else
            {
                //direction = Directions.Left;
                misslePoint += new Point(20, 0);
            }
            skill.Master.Parent.CreateMissle(out missle,
                misslePoint.X,misslePoint.Y, skill.Master.Angle,
                (Missle)(skill.Master.Parent.Natives["bullet"]), skill.Master);
            missle.Range = Misc.DistanceBetween(skill.Master.X, skill.Master.Y,
                (x + skill.Master.OwnPositionX) * Scene.tileSize, (y + skill.Master.OwnPositionY) * Scene.tileSize);
            missle.Speed = (float)Math.Sqrt(missle.Range * 500 / Math.Sin(0.5f) / Math.Cos(0.5f));
            missle.Range = (float)Math.Sqrt(missle.Range * Math.Sin(0.5f) / Math.Cos(0.5f) / 500) * 1.4f;
            missle.Attribute = missle.Range;
            missle.Mastery *= skill.Mastery;
        }
    }
}
