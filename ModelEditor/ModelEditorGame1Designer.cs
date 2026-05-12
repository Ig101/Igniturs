using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Windows.Forms;
using System.Collections;
using Size_ = System.Drawing.Size; 
using Point_ = System.Drawing.Point;
using Color_ = System.Drawing.Color;
using System;

namespace ModelEditor
{
    partial class ModelEditorGame1 : Game
    {
        Label dummyLabel;
        ContextMenuStrip treeNodeContextMenu;
        //
        MenuStrip mainMenu;
        TreeView objects;
        TabPage[] pages;
        Form generalForm;
        //
        NumericUpDown xTextBox;
        NumericUpDown yTextBox;
        NumericUpDown angleTextBox;
        NumericUpDown SizeTextBox;

        RadioButton translationChoice;
        RadioButton rotationChoice;
        RadioButton scaleChoice;

        CheckBox XChoice;
        CheckBox YChoice;

        NumericUpDown depthChoice;
        CheckBox backSide;
        CheckBox colorisationChoice;
        CheckBox hiden;
        CheckBox nodeChoice;
        CheckBox rotationImpactChoice;
        CheckBox hidenChoice;

        bool[] dimensions { get {
            bool[] dims = new bool[2];
            dims[0] = XChoice.Checked || (!XChoice.Checked && !YChoice.Checked);
            dims[1] = YChoice.Checked || (!XChoice.Checked && !YChoice.Checked);
            return dims; 
        } }

        string mode { get {
            if (translationChoice.Checked) return "trans";
            if (rotationChoice.Checked) return "rotat";
            if (scaleChoice.Checked) return "scale";
            return "lol";
        } }

        Button ResetPosition;
        //
        ListBox animaBox;
        Label tempAnimaaLabel;
        NumericUpDown numOfAnimasNUD;
        NumericUpDown animaSpeedNUD;
        NumericUpDown numOfFramesNUD;
        CheckBox reverse;
        //
        NumericUpDown xTextBoxCam;
        NumericUpDown yTextBoxCam;
        NumericUpDown zoomTextBoxCam;
        //
        TreeView emitterView;
        TextBox spriteName;
        CheckBox shown;
        NumericUpDown particleTime;
        NumericUpDown particleNumber;
        NumericUpDown posX;
        NumericUpDown posY;
        NumericUpDown shiftX;
        NumericUpDown shiftY;
        NumericUpDown shiftZ;
        NumericUpDown velocityStart;
        NumericUpDown sizeStart;
        NumericUpDown angleStart;
        NumericUpDown alphaStart;
        NumericUpDown colorR;
        NumericUpDown colorG;
        NumericUpDown colorB;
        NumericUpDown velocityRange;
        NumericUpDown sizeRange;
        NumericUpDown angleRange;
        NumericUpDown velocitySpeed;
        NumericUpDown angleSpeed;
        NumericUpDown sizeSpeed;
        NumericUpDown alphaSpeed;
        CheckBox colorisationEmitter;
        ComboBox parentMesh;
        //
        Panel animationPanel;
        /// <summary>
        /// Allows the game to perform any initialization it needs to before starting to run.
        /// This is where it can query for any required services and load any non-graphic
        /// related content.  Calling base.Initialize will enumerate through any components
        /// and initialize them as well.
        /// </summary>
        /// 
        void TreeDragStarted (object sender, ItemDragEventArgs e)
        {
            if(((TreeNode)e.Item).Name!="root")
                ((TreeView)sender).DoDragDrop(e.Item, DragDropEffects.Move);
        }

        void TreeDragEnded (object sender, DragEventArgs e)
        {
            TreeNode newNode;
            if (e.Data.GetDataPresent("System.Windows.Forms.TreeNode", false))
            {
                Point_ pt = ((TreeView)sender).PointToClient(new Point_(e.X, e.Y));
                TreeNode DestinationNode = ((TreeView)sender).GetNodeAt(pt);
                newNode = (TreeNode)e.Data.GetData("System.Windows.Forms.TreeNode");
                if(DestinationNode.TreeView == newNode.TreeView &&
                    DestinationNode!=newNode)
                {
                    DestinationNode.Nodes.Add((TreeNode)newNode.Clone());
                    newNode.Remove();
                    tempModel.SynchronizeNodesWithTree(objects.Nodes[0]);
                }
            }
        }

        void TreeDrag (object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Move;
        }

