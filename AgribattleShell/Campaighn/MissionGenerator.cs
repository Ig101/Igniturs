using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgribattleShell.Engine
{
    class MissionGenerator
    {
        Vector2 position;
        string textureName;
        int size;
        MissionStatus status;
        Mission[] allMissions;
        Random rand;

        int maxProgress;
        int maxVariation;
        float difficulty;

        public float Difficulty { get { return difficulty; } }
        public int MaxProgress { get { return maxProgress; } }
        public int MaxVariation { get { return maxVariation; } }
        public Vector2 Position { get { return position; } }
        public string TextureName { get { return textureName; } }
        public int Size { get { return size; } }
        public MissionStatus Status { get { return status; } set { status = value; } }
        public Mission[] AllMissions { get { return allMissions; } }

        public MissionGenerator (Vector2 position, string texture, int size, Mission[] allMissions, MissionStatus status,
            float difficulty)
        {
            this.difficulty = difficulty;
            this.position = position;
            this.textureName = texture;
            this.size = size;
            this.allMissions = allMissions;
            this.status = status;
            this.rand = new Random();
            int maxProgress = 0;
            int maxVariation = 0;
            foreach(Mission mission in allMissions)
            {
                if (mission.ProgressTo > maxProgress) maxProgress = mission.ProgressTo;
                for(int  i =0;i<mission.Variations.Length;i++)
                {
                    if (mission.Variations[i] > maxVariation) maxVariation = mission.Variations[i];
                }
            }
            this.maxVariation = maxVariation;
            this.maxProgress = maxProgress;
        }

        public Mission GenerateMission (int progress, int variation)
        {
            //TODO
            return null;
        }
    }
}
