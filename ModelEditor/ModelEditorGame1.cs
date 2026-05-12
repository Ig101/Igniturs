using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Windows.Forms;
using System.Collections;
using Size_ = System.Drawing.Size; 
using Point_ = System.Drawing.Point;
using System;
using System.IO;
using WinFormsContentLoading;
using Microsoft.Xna.Framework.Content;
using System.Collections.Generic;

namespace ModelEditor
{
    partial class ModelEditorGame1 : Game
    {

        /// <summary>
        /// /////////////////
        /// </summary>
        /// 
        float rotation = 0;
        int tempAction;
        List<ActionsSet> actions = new List<ActionsSet>();
        /// 
        public int tempAnimation;
        public int tempFrame;
        //
        bool nodeEdit;
        //
        bool playAnimation;
        float tempFrameFloat;
        float zoom;
        Vector2 camPosition;
        //
        Vector2 mousePrevPosition;
        int mouseWheelPrevStation;
        bool HButtonPrev;
        bool LButtonPrev;
        bool NButtonPrev;
        bool actionPrev;
        bool GButtonPrev;
        bool RButtonPrev;
        bool SButtonPrev;
        bool KButtonPrev;
        bool DButtonPrev;
        bool Num1ButtonPrev;
        bool Num3ButtonPrev;
        bool Num7ButtonPrev;
        bool Num9ButtonPrev;
        bool XButtonPrev;
        bool YButtonPrev;
        bool ZButtonPrev;
        bool LeftButtonPrev;
        bool RightButtonPrev;
        //
        ContentBuilder contentBuilder;
        ContentManager contentManager;
        ServiceContainer container;

        //Effect tempEffect;

        public RedactModel tempModel;
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;
        Hashtable textures = new Hashtable();

        public Random rand = new Random();
        public List<Particle> particles = new List<Particle>();

        public ModelEditorGame1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
        }

        /// <summary>
        /// Allows the game to perform any initialization it needs to before starting to run.
        /// This is where it can query for any required services and load any non-graphic
        /// related content.  Calling base.Initialize will enumerate through any components
        /// and initialize them as well.
        /// </summary>
        protected override void Initialize()
        {
            zoom = 1f;
            camPosition = new Vector2(-400, 250);
            //tempModel = new RedactModel(Content.Load<Model>("knight"));
            container = new ServiceContainer();
            container.AddService<IGraphicsDeviceService>(graphics);
            FormInitialize();
            foreach(Control control in pages[0].Controls)
            {
                control.Enabled = false;
            }
            contentBuilder = new ContentBuilder();
            contentManager = new ContentManager(container,
                                                contentBuilder.OutputDirectory);
            spriteBatch = new SpriteBatch(GraphicsDevice);
            base.Initialize();
        }

        /// <summary>
        /// LoadContent will be called once per game and is the place to load
        /// all of your content.
        /// </summary>
        protected override void LoadContent()
        {
            // Create a new SpriteBatch, which can be used to draw textures.
            textures.Add("cursor", Content.Load<Texture2D>("main_cursor"));
            textures.Add("fire", Content.Load<Texture2D>("fire"));
            textures.Add("nothing", Content.Load<Texture2D>("nothing"));
            // TODO: use this.Content to load your game content here
        }

        /// <summary>
        /// UnloadContent will be called once per game and is the place to unload
        /// game-specific content.
        /// </summary>
        protected override void UnloadContent()
        {

        }