        protected void FormInitialize()
        {
            // TODO: Add your initialization logic here
            graphics.PreferredBackBufferWidth = 800;
            graphics.PreferredBackBufferHeight = 500;
            
            graphics.ApplyChanges();
            //
            #region Menu
            mainMenu = new MenuStrip();
            ToolStripMenuItem[] buttons = new ToolStripMenuItem[3];
            buttons[0] = new ToolStripMenuItem();
            buttons[0].Name = "file";
            buttons[0].Text = "File";
            buttons[1] = new ToolStripMenuItem();
            buttons[1].Text = "Undo";
            buttons[1].Click += UndoButton;
            buttons[2] = new ToolStripMenuItem();
            buttons[2].Text = "Redo";
            buttons[2].Click += RedoButton;
            mainMenu.Items.AddRange(buttons);
            buttons[0].DropDownItems.Add("Open texturePack");
            buttons[0].DropDownItems[0].Click += OpenModel;
            buttons[0].DropDownItems.Add("Open empty texturePack");
            buttons[0].DropDownItems[1].Click += OpenEmptyModel;
            buttons[0].DropDownItems.Add("Load anima");
            buttons[0].DropDownItems.Add("Save anima");
            buttons[0].DropDownItems[2].Enabled = false;
            buttons[0].DropDownItems[3].Click += SaveAnimation;
            buttons[0].DropDownItems[3].Enabled = false;
            buttons[0].DropDownItems[2].Click += LoadAnimation;
            buttons[0].DropDownItems.Add("Exit");
            buttons[0].DropDownItems[4].Click += Exit;
            #endregion
            //
            #region Objects
            objects = new TreeView();
            objects.Location = new Point_(5, 25);
            objects.Size = new Size_(200, 118);
            objects.Name = "objects";
            objects.ItemDrag += TreeDragStarted;
            objects.DragDrop += TreeDragEnded;
            objects.DragEnter += TreeDrag;
            objects.AllowDrop = true;
            objects.AfterSelect += ObjectChoose;
            #endregion
            //
            TabControl options = new TabControl();
            options.Location = new Point_(5, 145);
            options.Size = new Size_(200, 355);
            options.Name = "options";
            options.SizeMode = TabSizeMode.Fixed;
            options.ItemSize = new Size_(43, 20);
            //
            #region Pages
            pages = new TabPage[4];
            pages[0] = new TabPage();
            pages[0].Name = "characters";
            pages[0].Text = "Object";
            pages[0].BackColor = System.Drawing.Color.White;
            pages[1] = new TabPage();
            pages[1].Name = "anima";
            pages[1].Text = "Animation";
            pages[1].BackColor = System.Drawing.Color.White;
            pages[2] = new TabPage();
            pages[2].Name = "camera";
            pages[2].Text = "Camera";
            pages[2].BackColor = System.Drawing.Color.White;
            pages[3] = new TabPage();
            pages[3].Name = "particles";
            pages[3].Text = "Patricles";
            pages[3].BackColor = System.Drawing.Color.White;
            options.TabPages.AddRange(pages);
            //
            ResetPosition = new Button();
            ResetPosition.Location = new Point_(5, 280);
            ResetPosition.Text = "Reset to default";
            ResetPosition.Size = new Size_(100, 20);
            ResetPosition.BackColor = Color_.LightGray;
            ResetPosition.Click += ChangeToDefault;
            pages[0].Controls.Add(ResetPosition);
            XChoice = new CheckBox();
            XChoice.Checked = false;
            XChoice.Text = "X";
            XChoice.Location = new Point_(150, 10);
            XChoice.Size = new Size_(40, 20);
            XChoice.CheckedChanged += XCheckerCheck;
            pages[0].Controls.Add(XChoice);
            YChoice = new CheckBox();
            YChoice.Checked = false;
            YChoice.Text = "Y";
            YChoice.Location = new Point_(150, 30);
            YChoice.Size = new Size_(40, 20);
            YChoice.CheckedChanged += YCheckerCheck;
            pages[0].Controls.Add(YChoice);
            nodeChoice = new CheckBox();
            nodeChoice.Checked = false;
            nodeChoice.Text = "Node edit";
            nodeChoice.Location = new Point_(120, 280);
            nodeChoice.Size = new Size_(80, 20);
            nodeChoice.CheckedChanged += NodeCheckerCheck;
            pages[0].Controls.Add(nodeChoice);
            translationChoice = new RadioButton();
            translationChoice.Checked = true;
            translationChoice.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            translationChoice.Location = new Point_(5, 10);
            translationChoice.Size = new Size_(90, 20);
            translationChoice.Text = "Translation:";
            translationChoice.CheckedChanged += GCheckerCheck;
            pages[0].Controls.Add(translationChoice);
            Label tempLabel = new Label();
            tempLabel.Text = "X";
            tempLabel.Size = new Size_(20,20);
            tempLabel.Location = new Point_(15, 33);
            pages[0].Controls.Add(tempLabel);
            xTextBox = new NumericUpDown();
            xTextBox.Location = new Point_(35, 30);
            xTextBox.Size = new Size_(100, 20);
            xTextBox.DecimalPlaces = 4;
            xTextBox.Maximum = 9900;
            xTextBox.Minimum = -9900;
            xTextBox.ValueChanged += ChangeTranslationX;
            pages[0].Controls.Add(xTextBox);
            tempLabel = new Label();
            tempLabel.Text = "Y";
            tempLabel.Size = new Size_(20, 20);
            tempLabel.Location = new Point_(15, 53);
            pages[0].Controls.Add(tempLabel);
            yTextBox = new NumericUpDown();
            yTextBox.Location = new Point_(35, 50);
            yTextBox.Size = new Size_(100, 20);
            yTextBox.DecimalPlaces = 4;
            yTextBox.Maximum = 9900;
            yTextBox.Minimum = -9900;
            yTextBox.ValueChanged += ChangeTranslationY;
            pages[0].Controls.Add(yTextBox);
            //
            rotationChoice = new RadioButton();
            rotationChoice.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            rotationChoice.Location = new Point_(5, 80);
            rotationChoice.Size = new Size_(90, 20);
            rotationChoice.Text = "Rotation:";
            rotationChoice.CheckedChanged += GCheckerCheck;
            pages[0].Controls.Add(rotationChoice);
            angleTextBox = new NumericUpDown();
            angleTextBox.Location = new Point_(35, 100);
            angleTextBox.Size = new Size_(100, 20);
            angleTextBox.DecimalPlaces = 4;
            angleTextBox.Maximum = 10;
            angleTextBox.Minimum = -10;
            angleTextBox.Increment = 0.04m;
            angleTextBox.ValueChanged += ChangeRotation;
            pages[0].Controls.Add(angleTextBox);
            //
            scaleChoice = new RadioButton();
            scaleChoice.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            scaleChoice.Location = new Point_(5, 130);
            scaleChoice.Size = new Size_(90, 20);
            scaleChoice.Text = "Scale:";
            scaleChoice.CheckedChanged += GCheckerCheck;
            pages[0].Controls.Add(scaleChoice);
            SizeTextBox = new NumericUpDown();
            SizeTextBox.Location = new Point_(35, 150);
            SizeTextBox.Size = new Size_(100, 20);
            SizeTextBox.DecimalPlaces = 4;
            SizeTextBox.Maximum = 5;
            SizeTextBox.Minimum = 0.2m;
            SizeTextBox.DecimalPlaces = 1;
            SizeTextBox.Increment = 0.1m;
            SizeTextBox.ValueChanged += ChangeScaleX;
            pages[0].Controls.Add(SizeTextBox);
            rotationImpactChoice = new CheckBox();
            rotationImpactChoice.Checked = false;
            rotationImpactChoice.Text = "RotationImpact";
            rotationImpactChoice.Location = new Point_(15, 200);
            rotationImpactChoice.Size = new Size_(100, 20);
            rotationImpactChoice.CheckedChanged += RotationImpactChanged;
            pages[0].Controls.Add(rotationImpactChoice);
            hidenChoice = new CheckBox();
            hidenChoice.Checked = false;
            hidenChoice.Text = "Hiden";
            hidenChoice.Location = new Point_(115, 200);
            hidenChoice.Size = new Size_(100, 20);
            hidenChoice.CheckedChanged += HidenChanged;
            pages[0].Controls.Add(hidenChoice);
          /*  tempLabel = new Label();
            tempLabel.Text = "Y";
            tempLabel.Size = new Size_(20, 20);
            tempLabel.Location = new Point_(15, 173);
            pages[0].Controls.Add(tempLabel);
            ySizeTextBox = new NumericUpDown();
            ySizeTextBox.Location = new Point_(35, 170);
            ySizeTextBox.Size = new Size_(100, 20);
            ySizeTextBox.DecimalPlaces = 4;
            ySizeTextBox.Maximum = 5;
            ySizeTextBox.Minimum = 0.2m;
            ySizeTextBox.DecimalPlaces = 1;
            ySizeTextBox.Increment = 0.1m;
            ySizeTextBox.ValueChanged += ChangeScaleY;
            pages[0].Controls.Add(ySizeTextBox);*/
            //
            tempLabel = new Label();
            tempLabel.Text = "Other:";
            tempLabel.Size = new Size_(200, 20);
            tempLabel.Location = new Point_(5, 180);
            pages[0].Controls.Add(tempLabel);
            backSide = new CheckBox();
            backSide.Checked = false;
            backSide.Text = "BackSide";
            backSide.Location = new Point_(15, 220);
            backSide.Size = new Size_(80, 20);
            backSide.CheckedChanged += SideChanged;
            pages[0].Controls.Add(backSide);
            colorisationChoice = new CheckBox();
            colorisationChoice.Checked = false;
            colorisationChoice.Text = "Colorisation";
            colorisationChoice.Location = new Point_(95, 220);
            colorisationChoice.Size = new Size_(180, 20);
            colorisationChoice.CheckedChanged += ColorisationChanged;
            pages[0].Controls.Add(colorisationChoice);
            depthChoice = new NumericUpDown();
            depthChoice.Location = new Point_(35, 240);
            depthChoice.Size = new Size_(100, 20);
            depthChoice.Maximum = 500;
            depthChoice.Minimum = 0;
            depthChoice.DecimalPlaces = 0;
            depthChoice.Increment = 1;
            depthChoice.ValueChanged += ChangeTempDepth;
            pages[0].Controls.Add(depthChoice);
            /////////////////////
            tempLabel = new Label();
            tempLabel.Size = new Size_(90, 20);
            tempLabel.Location = new Point_(5, 10);
            tempLabel.Text = "Num of animas:";
            pages[1].Controls.Add(tempLabel);
            numOfAnimasNUD = new NumericUpDown();
            numOfAnimasNUD.Location = new Point_(100, 8);
            numOfAnimasNUD.Size = new Size_(50, 20);
            numOfAnimasNUD.Minimum = 1;
            numOfAnimasNUD.Maximum = 10;
            numOfAnimasNUD.Enabled = false;
            numOfAnimasNUD.ValueChanged += MaxAnimasChange;
            pages[1].Controls.Add(numOfAnimasNUD);
            animaBox = new ListBox();
            animaBox.Size = new Size_(180, 140);
            animaBox.Location = new Point_(6, 30);
            animaBox.SelectedIndexChanged += TempAnimaChange;
            pages[1].Controls.Add(animaBox);
            tempLabel = new Label();
            tempLabel.Size = new Size_(180, 20);
            tempLabel.Location = new Point_(6, 175);
            tempLabel.Text = "nothing";
            tempAnimaaLabel = tempLabel;
            pages[1].Controls.Add(tempLabel);
            tempLabel = new Label();
            tempLabel.Size = new Size_(90, 20);
            tempLabel.Location = new Point_(10, 205);
            tempLabel.Text = "Num of frames:";
            pages[1].Controls.Add(tempLabel);
            tempLabel = new Label();
            tempLabel.Size = new Size_(90, 20);
            tempLabel.Location = new Point_(10, 225);
            tempLabel.Text = "Speed:";
            pages[1].Controls.Add(tempLabel);
            animaSpeedNUD = new NumericUpDown();
            animaSpeedNUD.Size = new Size_(50, 20);
            animaSpeedNUD.Location = new Point_(100, 223);
            animaSpeedNUD.Minimum = 0.25m;
            animaSpeedNUD.Maximum = 4;
            animaSpeedNUD.DecimalPlaces = 2;
            animaSpeedNUD.Value = 1;
            animaSpeedNUD.Increment = 0.1m;
            animaSpeedNUD.Enabled = false;
            animaSpeedNUD.ValueChanged += SpeedChanged;
            pages[1].Controls.Add(animaSpeedNUD);
            numOfFramesNUD = new NumericUpDown();
            numOfFramesNUD.Size = new Size_(50, 20);
            numOfFramesNUD.Location = new Point_(100, 203);
            numOfFramesNUD.Minimum = 1;
            numOfFramesNUD.Maximum = 98;
            numOfFramesNUD.Enabled = false;
            numOfFramesNUD.ValueChanged += MaxFramesChanged;
            pages[1].Controls.Add(numOfFramesNUD);
            reverse = new CheckBox();
            reverse.Size = new Size_(180, 20);
            reverse.Location = new Point_(10, 245);
            reverse.Text = "Reversed";
            reverse.Enabled = false;
            reverse.CheckedChanged += ReverseChanged;
            pages[1].Controls.Add(reverse);
            Button button = new Button();
            button.Location = new Point_(6, 270);
            button.Size = new Size_(90, 20);
            button.Text = "Play";
            button.Click += PlayButton;
            button.Enabled = false;
            button.BackColor = Color_.LightGray;
            pages[1].Controls.Add(button);
            button = new Button();
            button.Location = new Point_(100, 270);
            button.Size = new Size_(90, 20);
            button.Text = "Stop";
            button.Click += StopButton;
            button.BackColor = Color_.LightGray;
            button.Enabled = false;
            pages[1].Controls.Add(button);
            button = new Button();
            button.Location = new Point_(6, 300);
            button.Size = new Size_(185, 20);
            button.Text = "CopyFirstFrameToAll";
            button.Click += CopyFirstFrame;
            button.BackColor = Color_.LightGray;
            button.Enabled = false;
            pages[1].Controls.Add(button);
            //
            tempLabel = new Label();
            tempLabel.Text = "Position:";
            tempLabel.Location = new Point_(5,30);
            tempLabel.Height = 20;
            pages[2].Controls.Add(tempLabel);
            tempLabel = new Label();
            tempLabel.Text = "X";
            tempLabel.Size = new Size_(20, 20);
            tempLabel.Location = new Point_(15, 53);
            pages[2].Controls.Add(tempLabel);
            xTextBoxCam = new NumericUpDown();
            xTextBoxCam.Location = new Point_(35, 50);
            xTextBoxCam.Size = new Size_(100, 20);
            xTextBoxCam.DecimalPlaces = 4;
            xTextBoxCam.Maximum = 9900;
            xTextBoxCam.Minimum = -9900;
            xTextBoxCam.ValueChanged += ChangeCameraX;
            pages[2].Controls.Add(xTextBoxCam);
            tempLabel = new Label();
            tempLabel.Text = "Y";
            tempLabel.Size = new Size_(20, 20);
            tempLabel.Location = new Point_(15, 73);
            pages[2].Controls.Add(tempLabel);
            yTextBoxCam = new NumericUpDown();
            yTextBoxCam.Location = new Point_(35, 70);
            yTextBoxCam.Size = new Size_(100, 20);
            yTextBoxCam.DecimalPlaces = 4;
            yTextBoxCam.Maximum = 9900;
            yTextBoxCam.Minimum = -9900;
            yTextBoxCam.ValueChanged += ChangeCameraY;
            pages[2].Controls.Add(yTextBoxCam);
            //
          /*tempLabel = new Label();
            tempLabel.Text = "Zoom:";
            tempLabel.Size = new Size_(50, 20);
            tempLabel.Location = new Point_(15, 103);
            pages[2].Controls.Add(tempLabel);
            zoomTextBoxCam = new NumericUpDown();
           zoomTextBoxCam.Location = new Point_(65, 100);
           zoomTextBoxCam.Size = new Size_(100, 20);
           zoomTextBoxCam.DecimalPlaces = 4;
           zoomTextBoxCam.Maximum = 10;
           zoomTextBoxCam.Minimum = 0.1m;
           zoomTextBoxCam.Increment = 0.1m;
           zoomTextBoxCam.ValueChanged += ChangeCameraZoom;
            pages[2].Controls.Add(zoomTextBoxCam);*/
            button = new Button();
            button.Size = new Size_(170,20);
            button.Location = new Point_(6, 130);
            button.Text = "Center";
            button.Click += FrontButton;
            button.BackColor = Color_.LightGray;
            pages[2].Controls.Add(button);
            ////
            emitterView = new TreeView();
            emitterView.Size = new Size_(185, 40);
            emitterView.Location = new Point_(5, 5);
            emitterView.NodeMouseClick += ClickOnTheEmitter;
            pages[3].Controls.Add(emitterView);
            button = new Button();
            button.Location = new Point_(5, 50);
            button.Size = new Size_(90, 20);
            button.Text = "Add";
            button.BackColor = Color_.LightGray;
            button.Click += AddEmitterClick;
            pages[3].Controls.Add(button);
            button = new Button();
            button.Location = new Point_(100, 50);
            button.Size = new Size_(90, 20);
            button.Text = "Remove";
            button.BackColor = Color_.LightGray;
            button.Click += RemoveEmitterClick;
            pages[3].Controls.Add(button);
            spriteName = new TextBox();
            spriteName.Location = new Point_(5, 75);
            spriteName.Size = new Size_(75, 20);
            spriteName.TextChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(spriteName);
            parentMesh = new ComboBox();
            parentMesh.Location = new Point_(110, 75);
            parentMesh.Size = new Size_(85, 20);
            parentMesh.SelectedIndexChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(parentMesh);
            shown = new CheckBox();
            shown.Location = new Point_(80, 75);
            shown.Size = new Size_(50, 20);
            shown.CheckedChanged += ChangeShown;
            pages[3].Controls.Add(shown);
            //
            tempLabel = new Label();
            tempLabel.Location = new Point_(5, 100);
            tempLabel.Size = new Size_(60, 20);
            tempLabel.Text = "Color:";
            pages[3].Controls.Add(tempLabel);
            colorB = new NumericUpDown();
            colorB.Location = new Point_(140, 97);
            colorB.Size = new Size_(50, 20);
            colorB.AutoScaleMode = AutoScaleMode.None;
            colorB.Maximum = 255;
           // colorB.Controls[0].Visible = false;
            colorB.ValueChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(colorB);
            colorG = new NumericUpDown();
            colorG.Location = new Point_(105, 97);
            colorG.Size = new Size_(50, 20);
            colorG.Maximum = 255;
          //  colorG.Controls[0].Visible = false;
            colorG.ValueChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(colorG);
            colorR = new NumericUpDown();
            colorR.Location = new Point_(70, 97);
            colorR.Size = new Size_(50, 20);
            colorR.Maximum = 255;
         //   colorR.Controls[0].Visible = false;
            colorR.ValueChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(colorR);
            //
            tempLabel = new Label();
            tempLabel.Location = new Point_(5, 130);
            tempLabel.Size = new Size_(60, 20);
            tempLabel.Text = "Position:";
            pages[3].Controls.Add(tempLabel);
            posY = new NumericUpDown();
            posY.Location = new Point_(105, 127);
            posY.Size = new Size_(50, 20);
            posY.AutoScaleMode = AutoScaleMode.None;
            posY.Maximum = 1000;
            posY.Minimum = -1000;
            //posY.Controls[0].Visible = false;
            posY.ValueChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(posY);
            posX = new NumericUpDown();
            posX.Location = new Point_(70, 127);
            posX.Size = new Size_(50, 20);
            posX.Maximum = 1000;
            posX.Minimum = -1000;
           // posX.Controls[0].Visible = false;
            posX.ValueChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(posX);
            //
            tempLabel = new Label();
            tempLabel.Location = new Point_(5, 155);
            tempLabel.Size = new Size_(60, 20);
            tempLabel.Text = "PosShift:";
            pages[3].Controls.Add(tempLabel);
            shiftY = new NumericUpDown();
            shiftY.Location = new Point_(140, 152);
            shiftY.Size = new Size_(50, 20);
            shiftY.AutoScaleMode = AutoScaleMode.None;
            shiftY.Maximum = 1000;
            shiftY.Minimum = 0;
            //shiftY.Controls[0].Visible = false;
            shiftY.ValueChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(shiftY);
            shiftZ = new NumericUpDown();
            shiftZ.Location = new Point_(105, 152);
            shiftZ.Size = new Size_(50, 20);
            shiftZ.Maximum = 1000;
            shiftZ.Minimum = 0;
           // shiftZ.Controls[0].Visible = false;
            shiftZ.ValueChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(shiftZ);
            shiftX = new NumericUpDown();
            shiftX.Location = new Point_(70, 152);
            shiftX.Size = new Size_(50, 20);
            shiftX.Maximum = 1000;
            shiftX.Minimum = 0;
            //shiftX.Controls[0].Visible = false;
            shiftX.ValueChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(shiftX);
            //
            tempLabel = new Label();
            tempLabel.Location = new Point_(5, 180);
            tempLabel.Size = new Size_(60, 20);
            tempLabel.Text = "StartVeSi:";
            pages[3].Controls.Add(tempLabel);
            sizeStart = new NumericUpDown();
            sizeStart.Location = new Point_(105, 177);
            sizeStart.Size = new Size_(50, 20);
            sizeStart.AutoScaleMode = AutoScaleMode.None;
            sizeStart.Maximum = 1000;
            sizeStart.Minimum = -1000;
           // sizeStart.Controls[0].Visible = false;
            sizeStart.ValueChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(sizeStart);
            velocityStart = new NumericUpDown();
            velocityStart.Location = new Point_(70, 177);
            velocityStart.Size = new Size_(50, 20);
            velocityStart.AutoScaleMode = AutoScaleMode.None;
            velocityStart.Maximum = 1000;
            velocityStart.Minimum = -1000;
            //velocityStart.Controls[0].Visible = false;
            velocityStart.ValueChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(velocityStart);
            colorisationEmitter = new CheckBox();
            colorisationEmitter.Location = new Point_(155, 127);
            colorisationEmitter.Text = "WC";
            colorisationEmitter.Size = new Size_(50, 20);
            colorisationEmitter.CheckedChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(colorisationEmitter);
            //
            tempLabel = new Label();
            tempLabel.Location = new Point_(5, 205);
            tempLabel.Size = new Size_(60, 20);
            tempLabel.Text = "StartAnAl:";
            pages[3].Controls.Add(tempLabel);
            alphaStart = new NumericUpDown();
            alphaStart.Location = new Point_(105, 202);
            alphaStart.Size = new Size_(50, 20);
            alphaStart.AutoScaleMode = AutoScaleMode.None;
            alphaStart.Maximum = 1;
            alphaStart.Minimum = 0;
            alphaStart.DecimalPlaces = 3;
           // alphaStart.Controls[0].Visible = false;
            alphaStart.ValueChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(alphaStart);
            angleStart = new NumericUpDown();
            angleStart.Location = new Point_(70, 202);
            angleStart.Size = new Size_(50, 20);
            angleStart.AutoScaleMode = AutoScaleMode.None;
            angleStart.DecimalPlaces = 3;
            angleStart.Maximum = 6;
            angleStart.Minimum = -6;
            // angleStart.Controls[0].Visible = false;
            angleStart.ValueChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(angleStart);
            //
            tempLabel = new Label();
            tempLabel.Location = new Point_(5, 230);
            tempLabel.Size = new Size_(65, 20);
            tempLabel.Text = "RangeASV:";
            pages[3].Controls.Add(tempLabel);
            velocityRange = new NumericUpDown();
            velocityRange.Location = new Point_(140, 227);
            velocityRange.Size = new Size_(50, 20);
            velocityRange.AutoScaleMode = AutoScaleMode.None;
            velocityRange.Maximum = 1000;
            velocityRange.Minimum = 0;
            // angleStart.Controls[0].Visible = false;
            velocityRange.ValueChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(velocityRange);
            sizeRange = new NumericUpDown();
            sizeRange.Location = new Point_(105, 227);
            sizeRange.Size = new Size_(50, 20);
            sizeRange.AutoScaleMode = AutoScaleMode.None;
            sizeRange.Maximum = 1000;
            sizeRange.Minimum = 0;
            // alphaStart.Controls[0].Visible = false;
            sizeRange.ValueChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(sizeRange);
            angleRange = new NumericUpDown();
            angleRange.Location = new Point_(70, 227);
            angleRange.Size = new Size_(50, 20);
            angleRange.AutoScaleMode = AutoScaleMode.None;
            angleRange.Maximum = 6;
            angleRange.Minimum = 0;
            angleRange.DecimalPlaces = 3;
            // alphaStart.Controls[0].Visible = false;
            angleRange.ValueChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(angleRange);
            //
            tempLabel = new Label();
            tempLabel.Location = new Point_(5, 255);
            tempLabel.Size = new Size_(60, 20);
            tempLabel.Text = "SpeedVeSi:";
            pages[3].Controls.Add(tempLabel);
            velocitySpeed = new NumericUpDown();
            velocitySpeed.Location = new Point_(105, 252);
            velocitySpeed.Size = new Size_(50, 20);
            velocitySpeed.AutoScaleMode = AutoScaleMode.None;
            velocitySpeed.Maximum = 1000;
            velocitySpeed.Minimum = -1000;
            // angleStart.Controls[0].Visible = false;
            velocitySpeed.ValueChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(velocitySpeed);
            sizeSpeed = new NumericUpDown();
            sizeSpeed.Location = new Point_(70, 252);
            sizeSpeed.Size = new Size_(50, 20);
            sizeSpeed.AutoScaleMode = AutoScaleMode.None;
            sizeSpeed.Maximum = 1000;
            sizeSpeed.Minimum = -1000;
            // alphaStart.Controls[0].Visible = false;
            sizeSpeed.ValueChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(sizeSpeed);
            //
            tempLabel = new Label();
            tempLabel.Location = new Point_(5, 280);
            tempLabel.Size = new Size_(60, 20);
            tempLabel.Text = "SpeedAnAL:";
            pages[3].Controls.Add(tempLabel);
            alphaSpeed = new NumericUpDown();
            alphaSpeed.Location = new Point_(105, 277);
            alphaSpeed.Size = new Size_(50, 20);
            alphaSpeed.AutoScaleMode = AutoScaleMode.None;
            alphaSpeed.Maximum = 100;
            alphaSpeed.Minimum = -100;
            // angleStart.Controls[0].Visible = false;
            alphaSpeed.ValueChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(alphaSpeed);
            angleSpeed = new NumericUpDown();
            angleSpeed.Location = new Point_(70, 277);
            angleSpeed.Size = new Size_(50, 20);
            angleSpeed.AutoScaleMode = AutoScaleMode.None;
            angleSpeed.Maximum = 600;
            angleSpeed.Minimum = -600;
            // alphaStart.Controls[0].Visible = false;
            angleSpeed.ValueChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(angleSpeed);
            // 
            tempLabel = new Label();
            tempLabel.Location = new Point_(5, 305);
            tempLabel.Size = new Size_(40, 20);
            tempLabel.Text = "Period:";
            pages[3].Controls.Add(tempLabel);
            particleTime = new NumericUpDown();
            particleTime.Location = new Point_(70, 302);
            particleTime.Size = new Size_(50, 20);
            particleTime.AutoScaleMode = AutoScaleMode.None;
            particleTime.Maximum = 2;
            particleTime.Minimum = 0;
            particleTime.DecimalPlaces = 3;
            particleTime.Controls[0].Visible = false;
            particleTime.ValueChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(particleTime);
            tempLabel = new Label();
            tempLabel.Location = new Point_(100, 305);
            tempLabel.Size = new Size_(40, 20);
            tempLabel.Text = "Num:";
            pages[3].Controls.Add(tempLabel);
            particleNumber = new NumericUpDown();
            particleNumber.Location = new Point_(140, 302);
            particleNumber.Size = new Size_(50, 20);
            particleNumber.Maximum = 2000;
            particleNumber.Minimum = 10;
            particleNumber.Controls[0].Visible = false;
            particleNumber.ValueChanged += UpdateEmitterInfo;
            pages[3].Controls.Add(particleNumber);
            pages[3].Enabled = false;
            #endregion
            //
            Panel divider = new Panel();
            divider.Location = new Point_(595, 0);
            divider.Size = new Size_(205, 500);
            divider.BackColor = System.Drawing.Color.Gray;
            divider.Name = "divider";
            //
            #region Animations
            Panel timePanel = new Panel();
            timePanel.BackColor = System.Drawing.Color.Gray;
            timePanel.Location = new Point_(0, 457);
            timePanel.Size = new Size_(595, 43);
            //
            for (int i = 1; i < 10; i++)
            {
                tempLabel = new Label ();
                tempLabel.Font = new System.Drawing.Font("Arial", 8, System.Drawing.FontStyle.Regular);
                tempLabel.Location = new Point_(i * 60-9, 1);
                tempLabel.Text = (i * 10).ToString();
                tempLabel.Size = new Size_(20, 13);
                timePanel.Controls.Add(tempLabel);
            }
            //
            animationPanel = new Panel();
            animationPanel.Size = new Size_(588, 24);
            animationPanel.Location = new Point_(3, 16);
            animationPanel.BackColor = System.Drawing.Color.LightGray;
            for (int i = 0; i < 98;i++ )
            {
                Button frame = new Button();
                frame.Size = new Size_(6, 24);
                frame.Location = new Point_(i*6, 0);
                frame.Name = i.ToString();
                animationPanel.Controls.Add(frame);
              //  frame.Click += TimeLineClick;
                frame.MouseUp += TimeLineClick;
                frame.BackColor = Color_.Gray;
                frame.FlatStyle = FlatStyle.Popup;
            }
            timePanel.Controls.Add(animationPanel);
            #endregion
            generalForm = (Form)Control.FromHandle(Window.Handle);
            dummyLabel = new Label();
            dummyLabel.Size = new Size_(0, 0);
            generalForm.Controls.Add(mainMenu);
            generalForm.Controls.Add(divider);
            generalForm.Controls.Add(timePanel);
            generalForm.Controls.Add(dummyLabel);
            divider.Controls.Add(objects);
            divider.Controls.Add(options);
            animationPanel.Enabled = false;
            //
            treeNodeContextMenu = new ContextMenuStrip();
            treeNodeContextMenu.Items.Add("Hiden");
            treeNodeContextMenu.Items[0].Click += ChangeHiden;
            objects.ContextMenuStrip = treeNodeContextMenu;
        }

