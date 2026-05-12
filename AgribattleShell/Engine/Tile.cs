using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgribattleShell.Engine
{
    class Tile
    {

        TileType type;
        bool unbearable;
        string sprite;
        string name;
        float height;
        int x;
        int y;

        //
        TileObject tempObject;
        //

        int[] damageAbsorb;
        int stealthBonus;
        float speedBonus;
        float cdBonus;
        float spellMasteryBonus;
        float skillMasteryBonus;
        float depth;
        bool flat;

        int waterStartFrame;

        string[] bonusUnits;

        public TileType Type { get { return type; } }
        public bool Flat { get { return flat; } }
        public TileObject TempObject { get { return tempObject; } set { tempObject = value; } }
        public int X { get { return x; } }
        public int Y { get { return y; } }
        public int WaterStartFrame { get { return waterStartFrame; } }
        public string Name{get{return name;}set{name=value;}}
        public string Sprite { get { return sprite; } set { sprite = value; } }
        public bool Unbearable { get { return unbearable; } set { unbearable = value; } }
        public float Height { get { return height; } set { height = value; } }
        public int[] DamageAbsorb { get { return damageAbsorb; } }
        public int StealthBonus { get { return stealthBonus; } }
        public float SpeedBonus { get { return speedBonus; } }
        public float CdBonus { get { return cdBonus; } }
        public float SpellMasteryBonus { get { return spellMasteryBonus; } }
        public float SkillMasteryBonus { get { return skillMasteryBonus; } }
        public string[] BonusUnits { get { return bonusUnits; } }
        public float Depth { get { return depth; } set { depth = value; } }

        public Tile (Tile native, int x, int y, int waterStartFrame)
        {
            this.type = native.Type;
            this.tempObject = null;
            this.x = x;
            this.y = y;
            this.waterStartFrame = waterStartFrame;
            this.sprite = native.Sprite;
            this.unbearable = native.Unbearable;
            this.name = native.Name;
            this.height = native.Height;
            this.damageAbsorb = native.DamageAbsorb;
            this.stealthBonus = native.StealthBonus;
            this.speedBonus = native.SpeedBonus;
            this.cdBonus = native.CdBonus;
            this.spellMasteryBonus = native.SpellMasteryBonus;
            this.skillMasteryBonus = native.SkillMasteryBonus;
            this.bonusUnits = native.BonusUnits;
            this.depth = (x + y) * Scene.tileSize*2.1f;// -5 + height * 2;
            this.flat = native.Flat;
        }

        public Tile (bool unbearable, string name, TileType type, string sprite, int height,
            int normalDA, int rangeDA, int magicDA, int assaultDA, int stealthBonus, float speedBonus, float cdBonus,
            float skillMasteryBonus, float spellMasteryBonus, string[] bonusUnits, bool flat)
        {
            this.type = type;
            this.flat = flat;
            this.sprite = sprite;
            this.unbearable = unbearable;
            this.name = name;
            this.height = height;
            this.damageAbsorb = new int[]{normalDA,rangeDA,magicDA,assaultDA,0};
            this.stealthBonus = stealthBonus;
            this.speedBonus = speedBonus;
            this.cdBonus = cdBonus;
            this.spellMasteryBonus = spellMasteryBonus;
            this.skillMasteryBonus = skillMasteryBonus;
            this.bonusUnits = bonusUnits;
        }

        public bool CheckUnit (Actor actor)
        {
            return bonusUnits == null || bonusUnits.Contains<string>(actor.Name);
        }

        public override string ToString()
        {
            return "Tile";
        }
    }
}
