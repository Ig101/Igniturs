using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AgribattleShell.Engine;
using Ignitus;

namespace AgribattleShell
{
    public enum MissionDifficulty { normal, hard, deadly};
    public enum MissionSize { sole, fast, medium, longest};
    public enum MissionStatus { Disabled, Enabled, Completed};
    public enum CampaighnStatus { Victory, Defeat, Process};

    struct ObserverPoint
    {

        Vector2 position;
        int side;
        string spriteName;
        MissionStatus enabled;

        bool selected;
        bool pressed;

        
        public Vector2 Position { get { return position; } }
        public int Side { get { return side; } }
        public string SpriteName { get { return spriteName; } set { spriteName = value; } }
        public MissionStatus Enabled { get { return enabled; } set { enabled = value; } }
        public bool Selected { get { return selected; } set { selected = value; } }
        public bool Pressed { get { return pressed; } set { pressed = value; } }

        public ObserverPoint (Vector2 point, int side, string spriteName)
        {
            this.position = point;
            this.side = side;
            this.spriteName = spriteName;
            this.enabled = MissionStatus.Disabled;
            this.selected = false;
            this.pressed = false;
        }
    }

    class ObserverElement: HudElement
    {
        public delegate void PressMissionAction(IgnitusGame game, Mode mode, ObserverElement element, ObserverPoint point);

        MissionGenerator[] tempGenerator;
        MissionDifficulty difficulty;
        MissionSize size;
        string additionUnit1;
        string additionUnit2;
        string mapImage;
        int profileProgress;

        PressMissionAction action;
        PressMissionAction selectedMissionAction;
        ObserverPoint[] points;
        CampaighnStatus campState;
        bool replays;

        public string MapImage { get { return mapImage; } }
        public bool Replays { get { return replays; } }
        public CampaighnStatus CampState { get { return campState; } set { campState = value; } }
        public PressMissionAction SelectedMissionAction { get { return selectedMissionAction; } }
        public string AdditionUnit1 { get { return additionUnit1; } set { additionUnit1 = value; } }
        public string AdditionUnit2 { get { return additionUnit2; } set { additionUnit2 = value; } }
        public PressMissionAction Action { get { return action; } }
        public ObserverPoint[] Points { get { return points; } set { points = value; } }
        public int ProfileProgress {get{return profileProgress;}}
        public MissionGenerator[] TempGenerator { get { return tempGenerator; } set { tempGenerator = value; } }
        public MissionDifficulty Difficulty { get { return difficulty; } set { difficulty = value; } }
        public MissionSize Size { get { return size; } set { size = value; } }

        public ObserverElement (string name, string mapImage, int x, int y, int width, int height, bool ignored, bool ignoreAnimation, bool ignoreBackAnimation,
            PressMissionAction action, PressMissionAction selectedMissionAction, bool replays):
            base (name,x,y,width,height,ignored,ignoreAnimation, ignoreBackAnimation)
        {
            this.mapImage = mapImage;
            this.replays = replays;
            this.selectedMissionAction = selectedMissionAction;
            this.additionUnit1 = "";
            this.additionUnit2 = "";
            this.action = action;
            tempGenerator = null;
        }

        int notime = 0;
        public override void PassiveUpdate(IgnitusGame game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
            for (int i = 0; i < points.Length; i++)
            {
                points[i].Selected = false;
                if (!state.LeftButtonState && !prevState.LeftButtonState) points[i].Pressed = false;
            }
            if(notime>0) notime--;
            /*if(mode.Name == "game_play" && notime<=0)
            {
                if (state.KeysState[6])
                {
                    game.MainProfile.Crusades[game.MainProfile.TempCrusade].Progress--;
                    game.MainProfile.MissionsSet.Missions[2][1].Mission = game.MainProfile.Crusades[game.MainProfile.TempCrusade].
                Creator(game, game.MainProfile.Crusades[game.MainProfile.TempCrusade]);
                    notime = 40;
                }
                else if (state.KeysState[7])
                {
                    game.MainProfile.Crusades[game.MainProfile.TempCrusade].Progress++;
                    if (game.MainProfile.Crusades[game.MainProfile.TempCrusade].Progress >= game.MainProfile.Crusades[game.MainProfile.TempCrusade].Sequency.Length)
                    {
                        game.MainProfile.Crusades[game.MainProfile.TempCrusade].Progress--;
                    }
                    game.MainProfile.MissionsSet.Missions[2][1].Mission = game.MainProfile.Crusades[game.MainProfile.TempCrusade].
                Creator(game, game.MainProfile.Crusades[game.MainProfile.TempCrusade]);
                    notime = 40;
                }
                else notime = 0;
            }*/
        }