        public void ChangeHiden(object sender, EventArgs e)
        {
            int i;
            if (int.TryParse(objects.SelectedNode.Name, out i))
            {
                ChangeHidenIn(i);
            }
            GenerateAnimation(tempAnimation);
        }

        void ChangeHidenIn(int i)
        {
            actions.Add(new ActionsSet(new ChangeBoolAction(tempModel.ChosenMesh, tempFrame, tempAnimation,
    tempModel.Animations[tempAnimation].Frames[tempFrame].Hiden[i], TypeOfBool.Hiden)));
            if (actions.Count > 200)
            {
                actions.RemoveAt(0);
            }
            else
            {
                tempAction++;
            }
            tempModel.Animations[tempAnimation].Frames[tempFrame].Hiden[i] =
                !tempModel.Animations[tempAnimation].Frames[tempFrame].Hiden[i];
            ChangeSelectedNodeText(i);
            actions[tempAction - 1].AddTempState(new ChangeBoolAction(tempModel.ChosenMesh, tempFrame, tempAnimation,
                tempModel.Animations[tempAnimation].Frames[tempFrame].Hiden[i], TypeOfBool.Hiden));
        }

        public void ChangeCameraX (object sender, EventArgs e)
        {
            camPosition.X = (float)xTextBoxCam.Value;
        }

