using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgribattleShell.Engine
{
    class Crusade
    {
        int progress;
        int variation;
        float difficultyMod;
        float difficultyAppender;
        MissionGenerator tempGenerator;
        Profession tempProfession;
        Mission tempMission;

        public Mission TempMission { get { return tempMission; } }
        public float DifficultyAppender { get { return difficultyAppender; } set { difficultyAppender = value; } }
        public Profession TempProfession { get { return tempProfession; } }
        public MissionGenerator TempGenerator { get { return tempGenerator; } }
        public int Progress { get { return progress; } set { progress = value; } }
        public int Variation { get { return variation; } set { variation = value; } }
        public float DifficultyMod { get { return difficultyMod; } set { difficultyMod = value; } }

        public Crusade(Profession tempProfession, int progress, int variation, int difficultyMod, int difficultyAppender, 
            MissionGenerator generator)
        {
            this.tempProfession = tempProfession;
            this.progress = progress;
            this.variation = variation;
            this.difficultyMod = difficultyMod;
            this.difficultyAppender = difficultyAppender;
            this.tempGenerator = generator;
        }

        public void CalculateDifficultyMod()
        {
            //TODO
            difficultyMod = 1f;
            difficultyAppender = 0f;
        }

        public void ToNextMission()
        {
            progress++;
            variation = tempMission.VariationTo;
            difficultyMod += difficultyAppender;
            if (difficultyMod > 1) difficultyMod = 1;
            tempMission = tempGenerator.GenerateMission(progress, variation);
        }
    }
}
