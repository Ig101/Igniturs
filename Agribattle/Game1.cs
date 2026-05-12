using System;
using Ignitus;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.IO;

namespace Agribattle
{

    public class Game1 : IgnitusGame
    {
        public Game1()
            :base(new Vector2(-16,-16),32,MathHelper.Pi + MathHelper.PiOver4,new Point(2560,1600))
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            // IsFixedTimeStep = false;
            // graphics.SynchronizeWithVerticalRetrace = false;
        }

        protected override void Initialize()
        {
            base.Initialize();
            modes.Add("loadingScreen", new Mode(null, new HudElement[]{
                    new SpriteElement("loadingScreen", -160,-100,2880,1800,"loadingScreen",Color.White,new Rectangle(0,0,1415,849),
                        false,false),
                    new LoadingWheelElement("loading", 2400,1460,200,200,"loadingWheel",Color.White,1,Game1.PreLoadingMethodBeforeStart,Game1.PreLoadingMethodBeforeStart, false,false),
                    new LabelElement("loading_name",40,1420,2560,"loading",true,false,new Color(255,243,113),"largeFont",false,false)
                    }, 5, "loadingScreen", Mode.BlackGlow, null, false));
            GoToLoadingMode(new object[] { this }, PreLoadingMethodBeforeStart, LoadingMethodBeforeStart, "main");
        }

        protected override void Update(GameTime gameTime)
        {           

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            base.Draw(gameTime);
        }

        //

        protected override void LoadConfigFromFile(System.IO.StreamReader reader)
        {
            
        }

        protected override void LoadProfile()
        {
            //Modes

            //Profile
        }

        protected override void LoadStartConfig()
        {
            winResolution = Resolution.R800x480;
        }

        protected override bool SaveConfigCore(System.IO.StreamWriter writer)
        {
            return true;
        }

        protected override void SaveProfile()
        {
            
        }

        protected override object LoadNativeParser(string type, string name, string[] parametres)
        {
            return null;
        }

        #region loading
        void LoadLoadingContent()
        {
            if (File.Exists(Environment.CurrentDirectory + "\\Content\\" + "NewSpriteFont" + ".xnb"))
                content.Add("largeFont",Content.Load<SpriteFont>("NewSpriteFont"));
            if (File.Exists(Environment.CurrentDirectory + "\\Content\\" + "lesser" + ".xnb"))
                content.Add("mediumFont", Content.Load<SpriteFont>("lesser"));
            if (File.Exists(Environment.CurrentDirectory + "\\Content\\" + "small" + ".xnb"))
                content.Add("smallFont",Content.Load<SpriteFont>("small"));
            if (File.Exists(Environment.CurrentDirectory + "\\Content\\" + "smallest" + ".xnb"))
                content.Add("systemFont",Content.Load<SpriteFont>("smallest"));
            if (File.Exists(Environment.CurrentDirectory + "\\Content\\loadingWheel.xnb"))
            {
                content.Add("loadingWheel", Content.Load<Texture2D>("loadingWheel"));
            }
            if (File.Exists(Environment.CurrentDirectory + "\\Content\\main_cursor.xnb"))
            {
                content.Add("cursor", Content.Load<Texture2D>("main_cursor"));
            }
        }

        public static void PreLoadingMethodBeforeStart(object[] objs)
        {
            Game1 game = (Game1)objs[0];
            game.Content.Unload();
            game.content.Clear();
            game.LoadLoadingContent();
            game.content.Add("loadingScreen", game.Content.Load<Texture2D>("loadingScreen"));
        }

        public static void LoadingMethodBeforeStart(object[] objs)
        {
            Game1 game = (Game1)objs[0];
            game.LoadMainInformation();
            game.LoadMainContent();
        }
        #endregion
    }
}