        public void ChangeCameraY(object sender, EventArgs e)
        {
            camPosition.Y = (float)yTextBoxCam.Value;
        }

        public void ChangeCameraZoom(object sender, EventArgs e)
        {
            zoom = (float)zoomTextBoxCam.Value;
        }

        public void FrontButton(object sender, EventArgs e)
        {
            camPosition = new Vector2(-400, 250);
        }

        //////////////////
        public void TimeLineClick (object sender, MouseEventArgs e)
        {
            int masterKey = int.Parse(((Control)sender).Name);
            if (e.Button == MouseButtons.Left)
            {
                tempFrame = masterKey;
                SetTempMesh(tempModel.ChosenMesh);
                ChangeFrame();
            }
            if (e.Button == MouseButtons.Right)
            {
                tempModel.Animations[tempAnimation].Frames[masterKey].Key = !tempModel.Animations[tempAnimation].Frames[masterKey].Key;
                ChangeFrame();
            }
        }

        public void TimeLineDoubleClick (object sender, EventArgs e)
        {
            int masterKey = int.Parse(((Control)sender).Name);
            tempModel.Animations[tempAnimation].Frames[masterKey].Key = !tempModel.Animations[tempAnimation].Frames[masterKey].Key;
        }
        /// <summary>
        ///
        /// </summary>
        public void ChangeFrame()
        {
            if (tempModel.ChosenSystem >= 0)
            {
                shown.Checked = tempModel.Systems[tempModel.ChosenSystem].Hiden[tempAnimation][tempFrame];
            }
            if((int)tempFrameFloat!=tempFrame) tempFrameFloat = tempFrame;
            for (int i = 0; i < animationPanel.Controls.Count; i++)
            {
                if (i < tempModel.Animations[tempAnimation].MaxFrames)
                {
                    bool key = tempModel.Animations[tempAnimation].Frames[int.Parse(animationPanel.Controls[i].Name)].Key;
                    animationPanel.Controls[i].BackColor = key ? Color_.Blue : Color_.White;
                    if (tempFrame.ToString() == animationPanel.Controls[i].Name)
                    {
                        animationPanel.Controls[i].BackColor = key ? Color_.Purple : Color_.Yellow;
                    }
                }
            }
        }
        //////
        public void MaxAnimasChange (object sender, EventArgs e)
        {
            tempModel.MaxAnimation = (int)numOfAnimasNUD.Value;
            animaBox.Items.Clear();
            for(int i = 0; i<tempModel.MaxAnimation;i++)
            {
                animaBox.Items.Add((AnimaNames)i);
            }
            if (tempAnimation >= numOfAnimasNUD.Value)
            {
                animaBox.SelectedItem = animaBox.Items[0];
                TempAnimaChange(null, new EventArgs());
            }
        }