        public override void Update(IgnitusGame game, Mode mode, ControlsState state, ControlsState prevState, float milliseconds)
        {
            Point correctedMousePos = base.TransformPointToElementCoords(state.MousePosition);
            bool selection = true;
            for (int i = 0; i < points.Length;i++ )
            {
                if (points[i].Pressed) selection = false;
            }
            for (int i = 0; i < points.Length; i++)
            {
                if ((points[i].Enabled == MissionStatus.Enabled || (points[i].Enabled == MissionStatus.Completed && replays)) &&
                    CheckPositionOnPoint(points[i], correctedMousePos))
                {
                    points[i].Selected = true && selection;
                    if (selectedMissionAction != null)
                        selectedMissionAction(game, mode, this, points[i]);
                    if (state.LeftButtonState && !prevState.LeftButtonState)
                    {
                        points[i].Pressed = true;
                    }
                    if (points[i].Pressed && !state.LeftButtonState && prevState.LeftButtonState)
                    {
                        points[i].Pressed = false;
                        Action(game, mode, this, points[i]);
                    }
                    break;
                }
            }
            ArrowsMechanicsIgnore(mode, state);
        }

        public override void Draw(IgnitusGame game, Microsoft.Xna.Framework.Matrix animation, Microsoft.Xna.Framework.Color fonColor)
        {
          /*  if(screenForDraw!=null)
            {
                game.DrawSprite(screenForDraw, new Rectangle(X+Width/2, Y+Height/2, Width, Height), Color.White, 0, SpriteEffects.None, 0);
            }*/
            //game.BeginDrawingNoScale(SpriteSortMode.FrontToBack, null);
            if (this.mapImage == null)
            {
                game.GraphicsDevice.Clear(Color.Black);
            }
            else
            {
                game.DrawSprite(mapImage, new Rectangle(Width / 2+X, Height / 2+Y, Width, Height), fonColor, 0, SpriteEffects.None, 0.1f);
            }
            for (int i = 0; i < points.Length; i++)
            {
                //Buttons
                string name = points[i].SpriteName + (points[i].Enabled == MissionStatus.Disabled ? "_disabled" :
                    points[i].Enabled == MissionStatus.Completed ? "_completed" : "");
                Color c = fonColor;
                if (game.ContentTex[name] != null)
                {
                    Vector2 position = points[i].Position;
                    if (points[i].Pressed)
                    {
                        c.R = (byte)Math.Max(0, c.R - 100);
                        c.G = (byte)Math.Max(0, c.G - 100);
                        c.B = (byte)Math.Max(0, c.B - 100);
                    }
                    else if (points[i].Selected)
                    {
                        c.R = (byte)Math.Max(0, c.R - 50);
                        c.G = (byte)Math.Max(0, c.G - 50);
                        c.B = (byte)Math.Max(0, c.B - 50);
                    }
                    game.DrawSprite(name, new Rectangle((int)position.X+X, (int)position.Y+Y,
                        points[i].Side, points[i].Side), c, 0, SpriteEffects.None, 0.5f);
                }
            }
            //game.EndDrawing();
        }

        public override void DrawPreActionsUpdate(IgnitusGame game, Microsoft.Xna.Framework.Color fonColor)
        {
           /* if (screenForDraw == null)
            {
                screenForDraw = new RenderTarget2D(game.GraphicsDevice, Width, Height);
            }
            game.GraphicsDevice.SetRenderTarget(screenForDraw);
            game.GraphicsDevice.Clear(Color.Black);
            game.BeginDrawingNoScale(SpriteSortMode.FrontToBack, null);
            if (this.mapImage == null)
            {
                game.GraphicsDevice.Clear(Color.Black);
            }
            else
            {
                game.DrawSprite(mapImage, new Rectangle(Width/2, Height/2, Width, Height), Color.White, 0, SpriteEffects.None, 0.1f);
            }
            for (int i = 0; i < points.Length; i++)
            {
                //Links
                int[] missions = this.tempSet.Missions[points[i].MissionLink.X][points[i].MissionLink.Y].RequiredMissions;
                //game.DrawSprite("pattern", new Rectangle())
                //Buttons
                string name = points[i].SpriteName + (points[i].Enabled == MissionStatus.Disabled ? "_disabled" :
                    points[i].Enabled == MissionStatus.Completed ? "_completed" : "");
                Color c = Color.White;
                if (game.Textures[name] != null)
                {
                    Vector2 position = points[i].Position;
                    if (points[i].Pressed)
                    {
                        c.R = (byte)Math.Max(0, c.R - 100);
                        c.G = (byte)Math.Max(0, c.G - 100);
                        c.B = (byte)Math.Max(0, c.B - 100);
                    }
                    else if (points[i].Selected)
                    {
                        c.R = (byte)Math.Max(0, c.R - 50);
                        c.G = (byte)Math.Max(0, c.G - 50);
                        c.B = (byte)Math.Max(0, c.B - 50);
                    }
                    game.DrawSprite(name, new Rectangle((int)position.X, (int)position.Y,
                        points[i].Side, points[i].Side), c, 0, SpriteEffects.None, 0.5f);
                }
            }
            game.EndDrawing();
            game.GraphicsDevice.SetRenderTarget(null);*/
        }

