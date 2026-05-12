using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgribattleShell.Engine
{
    class Profile
    {
        List<Profession> allowedProfessions;
        List<MissionGenerator> allowedGenerators;
        Crusade tempCrusade;

        public List<Profession> AllowedProfessions { get { return allowedProfessions; } }
        public List<MissionGenerator> AllowedGenerators { get { return allowedGenerators; } }
        public Crusade TempCrusade { get { return tempCrusade; } set { tempCrusade = value; } }

        public Profile()
        {
            this.tempCrusade = null;
            allowedGenerators = new List<MissionGenerator>();
            allowedProfessions = new List<Profession>();
        }

        public void SaveProfile(string path)
        {

        }

        public void LoadProfile(string path)
        {

        }

        public void NewCrusade()
        {

        }
    }
}