        public void TempAnimaChange(object sender, EventArgs e)
        {
            tempAnimation = animaBox.SelectedIndex;
            ChangeAnima();
            ChangeFrame();
        }

        void ChangeAnima()
        {
                SetTempMesh(tempModel.ChosenMesh);
                tempAnimaaLabel.Text = ((AnimaNames)tempAnimation).ToString();
                numOfFramesNUD.Value = tempModel.Animations[tempAnimation].MaxFrames;
                animaSpeedNUD.Value = (decimal)tempModel.Animations[tempAnimation].Speed;
                reverse.Checked = tempModel.Animations[tempAnimation].Reverse;
                if(tempModel.ChosenSystem>=0)
                {
                    shown.Checked = tempModel.Systems[tempModel.ChosenSystem].Hiden[tempAnimation][tempFrame];
                }
        }

        public void MaxFramesChanged(object sender, EventArgs e)
        {
            tempModel.Animations[tempAnimation].MaxFrames = (int)numOfFramesNUD.Value;
            if(tempFrame>=tempModel.Animations[tempAnimation].MaxFrames)
            {
                tempFrame=0;
            }
            for(int i = 0; i<animationPanel.Controls.Count;i++)
            {
                if(i<tempModel.Animations[tempAnimation].MaxFrames)
                {
                    bool key = tempModel.Animations[tempAnimation].Frames[i].Key;
                    if (i == tempFrame)
                    {
                        animationPanel.Controls[i].BackColor = key ? Color_.Purple : Color_.Yellow;
                    }
                    else
                    {
                        animationPanel.Controls[i].BackColor = key ? Color_.Blue : Color_.White;
                    }
                    animationPanel.Controls[i].Enabled = true;
                }
                else
                {
                    animationPanel.Controls[i].BackColor = Color_.Gray;
                    animationPanel.Controls[i].Enabled = false;
                }
            }
        }

        public void ReverseChanged (object sender, EventArgs e)
        {
            tempModel.Animations[tempAnimation].Reverse = reverse.Checked;
        }

        public void SpeedChanged(object sender, EventArgs e)
        {
            tempModel.Animations[tempAnimation].Speed = (float)animaSpeedNUD.Value;
        }

        public void PlayButton (object sender, EventArgs e)
        {
            GenerateAnimation(tempAnimation);
            playAnimation = true;
            tempFrameFloat = tempFrame;
        }