        public override string ToString()
        {
            return "Observer";
        }

        //
        bool CheckPositionOnPoint (ObserverPoint point, Point mousePosition)
        {
            return point.Position.X - point.Side / 1.8 <= mousePosition.X &&
                point.Position.X + point.Side / 1.8 >= mousePosition.X &&
                point.Position.Y + point.Side / 1.8 >= mousePosition.Y &&
                point.Position.Y - point.Side / 1.8 <= mousePosition.Y;
        }

        public void UpdateSet ()
        {
            
        }

        public void GenerateNewSet(IgnitusGame game, MissionDifficulty difficulty, MissionSize size,
            int profileProgress, MissionGenerator[] generator)
        {
            Random r = new Random();
            tempGenerator = generator;
            //CreatePoints
            points = new ObserverPoint[tempGenerator.Length];
            for (int i = 0; i < tempGenerator.Length; i++)
            {
                Vector2 pos;
                pos = new Vector2(Width * tempGenerator[i].Position.X, Height * tempGenerator[i].Position.Y);
                points[i] = new ObserverPoint(pos,
                    tempGenerator[i].Size, tempGenerator[i].TextureName);
                points[i].Enabled = tempGenerator[i].Status;
            }
        }

       /* public static MissionSet CustomGenerator (Game1 game, MissionDifficulty difficulty, MissionSize size,
            int profileProgress)
        {
            Random r = new Random();
            int[,] nativeNumbers = new int[4,5]
            {
                {1,0,0,0,0},
                {1,2,1,0,0},
                {1,3,2,1,0},
                {1,2,3,2,1},
            };
            int numberOfStages = size == MissionSize.sole ? 1: size == MissionSize.fast ? 3 : size == MissionSize.medium ? 4 : 5;
            int[] numOfMissions = new int[numberOfStages];
            for(int i = 0; i<numberOfStages;i++)
            {
                numOfMissions[i] = nativeNumbers[(int)size, i];
            }
            MissionSet set = new MissionSet(numOfMissions, 0, "important_mission"+r.Next(100)%4);
            string[,] tileSet = new string[30, 30];
            for (int x = 0; x < 30; x++)
            {
                for (int y = 0; y < 30; y++)
                {
                    tileSet[x, y] = "nothing";
                }
            }
            float[] genes;
            int type = r.Next(100) % 3;
            switch(difficulty)
            {
                case MissionDifficulty.easy:
                    genes = new float[] {0,(float)r.NextDouble()*0.1f + (type==0?0.9f:0),
                        (float)r.NextDouble()*0.1f + (type==1?0.9f:0),(float)r.NextDouble()*0.1f + (type==2?0.9f:0),0};
                    break;
                case MissionDifficulty.medium:
                    genes = new float[] {0,(float)r.NextDouble()*0.2f + (type==0?0.8f:0),
                        (float)r.NextDouble()*0.2f + (type==1?0.8f:0),(float)r.NextDouble()*0.2f + (type==2?0.8f:0),0};
                    break;
                case MissionDifficulty.hard:
                    genes = new float[] {0,(float)r.NextDouble()*0.3f + (type==0?0:0.7f),
                        (float)r.NextDouble()*0.3f + (type==1?0:0.7f),(float)r.NextDouble()*0.3f + (type==2?0:0.7f),0};
                    break;
                default:
                    genes = new float[] { 0, (float)r.NextDouble()*0.2f+0.23f, (float)r.NextDouble()*0.2f+0.23f, 
                        (float)r.NextDouble()*0.2f+0.23f, 0 };
                    break;
            }
            //float[] genes = new float[] { 0, (float)r.NextDouble(), (float)r.NextDouble(), (float)r.NextDouble(), 0 };

            int spArmySize;
            switch (difficulty)
            {
                case MissionDifficulty.easy: spArmySize = 10; break;
                case MissionDifficulty.impossible: spArmySize = 15; break;
                default: spArmySize = 12; break;
            }
            //MissionsContent
            Player secondPlayer;
            if (size != MissionSize.sole)
            {
                secondPlayer = new Player(Races.order.ToString(), new Color(255, 0, 0), Tactics.Order, null, spArmySize,
                    spArmySize, (ReserveUnit)game.Natives["res_order_warrior"], (ReserveUnit)game.Natives["res_order_archer"]
                    , (ReserveUnit)game.Natives["res_order_mage"], null, null, true);
                secondPlayer.SetGenes(genes[0], genes[1], genes[2], genes[3], genes[4]);
                set.Missions[0][0] = new MissionsAndRequires(new Mission(
                    "exploration_mission", SceneMethods.CreateRandomScene, SceneMethods.StartRandomGame, SceneMethods.StandartUpdate,
                    tileSet, secondPlayer, 6, 10, new Color(0, 0, 255), new Rectangle[] { new Rectangle(4, 5, 6, 20) }, difficulty
                    ), new int[] { }, new Vector2(-1,-1), "button",-10);
                for (int i = 1; i < set.Missions.Length - 1; i++)
                {
                    for (int j = 0; j < set.Missions[i].Length; j++)
                    {
                        int[] requirments;
                        switch (i)
                        {
                            case 1: requirments = new int[] { 0 };
                                break;
                            default:
                                if (j == 0)
                                {
                                    requirments = new int[] { 0 };
                                }
                                else if (j == set.Missions[i].Length - 1)
                                {
                                    requirments = new int[] { set.Missions[1].Length - 1 };
                                }
                                else
                                {
                                    if (r.NextDouble() > 0.4)
                                        requirments = new int[] { 0, set.Missions[1].Length - 1 };
                                    else if (r.NextDouble() > 0.2)
                                        requirments = new int[] { set.Missions[1].Length - 1 };
                                    else requirments = new int[] { 0 };
                                }
                                break;

                        }
                        switch (difficulty)
                        {
                            case MissionDifficulty.easy: spArmySize = 12 + r.Next(99) % 3; break;
                            case MissionDifficulty.medium: spArmySize = 20 + r.Next(99) % 3; break;
                            default: spArmySize = 24 + r.Next(100) % 4; break;
                        }
                        secondPlayer = new Player(Races.order.ToString(), new Color(255, 0, 0), Tactics.Order, null, spArmySize,
                            spArmySize, (ReserveUnit)game.Natives["res_order_warrior"], (ReserveUnit)game.Natives["res_order_archer"]
                    , (ReserveUnit)game.Natives["res_order_mage"], null, null, true);
                        secondPlayer.SetGenes(genes[0], genes[1], genes[2], genes[3], genes[4]);
                        set.Missions[i][j] = new MissionsAndRequires(new Mission(
                            "attack_mission", SceneMethods.CreateRandomScene, SceneMethods.StartRandomGame, SceneMethods.StandartUpdate,
                            tileSet, secondPlayer, 10, 14, new Color(0, 0, 255), new Rectangle[] { new Rectangle(4, 5, 6, 20) }, difficulty
                            ), requirments, new Vector2(-1,-1),"button",-10);
                    }
                }
            }
            int[] req;
            if (size != MissionSize.sole)
            {
                req = new int[set.Missions[set.Missions.Length - 2].Length];
                for (int i = 0; i < req.Length; i++)
                    req[i] = i;
            }
            else req = new int[] { };
            switch (difficulty)
            {
                case MissionDifficulty.easy: spArmySize = 14 + r.Next(99) % 3; break;
                case MissionDifficulty.medium: spArmySize = 22 + r.Next(99) % 3; break;
                default: spArmySize = 26 + r.Next(100) % 4; break;
            }
            secondPlayer = new Player(Races.order.ToString(), new Color(255, 0, 0), Tactics.Order, null, spArmySize,
                spArmySize, (ReserveUnit)game.Natives["res_order_warrior"], (ReserveUnit)game.Natives["res_order_archer"]
                    , (ReserveUnit)game.Natives["res_order_mage"], null, null, true);
            secondPlayer.SetGenes(genes[0], genes[1], genes[2], genes[3], genes[4]);
            set.Missions[set.Missions.Length-1][0] = new MissionsAndRequires(new Mission(
                "final_mission", SceneMethods.CreateRandomScene, SceneMethods.StartRandomGame, SceneMethods.StandartUpdate,
                tileSet, secondPlayer, 10, 14, new Color(0, 0, 255), new Rectangle[] { new Rectangle(4, 5, 6, 20) }, difficulty
                ), req, new Vector2(-1,-1),"button",-10);
            //
            return set;
        }*/
    }
}
