using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AgribattleShell.Engine;
using Ignitus;

namespace AgribattleShell
{
    class MissionInfoElement: HudElement
    {
        Mission tempMission;
        Crusade tempCrusade;

        public Crusade TempCrusade { get { return tempCrusade; } }
        public Mission TempMission { get { return tempMission; } set { tempMission = value; } }

        public MissionInfoElement ()
            :base ("mission_info",0,0,0,0,true,false,false)
        {

        }

        public override void PassiveUpdate(IgnitusGame game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
            
        }

        public override void Update(IgnitusGame game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
            
        }

        public override void Draw(IgnitusGame game, Microsoft.Xna.Framework.Matrix animation, Microsoft.Xna.Framework.Color fonColor)
        {
            
        }

        public override void DrawPreActionsUpdate(IgnitusGame game, Microsoft.Xna.Framework.Color fonColor)
        {
            
        }

        public override string ToString()
        {
            return "MissionInfoElement";
        }
    }
}