        public void StopButton(object sender, EventArgs e)
        {
            playAnimation = false;
        }

        public void CopyFirstFrame(object sender, EventArgs e)
        {
            FrameClass sampleFrame = tempModel.Animations[tempAnimation].Frames[0];
            for(int i = 0; i<tempModel.Animations.Length;i++)
            {
                if(i!=tempAnimation)
                {
                    FrameClass frame = tempModel.Animations[i].Frames[0];
                    for(int j = 0; j<frame.NodeCenters.Length;j++)
                    {
                        frame.NodeCenters[j] = sampleFrame.NodeCenters[j];
                        frame.TempTranslation[j] = sampleFrame.TempTranslation[j];
                        frame.TempScale[j] = sampleFrame.TempScale[j];
                        frame.TempRotation[j] = sampleFrame.TempRotation[j];
                    }
                }
            }
        }

        #region Herota
        public void ChangeTranslationX (object sender, EventArgs e)
        {
            StopButton(null, new EventArgs());
            if (nodeEdit)
            {
                tempModel.NodeCenters[tempModel.ChosenMesh].X = (float)xTextBox.Value;
            }
            else
            {
                tempModel.Animations[tempAnimation].Frames[tempFrame].TempTranslation[tempModel.ChosenMesh].X = (float)xTextBox.Value;
            }
        }

        public void ChangeTranslationY(object sender, EventArgs e)
        {
            StopButton(null, new EventArgs());
            if (nodeEdit)
            {
                tempModel.NodeCenters[tempModel.ChosenMesh].Y = (float)yTextBox.Value;
            }
            else
            {
                tempModel.Animations[tempAnimation].Frames[tempFrame].TempTranslation[tempModel.ChosenMesh].Y = (float)yTextBox.Value;
            }
        }

        public void ChangeRotation(object sender, EventArgs e)
        {
            StopButton(null, new EventArgs());
            tempModel.Animations[tempAnimation].Frames[tempFrame].TempRotation[tempModel.ChosenMesh] = (float)angleTextBox.Value;
        }

        public void ChangeScaleX(object sender, EventArgs e)
        {
            StopButton(null, new EventArgs());
            tempModel.Animations[tempAnimation].Frames[tempFrame].TempScale[tempModel.ChosenMesh].X = (float)SizeTextBox.Value;
            tempModel.Animations[tempAnimation].Frames[tempFrame].TempScale[tempModel.ChosenMesh].Y = (float)SizeTextBox.Value;
        }

        public void ChangeToDefault(object sender, EventArgs e)
        {
            StopButton(null, new EventArgs());
            if(nodeEdit)
            {
                actions.Add(new ActionsSet(new NodeMatrixAction(tempModel.ChosenMesh, new Vector2(
                    (float)xTextBox.Value, (float)yTextBox.Value))));
            }
            else
            {
                actions.Add(new ActionsSet(new FrameAllMatrixAction(tempModel.ChosenMesh, tempFrame, tempAnimation,
                    new Vector2((float)xTextBox.Value, (float)yTextBox.Value),
                    (float)angleTextBox.Value,
                    new Vector2((float)SizeTextBox.Value, (float)SizeTextBox.Value))));
            }
            if (actions.Count > 200)
            {
                actions.RemoveAt(0);
            }
            else
            {
                tempAction++;
            }
            xTextBox.Value = 0;
            yTextBox.Value = 0;
            if (!nodeEdit)
            {
                angleTextBox.Value = 0;
                SizeTextBox.Value = 1;
                //SizeTextBox.Value = 1;
            }
            SetTempMesh(tempModel.ChosenMesh);
            if (nodeEdit)
            {
                actions[tempAction - 1].AddTempState(new NodeMatrixAction(tempModel.ChosenMesh, new Vector2(0, 0)));
            }
            else
            {
                actions[tempAction - 1].AddTempState(new FrameAllMatrixAction(tempModel.ChosenMesh, tempFrame, tempAnimation,
                    new Vector2(0, 0), 0, new Vector2(1, 1)));
            }
        }
        #endregion
        public void XCheckerCheck (object sender, EventArgs e)
        {
            StopButton(null, new EventArgs());
        }

        public void YCheckerCheck(object sender, EventArgs e)
        {
            StopButton(null, new EventArgs());
        }

        public void NodeCheckerCheck(object sender, EventArgs e)
        {
            StopButton(null, new EventArgs());
            ChangeEditMode(((CheckBox)sender).Checked != nodeEdit);
        }

        public void GCheckerCheck(object sender, EventArgs e)
        {
            StopButton(null, new EventArgs());
            if (((RadioButton)sender).Checked)
            {
                XChoice.Checked = false;
                YChoice.Checked = false;
            }
        }

        public void ChangeSelectedNodeText(int number)
        {
            TreeNode node = FindNode(objects.Nodes[0], number);
            string[] names = node.Text.Split(new char[] { Char.ConvertFromUtf32(160)[0] });
            
            node.Text = names[0] +
               (!tempModel.Animations[tempAnimation].Frames[tempFrame].Hiden[number] ?
               Char.ConvertFromUtf32(160) + Char.ConvertFromUtf32(9676) : Char.ConvertFromUtf32(160) + Char.ConvertFromUtf32(9679));
        }

        TreeNode FindNode (TreeNode parent, int number)
        {
            foreach(TreeNode node in parent.Nodes)
            {
                if(number == int.Parse(node.Name))
                {
                    return node;
                }
                else
                {
                    TreeNode nodeN = FindNode(node, number);
                    if(nodeN!=null)
                    {
                        return nodeN;
                    }
                }
            }
            return null;
        }

        public void UndoButton (object sender, EventArgs e)
        {
            StopButton(null, new EventArgs());
            tempAction--;
            Action act = actions[tempAction].PreviousState;
            switch(act.ToString())
            {
                case "FrameAllMatrixAction":
                    FrameAllMatrixAction fmaAct = (FrameAllMatrixAction)act;
                    if(nodeEdit)
                    {
                        nodeChoice.Checked = false;
                    }
                    if(fmaAct.AnimaNum < tempModel.MaxAnimation)
                    {
                        tempAnimation = fmaAct.AnimaNum;
                        ChangeAnima();
                        if(fmaAct.FrameNum < tempModel.Animations[tempAnimation].MaxFrames)
                        {
                            tempFrame = fmaAct.FrameNum;
                            ChangeFrame();
                        }
                    }
                    //
                    tempModel.Animations[fmaAct.AnimaNum].Frames[fmaAct.FrameNum].TempTranslation[fmaAct.MeshNum].X = 
                        fmaAct.TransChange.X;
                    tempModel.Animations[fmaAct.AnimaNum].Frames[fmaAct.FrameNum].TempTranslation[fmaAct.MeshNum].Y =
                        fmaAct.TransChange.Y;
                    tempModel.Animations[fmaAct.AnimaNum].Frames[fmaAct.FrameNum].TempRotation[fmaAct.MeshNum] =
                        fmaAct.RotChange;
                    tempModel.Animations[fmaAct.AnimaNum].Frames[fmaAct.FrameNum].TempScale[fmaAct.MeshNum].X = 
                        fmaAct.ScaleChange.X;
                    tempModel.Animations[fmaAct.AnimaNum].Frames[fmaAct.FrameNum].TempScale[fmaAct.MeshNum].Y =
                        fmaAct.ScaleChange.Y;
                    SetTempMesh(fmaAct.MeshNum);
                    break;
                case "FrameMatrixAction":
                    FrameMatrixAction fmAct = (FrameMatrixAction)act;
                    if(nodeEdit)
                    {
                        nodeChoice.Checked = false;
                    }
                    if(fmAct.AnimaNum < tempModel.MaxAnimation)
                    {
                        tempAnimation = fmAct.AnimaNum;
                        ChangeAnima();
                        if(fmAct.FrameNum < tempModel.Animations[tempAnimation].MaxFrames)
                        {
                            tempFrame = fmAct.FrameNum;
                            ChangeFrame();
                        }
                    }
                    switch(fmAct.TypeChange)
                    {
                        case TypeOfOperation.Translation:
                            tempModel.Animations[fmAct.AnimaNum].Frames[fmAct.FrameNum].TempTranslation[fmAct.MeshNum].X = 
                                fmAct.TempChange.X;
                            tempModel.Animations[fmAct.AnimaNum].Frames[fmAct.FrameNum].TempTranslation[fmAct.MeshNum].Y =
                                fmAct.TempChange.Y;
                            break;
                        case TypeOfOperation.Rotation:
                            tempModel.Animations[fmAct.AnimaNum].Frames[fmAct.FrameNum].TempRotation[fmAct.MeshNum] = 
                                fmAct.TempChange.X;
                            break;
                        case TypeOfOperation.Scale:
                            tempModel.Animations[fmAct.AnimaNum].Frames[fmAct.FrameNum].TempScale[fmAct.MeshNum].X = 
                                fmAct.TempChange.X;
                            tempModel.Animations[fmAct.AnimaNum].Frames[fmAct.FrameNum].TempScale[fmAct.MeshNum].Y =
                                fmAct.TempChange.Y;
                            break;
                    }
                    SetTempMesh(fmAct.MeshNum);
                    break;
                case "NodeMatrixAction":
                    NodeMatrixAction nmAct = (NodeMatrixAction)act;
                    if (!nodeEdit)
                    {
                        nodeChoice.Checked = true;
                    }
                    tempModel.NodeCenters[nmAct.MeshNum].X = nmAct.TempChange.X;
                    tempModel.NodeCenters[nmAct.MeshNum].Y = nmAct.TempChange.Y;
                    SetTempMesh(nmAct.MeshNum);
                    break;
                case "ChangeBoolAction":
                    ChangeBoolAction cbAct = (ChangeBoolAction)act;
                    switch (cbAct.Type)
                    {
                        case TypeOfBool.Hiden:
                            tempModel.Animations[cbAct.AnimaNum].Frames[cbAct.FrameNum].Hiden[cbAct.MeshNum] = cbAct.Value;
                            if (cbAct.AnimaNum < tempModel.MaxAnimation)
                            {
                                tempAnimation = cbAct.AnimaNum;
                                ChangeAnima();
                                if (cbAct.FrameNum < tempModel.Animations[tempAnimation].MaxFrames)
                                {
                                    tempFrame = cbAct.FrameNum;
                                    ChangeFrame();
                                }
                            }
                            break;
                    }
                    SetTempMesh(cbAct.MeshNum);
                    ChangeSelectedNodeText(cbAct.MeshNum);
                    break;
            }
            for (int i = 0; i < tempModel.MaxAnimation; i++)
            {
                GenerateAnimation(i);
            }
        }