        /// <summary>
        /// Allows the game to run logic such as updating the world,
        /// checking for collisions, gathering input, and playing audio.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Update(GameTime gameTime)
        {
            if (IsActive)
            {
                //AnimaPlay
                if(playAnimation)
                {
                    tempFrameFloat += tempModel.Animations[tempAnimation].Speed * (tempModel.Animations[tempAnimation].Reverse?-1:1);
                    if(tempFrameFloat>=tempModel.Animations[tempAnimation].MaxFrames)
                    {
                        tempFrameFloat -= tempModel.Animations[tempAnimation].MaxFrames;
                    }
                    if(tempFrameFloat<0)
                    {
                        tempFrameFloat += tempModel.Animations[tempAnimation].MaxFrames;
                    }
                    tempFrame = (int)tempFrameFloat;
                    ChangeFrame();
                }
                //
                // TODO: Add your update logic here
                if(tempModel!=null)
                {
                    foreach(ParticleEmitter emitter in tempModel.Systems)
                    {
                        emitter.Update(gameTime.ElapsedGameTime.Milliseconds, this);
                    }
                    for (int i = 0; i < particles.Count; i++)
                    {
                        if (!particles[i].Update(gameTime.ElapsedGameTime.Milliseconds))
                        {
                            particles.RemoveAt(i);
                            i--;
                        }
                    }
                }
                if (tempModel == null || (tempModel.ChosenMesh < 0 && tempModel.ChosenSystem<0) || !tempModel.Animations[tempAnimation].Frames[tempFrame].Key)
                {
                    pages[0].Enabled = false;
                }
                else
                {
                    pages[0].Enabled = true;
                    nodeChoice.Enabled = tempModel.ChosenMesh >= 0;
                }
                for(int i = 12; i<pages[0].Controls.Count;i++)
                {
                    pages[0].Controls[i].Enabled = !nodeEdit;
                }
              /*  if(!nodeEdit && tempModel!=null && tempModel.ChosenMesh<0)
                {
                    pages[0].Enabled = false;
                }*/
                MouseState mState = Mouse.GetState();
                KeyboardState kState = Keyboard.GetState();
                //Change
                if (mState.X >= 0 && mState.X <= 600 && mState.Y <= 460 && mState.Y >= 20 && !dummyLabel.Focused)
                {
                    dummyLabel.Focus();
                    dummyLabel.Select();
                }
                if (pages[0].Enabled)
                {
                    if (mState.X >= 0 && mState.X <= 600 && mState.Y <= 460 && mState.Y >= 20 && dummyLabel.Focused && 
                        !actionPrev && !LeftButtonPrev && mState.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed)
                    {
                        while (tempAction <
                            actions.Count)
                        {
                            actions.RemoveAt(tempAction);
                        }
                        switch (mode)
                        {
                            case "trans":
                                if (nodeEdit)
                                {
                                    if (tempModel.ChosenSystem >= 0)
                                    {

                                    }
                                    else
                                    {
                                        actions.Add(new ActionsSet(
                                            new NodeMatrixAction(tempModel.ChosenMesh,
                                                new Vector2(tempModel.NodeCenters[tempModel.ChosenMesh].X,
                                                    tempModel.NodeCenters[tempModel.ChosenMesh].Y))));
                                    }
                                }
                                else
                                {
                                    actions.Add(new ActionsSet(
                                        new FrameMatrixAction(tempModel.ChosenMesh, tempFrame, tempAnimation,
                                            new Vector2(tempModel.Animations[tempAnimation].Frames[tempFrame].
                                                TempTranslation[tempModel.ChosenMesh].X,
                                                tempModel.Animations[tempAnimation].Frames[tempFrame].
                                                TempTranslation[tempModel.ChosenMesh].Y)
                                                , TypeOfOperation.Translation)));

                                }
                                break;
                            case "rotat":
                                actions.Add(new ActionsSet(
                                    new FrameMatrixAction(tempModel.ChosenMesh, tempFrame, tempAnimation,
                                        new Vector2(tempModel.Animations[tempAnimation].Frames[tempFrame].
                                            TempRotation[tempModel.ChosenMesh],
                                            0), TypeOfOperation.Rotation)));
                                break;
                            case "scale":
                                actions.Add(new ActionsSet(
                                    new FrameMatrixAction(tempModel.ChosenMesh, tempFrame, tempAnimation,
                                        new Vector2(tempModel.Animations[tempAnimation].Frames[tempFrame].
                                            TempScale[tempModel.ChosenMesh].X,
                                            tempModel.Animations[tempAnimation].Frames[tempFrame].
                                            TempScale[tempModel.ChosenMesh].Y
                                            ), TypeOfOperation.Scale)));
                                break;
                        }
                    }
                    if(actions.Count>tempAction && actionPrev && LeftButtonPrev && 
                        mState.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Released)
                    {
                        switch (mode)
                        {
                            case "trans":
                                if (nodeEdit)
                                {
                                    if (tempModel.ChosenSystem >= 0)
                                    {

                                    }
                                    else
                                    {
                                        actions[tempAction].AddTempState(
                                            new NodeMatrixAction(tempModel.ChosenMesh,
                                                new Vector2(tempModel.NodeCenters[tempModel.ChosenMesh].X,
                                                    tempModel.NodeCenters[tempModel.ChosenMesh].Y)));
                                        GenerateAnimation(tempAnimation);
                                    }
                                }
                                else
                                {
                                    actions[tempAction].AddTempState(
                                        new FrameMatrixAction(tempModel.ChosenMesh, tempFrame, tempAnimation,
                                            new Vector2(tempModel.Animations[tempAnimation].Frames[tempFrame].
                                                TempTranslation[tempModel.ChosenMesh].X,
                                                tempModel.Animations[tempAnimation].Frames[tempFrame].
                                                TempTranslation[tempModel.ChosenMesh].Y), TypeOfOperation.Translation));
                                    GenerateAnimation(tempAnimation);
                                }
                                break;
                            case "rotat":
                                actions[tempAction].AddTempState(
                                    new FrameMatrixAction(tempModel.ChosenMesh, tempFrame, tempAnimation,
                                        new Vector2(tempModel.Animations[tempAnimation].Frames[tempFrame].
                                            TempRotation[tempModel.ChosenMesh], 0), TypeOfOperation.Rotation));
                                GenerateAnimation(tempAnimation);
                                break;
                            case "scale":
                                actions[tempAction].AddTempState(
                                    new FrameMatrixAction(tempModel.ChosenMesh, tempFrame, tempAnimation,
                                        new Vector2(tempModel.Animations[tempAnimation].Frames[tempFrame].
                                            TempScale[tempModel.ChosenMesh].X,
                                            tempModel.Animations[tempAnimation].Frames[tempFrame].
                                            TempScale[tempModel.ChosenMesh].Y), TypeOfOperation.Scale));
                                GenerateAnimation(tempAnimation);
                                break;
                        }
                        if (actions.Count > 200)
                        {
                            actions.RemoveAt(0);
                        }
                        else
                        {
                            tempAction++;
                        }
                    }
                    if ((actionPrev || mState.X >= 0 && mState.X <= 600 && mState.Y <= 460 && mState.Y >= 20) &&
                        mState.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed)
                    {
                        actionPrev = true;
                        Vector2 deltaPos = -new Vector2(mState.X, mState.Y) + mousePrevPosition;
                        switch (mode)
                        {
                            case "trans":
                                if (nodeEdit)
                                {
                                    if (tempModel.ChosenSystem >= 0)
                                    {
                                            tempModel.Systems[tempModel.ChosenSystem].PositionStart = new Vector2(
                                                tempModel.Systems[tempModel.ChosenSystem].PositionStart.X - (dimensions[0] ?
                                                (float)(deltaPos.X) * zoom:0),
                                                tempModel.Systems[tempModel.ChosenSystem].PositionStart.Y - (dimensions[1]?
                                                (float)(deltaPos.Y) * zoom:0));
                                            posX.Value =
                                                (decimal)tempModel.Systems[tempModel.ChosenSystem].PositionStart.X;
                                            posY.Value =
                                                (decimal)tempModel.Systems[tempModel.ChosenSystem].PositionStart.Y;
                                    }
                                    else
                                    {
                                        if (dimensions[0])
                                            tempModel.NodeCenters[tempModel.ChosenMesh].X -=
                                                (float)(deltaPos.X) * zoom;
                                        if (dimensions[1])
                                            tempModel.NodeCenters[tempModel.ChosenMesh].Y -=
                                                (float)(deltaPos.Y) * zoom;
                                        //
                                        xTextBox.Value =
                                            (decimal)tempModel.NodeCenters[tempModel.ChosenMesh].X;
                                        yTextBox.Value =
                                            (decimal)tempModel.NodeCenters[tempModel.ChosenMesh].Y;
                                    }
                                }
                                else
                                {
                                    if (dimensions[0])
                                        tempModel.Animations[tempAnimation].Frames[tempFrame].TempTranslation[tempModel.ChosenMesh].X -=
                                            (float)(deltaPos.X ) * zoom;
                                    if (dimensions[1])
                                        tempModel.Animations[tempAnimation].Frames[tempFrame].TempTranslation[tempModel.ChosenMesh].Y -=
                                            (float)(deltaPos.Y) * zoom;
                                    //
                                    xTextBox.Value =
                                        (decimal)tempModel.Animations[tempAnimation].Frames[tempFrame].TempTranslation[tempModel.ChosenMesh].X;
                                    yTextBox.Value =
                                        (decimal)tempModel.Animations[tempAnimation].Frames[tempFrame].TempTranslation[tempModel.ChosenMesh].Y;
                                }
                                break;
                            case "rotat":
                               tempModel.Animations[tempAnimation].Frames[tempFrame].SetTempRotation(tempModel.ChosenMesh,
                                        tempModel.Animations[tempAnimation].Frames[tempFrame].TempRotation[tempModel.ChosenMesh] +
                                            ((float)(deltaPos.X)/100));
                                angleTextBox.Value =
                                    (decimal)tempModel.Animations[tempAnimation].Frames[tempFrame].TempRotation[tempModel.ChosenMesh];
                                break;
                            case "scale":
                                float deltaScale = -deltaPos.X/100f;
                                    if (SizeTextBox.Value + (decimal)deltaScale > SizeTextBox.Maximum)
                                    {
                                        SizeTextBox.Value = SizeTextBox.Maximum;
                                    }
                                    else if (SizeTextBox.Value + (decimal)deltaScale < SizeTextBox.Minimum)
                                    {
                                        SizeTextBox.Value = SizeTextBox.Minimum;
                                    }
                                    else
                                    {
                                        SizeTextBox.Value += (decimal)deltaScale;
                                    }
                                break;
                        }
                        if (mState.X < 0)
                        {
                            Mouse.SetPosition(600, mState.Y);
                        }
                        if (mState.X > 600)
                        {
                            Mouse.SetPosition(0, mState.Y);
                        }
                        if (mState.Y < 20)
                        {
                            Mouse.SetPosition(mState.X, 460);
                        }
                        if (mState.Y > 460)
                        {
                            Mouse.SetPosition(mState.X, 20);
                        }
                        mState = Mouse.GetState();
                    }
                    else
                    {
                        actionPrev = false;
                    }
                }
                //View
                if (mState.MiddleButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed)
                {
                    Vector2 deltaPos = -new Vector2(mState.X, mState.Y) + mousePrevPosition;
                    camPosition.X += (float)(deltaPos.X);
                    camPosition.Y -= (float)(deltaPos.Y);
                    if (mState.X < 0)
                    {
                        Mouse.SetPosition(600, mState.Y);
                    }
                    if (mState.X > 600)
                    {
                        Mouse.SetPosition(0, mState.Y);
                    }
                    if (mState.Y < 20)
                    {
                        Mouse.SetPosition(mState.X, 460);
                    }
                    if (mState.Y > 460)
                    {
                        Mouse.SetPosition(mState.X, 20);
                    }
                    mState = Mouse.GetState();
                }
                if (mState.ScrollWheelValue < mouseWheelPrevStation || kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Subtract))
                {
                    zoom += 0.2f;
                    if (zoom > 10)
                    {
                        zoom = 10;
                    }
                }
                if (mState.ScrollWheelValue > mouseWheelPrevStation || kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Add))
                {
                    zoom -= 0.2f;
                    if (zoom < 0.1f)
                    {
                        zoom = 0.1f;
                    }
                }
                //zoomTextBoxCam.Value = (decimal)zoom;
                xTextBoxCam.Value = (decimal)camPosition.X;
                yTextBoxCam.Value = (decimal)camPosition.Y;
                //Move
                if (kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.RightControl) ||
                    kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.LeftControl))
                {
                    if (kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Y) && kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Y) != YButtonPrev
                        && mainMenu.Items[2].Enabled)
                    {
                        RedoButton(null, new EventArgs());
                    }
                    if (kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Z) && kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Z) != ZButtonPrev
                        && mainMenu.Items[1].Enabled)
                    {
                       UndoButton(null, new EventArgs());
                    }
                }
                else
                {
                    if (pages[0].Enabled)
                    {
                      /*  if (kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.H) && kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.H) != HButtonPrev)
                        {
                            ChangeHidenIn(tempModel.ChosenMesh);
                        }
                        if (kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.L) && kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.L) != LButtonPrev)
                        {
                            ChangeLightIn(tempModel.ChosenMesh);
                        }*/
                        if (kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.N) && kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.N) != NButtonPrev)
                        {
                            nodeChoice.Checked = !nodeChoice.Checked;
                            //ChangeEditMode(true);
                        }
                        if (kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.G) && kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.G) != GButtonPrev)
                        {
                            translationChoice.Checked = true;
                        }
                        if (kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.R) && kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.R) != RButtonPrev && !nodeEdit)
                        {
                            rotationChoice.Checked = true;
                        }
                        if (kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.S) && kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.S) != SButtonPrev && !nodeEdit)
                        {
                            scaleChoice.Checked = true;
                        }
                        if (kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.X) && kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.X) != XButtonPrev)
                        {
                            XChoice.Checked = !XChoice.Checked;
                        }
                        if (kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Y) && kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Y) != YButtonPrev)
                        {
                            YChoice.Checked = !YChoice.Checked;
                        }
                    }
                    //
                    if (animationPanel.Enabled)
                    {
                        if (kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.K) && kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.K) != KButtonPrev)
                        {
                            tempModel.Animations[tempAnimation].Frames[tempFrame].Key = !tempModel.Animations[tempAnimation].Frames[tempFrame].Key;
                        }
                    }
                    if (kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Add) && kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Add) != Num1ButtonPrev)
                    {
                        FrontButton(this, new EventArgs());
                    }
                }
                mousePrevPosition = new Vector2(mState.X, mState.Y);
                mouseWheelPrevStation = mState.ScrollWheelValue;
                HButtonPrev = kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.H);
                NButtonPrev = kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.N);
                GButtonPrev = kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.G);
                RButtonPrev = kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.R);
                SButtonPrev = kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.S);
                ZButtonPrev = kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Z);
                YButtonPrev = kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Y);
                XButtonPrev = kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.X);
                KButtonPrev = kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.K);
                DButtonPrev = kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.D);
                LButtonPrev = kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.L);
                Num1ButtonPrev = kState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Add);
                LeftButtonPrev = mState.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed;
                RightButtonPrev = mState.RightButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed;
                for (int i = 0; i < actions.Count; i++)
                {
                    if ((actions[i].TempState == null && i != tempAction))
                    {
                        actions.RemoveAt(i);
                        if (i <= tempAction) tempAction--;
                        i--;
                    }
                }
                CheckUndoRedo();
            }
            base.Update(gameTime);
        }

        /// <summary>
        /// This is called when the game should draw itself.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            RenderTarget2D screen = new RenderTarget2D(GraphicsDevice, 800, 500,false,SurfaceFormat.Rgba64,DepthFormat.Depth24Stencil8);
            GraphicsDevice.SetRenderTarget(screen);
            GraphicsDevice.BlendState = BlendState.AlphaBlend;
            spriteBatch.Begin();
            spriteBatch.Draw((Texture2D)textures["nothing"], 
                new Rectangle(500,(int)camPosition.Y, 1000, 1), new Rectangle(0, 0, 4, 4), Color.Yellow,
                0, new Vector2(2, 2), SpriteEffects.None, 0);
            spriteBatch.Draw((Texture2D)textures["nothing"],
                new Rectangle(-(int)camPosition.X, 500, 1, 1000), new Rectangle(0, 0, 4, 4), Color.Yellow,
                0, new Vector2(2, 2), SpriteEffects.None, 0);
            spriteBatch.End();
            Random r = new Random();
            //rotation += 0.01f;
            if (rotation >= MathHelper.TwoPi) rotation = 0;
            if(tempModel!=null)
            {
                FrameClass tempFrame = tempModel.Animations[tempAnimation].Frames[this.tempFrame];
                spriteBatch.Begin(SpriteSortMode.BackToFront);
                for(int i = 0; i<tempModel.Textures.Length;i++)
                {
                    
                    if (tempFrame.Hiden[i])
                    {
                        Color c = tempModel.Colorisation[i] ? new Color(0, 255, 0) : Color.White;
                        if (i == tempModel.ChosenMesh) c = new Color((byte)(c.R * 0.5f), (byte)(c.G * 0.5f), (byte)(c.B * 0.5f));
                        //tempModel.Animations[tempAnimation].Frames[tempFrame].TempScale
                        spriteBatch.Draw(tempModel.Textures[i], new Rectangle((int)tempFrame.Transformations[i].Position.X - (int)camPosition.X,
                            (int)tempFrame.Transformations[i].Position.Y + (int)camPosition.Y,
                            (int)(tempModel.Textures[i].Width * tempFrame.Transformations[i].Size),
                            (int)(tempModel.Textures[i].Height * tempFrame.Transformations[i].Size)), new Rectangle(0, 0, tempModel.Textures[i].Width,
                                tempModel.Textures[i].Height), c, 
                                tempFrame.Transformations[i].Rotation+(tempModel.RotationImpact[i]?rotation:0), 
                                new Vector2(tempModel.Textures[i].Width / 2,
                                    tempModel.Textures[i].Height / 2), SpriteEffects.None,
                                    (float)(backSide.Checked ? tempModel.BackDepth[i] : tempModel.Depth[i]) / 100);
                    }
                }
                spriteBatch.End();
                spriteBatch.Begin();
                if (nodeEdit)
                {
                    if (tempModel.ChosenMesh >= 0)
                    {
                        spriteBatch.Draw((Texture2D)textures["nothing"], new Rectangle(
                            (int)tempFrame.Transformations[tempModel.ChosenMesh].Position.X -
                            (int)camPosition.X + (int)tempModel.NodeCenters[tempModel.ChosenMesh].X,
                            (int)tempFrame.Transformations[tempModel.ChosenMesh].Position.Y + (int)camPosition.Y +
                            (int)tempModel.NodeCenters[tempModel.ChosenMesh].Y, 4, 4), new Rectangle(0, 0, 4, 4), Color.Yellow,
                            0, new Vector2(2, 2), SpriteEffects.None, 0);
                    }
                }
                spriteBatch.End();
            }
            if (tempModel != null)
            {
                spriteBatch.Begin(SpriteSortMode.Immediate);
                for (int i = 0; i < particles.Count;i++ )
                {
                    //DrawParticle
                    Color c = new Color(particles[i].Parent.ColorStart, particles[i].Alpha);
                    if(particles[i].Parent.Colorisation)
                    {
                        c.B = 0;
                    }
                    spriteBatch.Draw(((Texture2D)textures["fire"]),
                        new Rectangle((int)particles[i].Position.X - (int)camPosition.X, 
                            (int)(particles[i].Position.Z + camPosition.Y - particles[i].Position.Y * 0.5f),
                            (int)particles[i].Size, (int)particles[i].Size),
                            new Rectangle(0, 0, ((Texture2D)textures["fire"]).Width, ((Texture2D)textures["fire"]).Height),
                            c, 0,
                            new Vector2(((Texture2D)textures["fire"]).Width / 2, ((Texture2D)textures["fire"]).Width / 2), SpriteEffects.None, 0);
                }
                if(nodeEdit && tempModel.ChosenSystem>=0)
                {
                    Vector2 position;
                    if (tempModel.Systems[tempModel.ChosenSystem].AttachedMesh >= 0)
                    {
                        position = Vector2.Transform(Vector2.Zero,
                            tempModel.Animations[tempAnimation].Frames[tempFrame].
                            GetTranslationMatrix(tempModel.Systems[tempModel.ChosenSystem].AttachedMesh));
                    }
                    else position = Vector2.Zero;
                    position += tempModel.Systems[tempModel.ChosenSystem].PositionStart;
                    spriteBatch.Draw((Texture2D)textures["nothing"], new Rectangle((int)position.X - (int)camPosition.X,
                    (int)position.Y + (int)camPosition.Y, 4, 4), new Rectangle(0, 0, 4, 4), Color.Green,
                    0, new Vector2(2, 2), SpriteEffects.None, 0);
                }
                spriteBatch.End();
            }
            GraphicsDevice.SetRenderTarget(null);
            spriteBatch.Begin();
            spriteBatch.Draw(screen, new Rectangle(-100, 0, 800, 500), Color.White);
            spriteBatch.Draw(((Texture2D)textures["cursor"]), new Vector2(Mouse.GetState().Position.X, Mouse.GetState().Position.Y),
                new Rectangle(0, 0, 32, 32), Color.White,
                (float)Math.PI * 12 / 9, new Vector2(32, 16), 0.5f, SpriteEffects.None, 0);
            spriteBatch.End();
            screen.Dispose();
            base.Draw(gameTime);
        }


        //
        public void OpenEmptyModel (object sender, EventArgs e)
        {
            tempModel = new RedactModel(new Texture2D[0]);
            emitterView.Nodes.Clear();
            objects.Nodes.Clear();
            objects.Nodes.Add("root", "root");
            objects.Nodes[0].Expand();
            animationPanel.Enabled = true;
            foreach (Control control in pages[1].Controls)
            {
                control.Enabled = true;
            }
            foreach (Control control in pages[0].Controls)
            {
                control.Enabled = true;
            }
            numOfAnimasNUD.Value = tempModel.MaxAnimation;
            tempAnimation = 800;
            MaxAnimasChange(null, new EventArgs());
            MaxFramesChanged(null, new EventArgs());
            tempModel.SynchronizeNodesWithTree(objects.Nodes[0]);
            actions.Clear();
            ((ToolStripMenuItem)mainMenu.Items[0]).DropDownItems[2].Enabled = true;
            ((ToolStripMenuItem)mainMenu.Items[0]).DropDownItems[3].Enabled = true;
            parentMesh.Items.Clear();
            parentMesh.Items.Add("root");
            foreach (string name in tempModel.TextureNames)
            {
                parentMesh.Items.Add(name);
            }
            pages[3].Enabled = true;
            for (int k = 3; k < pages[3].Controls.Count; k++)
            {
                pages[3].Controls[k].Enabled = false;
            }
            //
            tempModel.MaxAnimation = 1;
            numOfAnimasNUD.Value = 1;
            animaBox.Items.Clear();
            for (int i = 0; i < tempModel.MaxAnimation; i++)
            {
                animaBox.Items.Add((AnimaNames)i);
            }
            if (tempAnimation >= numOfAnimasNUD.Value)
            {
                animaBox.SelectedItem = animaBox.Items[0];
                TempAnimaChange(null, new EventArgs());
            }
        }
        
        public void OpenModel (object sender, EventArgs e)
        {
            FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.SelectedPath = Environment.CurrentDirectory;
            dialog.ShowDialog();
            string modelPath = dialog.SelectedPath;
            if(Directory.Exists(modelPath))
            {
                LoadModel(modelPath);
                objects.Nodes.Clear();
                emitterView.Nodes.Clear();
                objects.Nodes.Add("root","root");
                int i = 0;
                for (int k = 0; k < tempModel.Textures.Length;k++ )
                {
                    objects.Nodes[0].Nodes.Add(i.ToString(), tempModel.TextureNames[k]);
                    objects.SelectedNode = objects.Nodes[0].Nodes[i];
                    ChangeSelectedNodeText(i);
                    i++;
                }
                objects.Nodes[0].Expand();
                animationPanel.Enabled = true;
                foreach(Control control in pages[1].Controls)
                {
                    control.Enabled = true;
                }
                foreach (Control control in pages[0].Controls)
                {
                    control.Enabled = true;
                }
                numOfAnimasNUD.Value = tempModel.MaxAnimation;
                tempAnimation = 800;
                MaxAnimasChange(null, new EventArgs());
                MaxFramesChanged(null, new EventArgs());
                tempModel.SynchronizeNodesWithTree(objects.Nodes[0]);
                actions.Clear();
                ((ToolStripMenuItem)mainMenu.Items[0]).DropDownItems[2].Enabled = true;
                ((ToolStripMenuItem)mainMenu.Items[0]).DropDownItems[3].Enabled = true;
                parentMesh.Items.Clear();
                parentMesh.Items.Add("root");
                foreach(string name in tempModel.TextureNames)
                {
                    parentMesh.Items.Add(name);
                }
                pages[3].Enabled = true;
                for(int k = 3; k<pages[3].Controls.Count;k++)
                {
                    pages[3].Controls[k].Enabled = false;
                }
            }
        }

        public void ObjectChoose(object sender, TreeViewEventArgs e)
        {
            int i = -1;
            if(!int.TryParse(e.Node.Name, out i))
            {
                i = -1;
            }
            if(i>=0)
            {
                objects.ContextMenuStrip = treeNodeContextMenu;
            }
            else
            {
                objects.ContextMenuStrip = null;
            }
            SetTempMesh(i);
            foreach (Control control in pages[0].Controls)
            {
                control.Enabled = tempModel.ChosenMesh>=0 && control.Enabled;
            }
        }

        //DATSTRANGE!!!
        void LoadModel(string texturePath)
        {

            // Unload any existing model.
            tempModel = null;
            contentManager.Unload();

            // Tell the ContentBuilder what to build.
            contentBuilder.Clear();
            FileInfo[] textureFilesFirst = new DirectoryInfo(texturePath).GetFiles();
            List<FileInfo> textureFiles = new List<FileInfo>();
            for(int i = 0; i<textureFilesFirst.Length;i++)
            {
                if(textureFilesFirst[i].Extension == ".png")
                {
                    textureFiles.Add(textureFilesFirst[i]);
                }
            }
            for (int i = 0; i < textureFiles.Count; i++)
            {
                contentBuilder.Add(textureFiles[i].FullName, textureFiles[i].Name, null, "TextureProcessor");
            }
            // Build this new model data.
            string buildError = contentBuilder.Build();

            if (string.IsNullOrEmpty(buildError))
            {
                Texture2D[] textures = new Texture2D[textureFiles.Count];
                for(int i = 0; i<textureFiles.Count;i++)
                {
                    textures[i] = contentManager.Load<Texture2D>(textureFiles[i].Name);
                }
                tempModel = new RedactModel(textures);
            }
            else
            {
                // If the build failed, display an error message.
                MessageBox.Show(buildError, "Error");
            }
        }

        void SetTempMesh(int value)
        {
            tempModel.ChosenMesh = value;
            pages[3].Enabled = true;
            for (int k = 3; k < pages[3].Controls.Count; k++)
            {
                pages[3].Controls[k].Enabled = tempModel.ChosenSystem>=0;
            }
            if (value >= 0)
            {
                if (nodeEdit)
                {
                    if (tempModel.ChosenMesh < 0 && tempModel.ChosenSystem > 0)
                    {
                        posX.Value = (decimal)tempModel.Systems[tempModel.ChosenSystem].PositionStart.X;
                        posY.Value = (decimal)tempModel.Systems[tempModel.ChosenSystem].PositionStart.Y;
                    }
                    else
                    {
                        xTextBox.Value = (decimal)tempModel.NodeCenters[tempModel.ChosenMesh].X;
                        yTextBox.Value = (decimal)tempModel.NodeCenters[tempModel.ChosenMesh].Y;
                    }
                }
                else
                {
                    SizeTextBox.Value = (decimal)tempModel.Animations[tempAnimation].Frames[tempFrame].TempScale[tempModel.ChosenMesh].X;
                    //SizeTextBox.Value = (decimal)tempModel.Animations[tempAnimation].Frames[tempFrame].TempScale[tempModel.ChosenMesh].Y;
                    xTextBox.Value = (decimal)tempModel.Animations[tempAnimation].Frames[tempFrame].TempTranslation[tempModel.ChosenMesh].X;
                    yTextBox.Value = (decimal)tempModel.Animations[tempAnimation].Frames[tempFrame].TempTranslation[tempModel.ChosenMesh].Y;
                    angleTextBox.Value = (decimal)tempModel.Animations[tempAnimation].Frames[tempFrame].TempRotation[tempModel.ChosenMesh];
                    nodeChoice.Checked = !tempModel.Animations[tempAnimation].Frames[tempFrame].Hiden[tempModel.ChosenMesh];
                }
                depthChoice.Value = backSide.Checked ? tempModel.BackDepth[tempModel.ChosenMesh] : tempModel.Depth[tempModel.ChosenMesh];
                colorisationChoice.Checked = tempModel.Colorisation[tempModel.ChosenMesh];
                hidenChoice.Checked = tempModel.Animations[tempAnimation].Frames[tempFrame].Hiden[tempModel.ChosenMesh];
                ChangeEditMode(false);
            }
        }

        void CheckUndoRedo()
        {
            ToolStripMenuItem item1 = (ToolStripMenuItem)mainMenu.Items[1];
            ToolStripMenuItem item2 = (ToolStripMenuItem)mainMenu.Items[2];
            item1.Enabled = tempAction > 0;
            item2.Enabled = tempAction < actions.Count && actions[tempAction].TempState!=null;
        }

        void ChangeEditMode (bool change)
        {
            pages[0].Enabled = true;
            if(change) nodeEdit = !nodeEdit;
            if(nodeEdit)
            {
                for(int i = 12; i<pages[0].Controls.Count;i++)
                {
                    pages[0].Controls[i].Enabled = false;
                }
                translationChoice.Checked = true;
            }
            else
            {
                for (int i = 0; i < pages[0].Controls.Count; i++)
                {
                    pages[0].Controls[i].Enabled = true;
                }
            }
        }

        //UHH
        void GenerateAnimation (int animaNum)
        {
            List<int> keyFramesLocations = new List<int>();
            for(int i = 0; i<tempModel.Animations[animaNum].MaxFrames;i++)
            {
                if(tempModel.Animations[animaNum].Frames[i].Key)
                {
                    keyFramesLocations.Add(i);
                }
            }
            //
            for(int i = 0; i<tempModel.Animations[animaNum].MaxFrames;i++)
            {
                int k = 0;
                while(k<keyFramesLocations.Count-1 && !(keyFramesLocations[k]<=i && keyFramesLocations[k+1]>i))
                {
                    k++;
                }
                FrameClass previousKeyFrame = tempModel.Animations[animaNum].Frames[keyFramesLocations[k]];
                FrameClass nextKeyFrame = k<keyFramesLocations.Count-1?
                    tempModel.Animations[animaNum].Frames[keyFramesLocations[k+1]]:null;
                int previousKeyFrameNumber = keyFramesLocations[k];
                int nextKeyFrameNumber = nextKeyFrame == null ? -1 : keyFramesLocations[k + 1];
                for (int o = 0; o < tempModel.NodeCenters.Length;o++ )
                {
                    tempModel.Animations[animaNum].Frames[i].Hiden[o] = previousKeyFrame.Hiden[o];
                }
                for (int o = 0; o < tempModel.Systems.Count;o++ )
                {
                    tempModel.Systems[o].Hiden[animaNum][ i] = tempModel.Systems[o].Hiden[animaNum][ previousKeyFrameNumber];
                }

                    if (nextKeyFrameNumber < 0)
                    {
                        for (int o = 0; o < tempModel.NodeCenters.Length; o++)
                        {
                            tempModel.Animations[animaNum].Frames[i].TempTranslation[o].X = previousKeyFrame.TempTranslation[o].X;
                            tempModel.Animations[animaNum].Frames[i].TempTranslation[o].Y = previousKeyFrame.TempTranslation[o].Y;
                            tempModel.Animations[animaNum].Frames[i].TempRotation[o] = previousKeyFrame.TempRotation[o];
                            tempModel.Animations[animaNum].Frames[i].TempScale[o].X = previousKeyFrame.TempScale[o].X;
                            tempModel.Animations[animaNum].Frames[i].TempScale[o].Y = previousKeyFrame.TempScale[o].Y;
                        }
                    }
                    else
                    {
                        for (int o = 0; o < tempModel.NodeCenters.Length; o++)
                        {
                            tempModel.Animations[animaNum].Frames[i].TempTranslation[o].X = previousKeyFrame.TempTranslation[o].X +
                                (nextKeyFrame.TempTranslation[o].X - previousKeyFrame.TempTranslation[o].X) *
                                (i - previousKeyFrameNumber) / (nextKeyFrameNumber - previousKeyFrameNumber);
                            tempModel.Animations[animaNum].Frames[i].TempTranslation[o].Y = previousKeyFrame.TempTranslation[o].Y +
                                (nextKeyFrame.TempTranslation[o].Y - previousKeyFrame.TempTranslation[o].Y) *
                                (i - previousKeyFrameNumber) / (nextKeyFrameNumber - previousKeyFrameNumber);
                            //Rotation
                            float deltaR = -previousKeyFrame.TempRotation[o] + nextKeyFrame.TempRotation[o];
                            if (deltaR > MathHelper.Pi)
                            {
                                deltaR -= MathHelper.TwoPi;
                            }
                            else if (deltaR < -MathHelper.Pi)
                            {
                                deltaR += MathHelper.TwoPi;
                            }
                            tempModel.Animations[animaNum].Frames[i].SetTempRotation(o, previousKeyFrame.TempRotation[o] +
                                deltaR *
                                (i - previousKeyFrameNumber) / (nextKeyFrameNumber - previousKeyFrameNumber));
                            //
                            tempModel.Animations[animaNum].Frames[i].TempScale[o].X = previousKeyFrame.TempScale[o].X +
                                (nextKeyFrame.TempScale[o].X - previousKeyFrame.TempScale[o].X) *
                                (i - previousKeyFrameNumber) / (nextKeyFrameNumber - previousKeyFrameNumber);
                            tempModel.Animations[animaNum].Frames[i].TempScale[o].Y = previousKeyFrame.TempScale[o].Y +
                                (nextKeyFrame.TempScale[o].Y - previousKeyFrame.TempScale[o].Y) *
                                (i - previousKeyFrameNumber) / (nextKeyFrameNumber - previousKeyFrameNumber);
                            }
                    }
            }
        }
    }
}
