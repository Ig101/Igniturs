using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgribattleShell.Engine
{
    class Profession
    {
        ReserveUnit mainUnit;
        ReserveUnit supportUnit;
        Color color;
        Player nativePlayer;
        float victories;
        int games;
        float[] lastTenGames;

        public float Victories { get { return victories; } }
        public int Games { get { return games; } }
        public float[] LastTenGames { get { return lastTenGames; } }
        public Player NativePlayer { get { return nativePlayer; } set { nativePlayer = value; } }
        public ReserveUnit MainUnit { get { return mainUnit; } }
        public ReserveUnit SupportUnit { get { return supportUnit; } }
        public Color Color { get { return color; } }

        public Profession (ReserveUnit mainUnit, ReserveUnit supportUnit, Color color, float[] lastGames, float victories,
            int games)
        {
            this.color = color;
            this.mainUnit = mainUnit;
            this.supportUnit = supportUnit;
            if (lastGames != null)
            {
                this.lastTenGames = new float[10];
                for(int i = 0; i<10;i++)
                {
                    lastTenGames[i] = -1;
                }
            }
            else
            {
                this.lastTenGames = lastGames;
            }
            this.victories = victories;
            this.games = games;
        }

        public void GenerateNewPlayer()
        {
            this.nativePlayer = new Player(color, new Random(), 6, 6, mainUnit, supportUnit, null, null, null, false);
        }

        public void AggregateNewMatch(Crusade crusade)
        {
            if (crusade.TempGenerator.Difficulty > victories)
            {
                for (int i = 1; i < 10; i++)
                {
                    lastTenGames[i - 1] = lastTenGames[i];
                }
                lastTenGames[9] = crusade.Progress / crusade.TempGenerator.MaxProgress;
                victories = (victories * games + lastTenGames[9]) / (games + 1);
                games++;
            }
        }
    }
}