        public void RedoButton (object sender, EventArgs e)
        {
            StopButton(null, new EventArgs());
            Action act = actions[tempAction].TempState;
            switch (act.ToString())
            {
                case "FrameAllMatrixAction":
                    FrameAllMatrixAction fmaAct = (FrameAllMatrixAction)act;
                    if (nodeEdit)
                    {
                        nodeChoice.Checked = false;
                    }
                    if (fmaAct.AnimaNum < tempModel.MaxAnimation)
                    {
                        tempAnimation = fmaAct.AnimaNum;
                        ChangeAnima();
                        if (fmaAct.FrameNum < tempModel.Animations[tempAnimation].MaxFrames)
                        {
                            tempFrame = fmaAct.FrameNum;
                            ChangeFrame();
                        }
                    }
                    //
                    tempModel.Animations[fmaAct.AnimaNum].Frames[fmaAct.FrameNum].TempTranslation[fmaAct.MeshNum].X =
                        fmaAct.TransChange.X;
                    tempModel.Animations[fmaAct.AnimaNum].Frames[fmaAct.FrameNum].TempTranslation[fmaAct.MeshNum].Y =
                        fmaAct.TransChange.Y;
                    tempModel.Animations[fmaAct.AnimaNum].Frames[fmaAct.FrameNum].TempRotation[fmaAct.MeshNum] =
                        fmaAct.RotChange;
                    tempModel.Animations[fmaAct.AnimaNum].Frames[fmaAct.FrameNum].TempScale[fmaAct.MeshNum].X =
                        fmaAct.ScaleChange.X;
                    tempModel.Animations[fmaAct.AnimaNum].Frames[fmaAct.FrameNum].TempScale[fmaAct.MeshNum].Y =
                        fmaAct.ScaleChange.Y;
                    SetTempMesh(fmaAct.MeshNum);
                    break;
                case "FrameMatrixAction":
                    FrameMatrixAction fmAct = (FrameMatrixAction)act;
                    if (nodeEdit)
                    {
                        nodeChoice.Checked = false;
                    }
                    if (fmAct.AnimaNum < tempModel.MaxAnimation)
                    {
                        tempAnimation = fmAct.AnimaNum;
                        ChangeAnima();
                        if (fmAct.FrameNum < tempModel.Animations[tempAnimation].MaxFrames)
                        {
                            tempFrame = fmAct.FrameNum;
                            ChangeFrame();
                        }
                    }
                    switch (fmAct.TypeChange)
                    {
                        case TypeOfOperation.Translation:
                            tempModel.Animations[fmAct.AnimaNum].Frames[fmAct.FrameNum].TempTranslation[fmAct.MeshNum].X =
                                fmAct.TempChange.X;
                            tempModel.Animations[fmAct.AnimaNum].Frames[fmAct.FrameNum].TempTranslation[fmAct.MeshNum].Y =
                                fmAct.TempChange.Y;
                            break;
                        case TypeOfOperation.Rotation:
                            tempModel.Animations[fmAct.AnimaNum].Frames[fmAct.FrameNum].TempRotation[fmAct.MeshNum] =
                                fmAct.TempChange.X;
                            break;
                        case TypeOfOperation.Scale:
                            tempModel.Animations[fmAct.AnimaNum].Frames[fmAct.FrameNum].TempScale[fmAct.MeshNum].X =
                                fmAct.TempChange.X;
                            tempModel.Animations[fmAct.AnimaNum].Frames[fmAct.FrameNum].TempScale[fmAct.MeshNum].Y =
                                fmAct.TempChange.Y;
                            break;
                    }
                    SetTempMesh(fmAct.MeshNum);
                    break;
                case "NodeMatrixAction":
                    NodeMatrixAction nmAct = (NodeMatrixAction)act;
                    if (!nodeEdit)
                    {
                        nodeChoice.Checked = true;
                    }
                    tempModel.NodeCenters[nmAct.MeshNum].X = nmAct.TempChange.X;
                    tempModel.NodeCenters[nmAct.MeshNum].Y = nmAct.TempChange.Y;
                    SetTempMesh(nmAct.MeshNum);
                    break;
                case "ChangeBoolAction":
                    ChangeBoolAction cbAct = (ChangeBoolAction)act;
                    switch (cbAct.Type)
                    {
                        case TypeOfBool.Hiden:
                            tempModel.Animations[cbAct.AnimaNum].Frames[cbAct.FrameNum].Hiden[cbAct.MeshNum] = cbAct.Value;
                            if (cbAct.AnimaNum < tempModel.MaxAnimation)
                            {
                                tempAnimation = cbAct.AnimaNum;
                                ChangeAnima();
                                if (cbAct.FrameNum < tempModel.Animations[tempAnimation].MaxFrames)
                                {
                                    tempFrame = cbAct.FrameNum;
                                    ChangeFrame();
                                }
                            }
                            break;
                    }
                    SetTempMesh(cbAct.MeshNum);
                    ChangeSelectedNodeText(cbAct.MeshNum);
                    break;
            }
            tempAction++;
            for (int i = 0; i < tempModel.MaxAnimation; i++)
            {
                GenerateAnimation(i);
            }
        }

        void Exit (object sender, EventArgs e)
        {
            Exit();
        }

        void SaveAnimation (object sender, EventArgs e)
        {
            for (int i = 0; i < tempModel.MaxAnimation;i++ )
            {
                GenerateAnimation(i);
            }
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "TGTPI Animation (*.mrc)|*.mrc";
            DialogResult state = dialog.ShowDialog();
            if (state == DialogResult.OK)
            {
                SaveAnimation(dialog.FileName);
            }
        }

        void AddEmitterClick (object sender, EventArgs e)
        {
            tempModel.Systems.Add(new ParticleEmitter("none", ParticleEmitter.NormalRule, Vector2.Zero, 0,0,0,0,0,Vector3.Zero,0,0,0
                ,0,0,0,0,100,new bool[10][],Color.White, -1, false));
            for (int i = 0; i < 10;i++ )
            {
                tempModel.Systems[tempModel.Systems.Count - 1].Hiden[i] = new bool[99];
            }
            emitterView.Nodes.Add((tempModel.Systems.Count - 1).ToString(), "Emitter " + (tempModel.Systems.Count - 1).ToString());
        }

        void RemoveEmitterClick (object sender, EventArgs e)
        {
            if(emitterView.SelectedNode!=null)
            {
                tempModel.ChosenSystem = -1;
                if(int.Parse(emitterView.SelectedNode.Name) == tempModel.Systems.Count-1)
                {
                    tempModel.Systems.RemoveAt(tempModel.Systems.Count - 1);
                    emitterView.Nodes.Remove(emitterView.SelectedNode);
                }
                else
                {
                    tempModel.Systems[tempModel.Systems.Count - 1] =
                        new ParticleEmitter("none", ParticleEmitter.NormalRule, Vector2.Zero, 0, 0, 0, 0, 0, Vector3.Zero, 0, 0, 0,
                        0, 0, 0, 0, 100, new bool[10][], Color.White, -1,false);
                    for (int i = 0; i < 10; i++)
                    {
                        tempModel.Systems[tempModel.Systems.Count - 1].Hiden[i] = new bool[99];
                    }
                }
            }
        }

        void LoadAnimation (object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "TGTPI Animation (*.mrc)|*.mrc";
            DialogResult state = dialog.ShowDialog();
            if (state == DialogResult.OK)
            {
                LoadAnimation(dialog.FileName);
            }
        }

        bool noChange;
        void ClickOnTheEmitter( object sender, TreeNodeMouseClickEventArgs e)
        {
            noChange = true;
            tempModel.ChosenSystem = int.Parse(e.Node.Name);
            nodeEdit = true;
            nodeChoice.Checked = true;
            SetTempMesh(-1);
            particleTime.Value = (decimal)tempModel.Systems[tempModel.ChosenSystem].LifeTimeStart;
            particleNumber.Value = tempModel.Systems[tempModel.ChosenSystem].NumberPerSecond;
            posX.Value = (decimal)tempModel.Systems[tempModel.ChosenSystem].PositionStart.X;
            posY.Value = (decimal)tempModel.Systems[tempModel.ChosenSystem].PositionStart.Y;
            spriteName.Text = tempModel.Systems[tempModel.ChosenSystem].TextureName;
            shiftX.Value = (decimal)tempModel.Systems[tempModel.ChosenSystem].PositionRange.X;
            shiftY.Value = (decimal)tempModel.Systems[tempModel.ChosenSystem].PositionRange.Y;
            shiftZ.Value = (decimal)tempModel.Systems[tempModel.ChosenSystem].PositionRange.Z;
            velocityStart.Value = (decimal)tempModel.Systems[tempModel.ChosenSystem].VelocityStart;
            sizeStart.Value = (decimal)tempModel.Systems[tempModel.ChosenSystem].SizeStart;
            angleStart.Value = (decimal)tempModel.Systems[tempModel.ChosenSystem].AngleStart;
            alphaStart.Value = (decimal)tempModel.Systems[tempModel.ChosenSystem].AlphaStart;
            velocityRange.Value = (decimal)tempModel.Systems[tempModel.ChosenSystem].VelocityRange;
            sizeRange.Value = (decimal)tempModel.Systems[tempModel.ChosenSystem].SizeRange;
            angleRange.Value = (decimal)tempModel.Systems[tempModel.ChosenSystem].AngleRange;
            velocitySpeed.Value = (decimal)tempModel.Systems[tempModel.ChosenSystem].VelocitySpeed;
            sizeSpeed.Value = (decimal)tempModel.Systems[tempModel.ChosenSystem].SizeSpeed;
            angleSpeed.Value = (decimal)tempModel.Systems[tempModel.ChosenSystem].AngleSpeed;
            alphaSpeed.Value = (decimal)tempModel.Systems[tempModel.ChosenSystem].AlphaSpeed;
            colorR.Value = (decimal)tempModel.Systems[tempModel.ChosenSystem].ColorStart.R;
            colorG.Value = (decimal)tempModel.Systems[tempModel.ChosenSystem].ColorStart.G;
            colorB.Value = (decimal)tempModel.Systems[tempModel.ChosenSystem].ColorStart.B;
            shown.Checked = tempModel.Systems[tempModel.ChosenSystem].Hiden[tempAnimation][tempFrame];
            colorisationEmitter.Checked = tempModel.Systems[tempModel.ChosenSystem].Colorisation;
            parentMesh.SelectedIndex = tempModel.Systems[tempModel.ChosenSystem].AttachedMesh + 1;
            noChange = false;
        }

        void UpdateEmitterInfo (object sender, EventArgs e)
        {
            if((tempModel.ChosenSystem>=0 && !dummyLabel.Focused) && !noChange)
            {
                tempModel.Systems[tempModel.ChosenSystem].LifeTimeStart = (float)particleTime.Value;
                tempModel.Systems[tempModel.ChosenSystem].NumberPerSecond = (int)particleNumber.Value;
                tempModel.Systems[tempModel.ChosenSystem].PositionStart = 
                    new Vector2((float)posX.Value,(float)posY.Value);
                tempModel.Systems[tempModel.ChosenSystem].TextureName = spriteName.Text;
                tempModel.Systems[tempModel.ChosenSystem].Hiden[tempAnimation][tempFrame] = shown.Checked;
                tempModel.Systems[tempModel.ChosenSystem].PositionRange = new Vector3((float)shiftX.Value, 
                    (float)shiftY.Value, (float)shiftZ.Value);
                tempModel.Systems[tempModel.ChosenSystem].VelocityStart = (float)velocityStart.Value;
                tempModel.Systems[tempModel.ChosenSystem].SizeStart = (float)sizeStart.Value;
                tempModel.Systems[tempModel.ChosenSystem].AngleStart = (float)angleStart.Value;
                tempModel.Systems[tempModel.ChosenSystem].AlphaStart = (float)alphaStart.Value;
                tempModel.Systems[tempModel.ChosenSystem].VelocityRange = (float)velocityRange.Value;
                tempModel.Systems[tempModel.ChosenSystem].SizeRange = (float)sizeRange.Value;
                tempModel.Systems[tempModel.ChosenSystem].AngleRange = (float)angleRange.Value;
                tempModel.Systems[tempModel.ChosenSystem].VelocitySpeed = (float)velocitySpeed.Value;
                tempModel.Systems[tempModel.ChosenSystem].SizeSpeed = (float)sizeSpeed.Value;
                tempModel.Systems[tempModel.ChosenSystem].AngleSpeed = (float)angleSpeed.Value;
                tempModel.Systems[tempModel.ChosenSystem].AlphaSpeed = (float)alphaSpeed.Value;
                tempModel.Systems[tempModel.ChosenSystem].ColorStart = new Color((byte)colorR.Value, (byte)colorG.Value, (byte)colorB.Value);
                tempModel.Systems[tempModel.ChosenSystem].AttachedMesh = parentMesh.SelectedIndex - 1;
                tempModel.Systems[tempModel.ChosenSystem].Colorisation = colorisationEmitter.Checked;
            }
        }
        void ChangeShown(object sender, EventArgs e)
        {
            if(tempModel.ChosenSystem>=0)
            {
                tempModel.Systems[tempModel.ChosenSystem].Hiden[tempAnimation][tempFrame] = shown.Checked;
            }
        }

        void SideChanged (object sender, EventArgs e)
        {
            depthChoice.Value = backSide.Checked ?
                tempModel.BackDepth[tempModel.ChosenMesh] : tempModel.Depth[tempModel.ChosenMesh];
        }

        void ColorisationChanged (object sender, EventArgs e)
        {
            tempModel.Colorisation[tempModel.ChosenMesh] = colorisationChoice.Checked;
        }

        void RotationImpactChanged (object sender, EventArgs e)
        {
            tempModel.RotationImpact[tempModel.ChosenMesh] = rotationImpactChoice.Checked;
        }

        void HidenChanged(object sender, EventArgs e)
        {
            tempModel.Animations[tempAnimation].Frames[tempFrame].Hiden[tempModel.ChosenMesh] = hidenChoice.Checked;
        }

        void ChangeTempDepth(object sender, EventArgs e)
        {
            if (backSide.Checked)
            {
                tempModel.BackDepth[tempModel.ChosenMesh] = (int)depthChoice.Value;
            }
            else
            {
                tempModel.Depth[tempModel.ChosenMesh] = (int)depthChoice.Value;
            }
        }
    }
}
