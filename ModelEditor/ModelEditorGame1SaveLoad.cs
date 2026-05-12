using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TGTPI;

namespace ModelEditor
{
    partial class ModelEditorGame1 : Game
    {
        string GetParticlesInfo ()
        {
            return "";
        }

        public void SaveAnimation (string path)
        {
            string centersConfig;
            string nodesConfig;
            string colorisationConfig;
            string depthConfig;
            string rotationConfig;
            string[] animationsConfig = new string[tempModel.MaxAnimation];
            string[][,] animations = new string[tempModel.MaxAnimation][,];

            //NodesConfig
            nodesConfig = "";
            for(int i = 0; i<tempModel.Nodes.Length;i++)
            {
                nodesConfig += tempModel.TextureNames[i] + "*" + tempModel.Nodes[i].NumberOfTexture.ToString() + "*" +
                    (tempModel.Nodes[i].Parent == null ? "-1" : tempModel.Nodes[i].Parent.NumberOfTexture.ToString())
                     + (i == tempModel.Nodes.Length - 1 ? "" : ";");
               
            }
            //CentersConfig
            centersConfig = "";
            for(int i = 0; i<tempModel.NodeCenters.Length;i++)
            {
                string tempCenter = tempModel.NodeCenters[i].X+"*"+tempModel.NodeCenters[i].Y;
                centersConfig += tempCenter + ((i < tempModel.NodeCenters.Length - 1) ? ";" : "");
            }
            //ColorisationConfig
            colorisationConfig = "";
            for(int i = 0; i<tempModel.Colorisation.Length;i++)
            {
                colorisationConfig += (tempModel.Colorisation[i]?"1":"0") + ((i < tempModel.Colorisation.Length - 1) ? ";" : "");
            }
            //DepthsConfig
            depthConfig = "";
            for(int i = 0; i<tempModel.Depth.Length;i++)
            {
                string tempDepths = tempModel.Depth[i] + "*" + tempModel.BackDepth[i];
                depthConfig += tempDepths + ((i < tempModel.NodeCenters.Length - 1) ? ";" : "");
            }
            //RotationConfig
            rotationConfig = "";
            for (int i = 0; i < tempModel.RotationImpact.Length; i++)
            {
                rotationConfig += (tempModel.RotationImpact[i] ? "1" : "0") + ((i < tempModel.RotationImpact.Length - 1) ? ";" : "");
            }
            //AnimationsConfig
            for (int i = 0; i < tempModel.MaxAnimation; i++)
            {
                animationsConfig[i] = tempModel.Animations[i].Speed.ToString() + "*" +
                    (tempModel.Animations[i].Reverse ? "1" : "0");
                animations[i] = new string[tempModel.Animations[i].MaxFrames, tempModel.NodeCenters.Length];
                for (int n = 0; n < tempModel.Animations[i].MaxFrames; n++)
                {
                    for (int m = 0; m < tempModel.NodeCenters.Length; m++)
                    {
                        animations[i][n, m] = (tempModel.Animations[i].Frames[n].Hiden[m] ? "1" : "0") + "*" +
                            tempModel.Animations[i].Frames[n].TempTranslation[m].X.ToString() + "*" +
                            tempModel.Animations[i].Frames[n].TempTranslation[m].Y.ToString() + "*" +
                            tempModel.Animations[i].Frames[n].TempRotation[m].ToString() + "*" +
                            tempModel.Animations[i].Frames[n].TempScale[m].X.ToString();
                    }
                }
            }
            string megaString = "";
            megaString += "Info\n" + nodesConfig + "\n" + centersConfig + "\n" + colorisationConfig + "\n" + depthConfig + "\n" + rotationConfig + "\n";
            megaString += "Animations\n";
            for (int i = 0; i < tempModel.MaxAnimation; i++)
            {
                megaString += (i != 0 ? "\n" : "") + animationsConfig[i] + "@";
                for (int n = 0; n < tempModel.Animations[i].MaxFrames; n++)
                {
                    if (n != 0) megaString += ";";
                    megaString += tempModel.Animations[i].Frames[n].Key ? "1" : "0";
                    for (int m = 0; m < tempModel.NodeCenters.Length; m++)
                    {
                        megaString += ":" + animations[i][n, m];
                    }
                }
            }
            if (tempModel.Nodes.Length == 0) megaString = "";
            if(tempModel.Systems.Count>0)
            {
                megaString += "#";
                string[] emittersInfo = new string[tempModel.Systems.Count];
                for(int i = 0; i<tempModel.Systems.Count;i++)
                {
                    emittersInfo[i] = "";
                    ParticleEmitter emitter = tempModel.Systems[i];
                    emittersInfo[i] += (emitter.Colorisation ? "1" : "0") + ";";
                    emittersInfo[i] += emitter.AttachedMesh.ToString() + ";";
                    emittersInfo[i] += emitter.ColorStart.R + ";" + emitter.ColorStart.G + ";" + emitter.ColorStart.B + ";";
                    emittersInfo[i] += emitter.NumberPerSecond.ToString() + ";";
                    emittersInfo[i] += emitter.PositionStart.X + ";" + emitter.PositionStart.Y + ";";
                    emittersInfo[i] += emitter.PositionRange.X + ";" + emitter.PositionRange.Y + ";" + emitter.PositionRange.Z + ";";
                    emittersInfo[i] += emitter.TextureName + ";";
                    emittersInfo[i] += emitter.VelocityStart.ToString() + ";";
                    emittersInfo[i] += (emitter.SizeStart/3).ToString() + ";";
                    emittersInfo[i] += emitter.AlphaStart.ToString() + ";";
                    emittersInfo[i] += emitter.LifeTimeStart.ToString() + ";";
                    emittersInfo[i] += emitter.AngleStart.ToString() + ";";
                    emittersInfo[i] += emitter.VelocityRange.ToString() + ";";
                    emittersInfo[i] += (emitter.SizeRange/3).ToString() + ";";
                    emittersInfo[i] += emitter.AngleRange.ToString() + ";";
                    emittersInfo[i] += emitter.VelocitySpeed.ToString() + ";";
                    emittersInfo[i] += emitter.AngleSpeed.ToString() + ";";
                    emittersInfo[i] += (emitter.SizeSpeed/3).ToString() + ";";
                    emittersInfo[i] += emitter.AlphaSpeed.ToString()+";";
                    for(int x = 0; x<emitter.Hiden.Length;x++)
                    {
                        string massStr = "";
                        for(int y =0; y<emitter.Hiden[x].Length;y++)
                        {
                            massStr += (emitter.Hiden[x][y]?"1":"0") + (y<emitter.Hiden[x].Length-1?":":"");
                        }
                        emittersInfo[i] += massStr + (x < emitter.Hiden.Length - 1 ? ";" : "");
                    }
                    megaString += emittersInfo[i] + (i!=tempModel.Systems.Count-1?"\n":"");
                }
            }
            byte[] bytes = Encoding.UTF8.GetBytes(megaString);
            File.WriteAllBytes(path, bytes);
            Magic.Act(path, bytes);
        }

        public void LoadAnimation(string path)
        {
            byte[] bytes = Magic.Restore(path);
            string megaMegaString = Encoding.UTF8.GetString(bytes);
            string[] mmS = megaMegaString.Split(new char[] { '#' });
            string megaString = mmS[0];
            emitterView.Nodes.Clear();
            tempModel.Systems.Clear();
            if(mmS.Length>1)
            {
                string emittersString = mmS[1];
                string[] emitters = emittersString.Split(new char[] { '\n' });
                tempModel.Systems.Clear();
                for (int i = 0; i < emitters.Length; i++)
                {
                    string[] emitterProps = emitters[i].Split(new char[] { ';' });
                    bool colorisation = emitterProps[0] == "1";
                    int attachedMesh = int.Parse(emitterProps[1]);
                    Color colorStart = new Color(byte.Parse(emitterProps[2]), byte.Parse(emitterProps[3]), byte.Parse(emitterProps[4]));
                    int numPerSecond = int.Parse(emitterProps[5]);
                    Vector2 positionStart = new Vector2(float.Parse(emitterProps[6]),
                        float.Parse(emitterProps[7]));
                    Vector3 positionRange = new Vector3(float.Parse(emitterProps[8]), float.Parse(emitterProps[9]), float.Parse(emitterProps[10]));
                    string textureName = emitterProps[11];
                    float velocityStart = float.Parse(emitterProps[12]);
                    float sizeStart = float.Parse(emitterProps[13]);
                    float alphaStart = float.Parse(emitterProps[14]);
                    float lifeTimeStart = float.Parse(emitterProps[15]);
                    float angleStart = float.Parse(emitterProps[16]);
                    float velocityRange = float.Parse(emitterProps[17]);
                    float sizeRange = float.Parse(emitterProps[18]);
                    float angleRange = float.Parse(emitterProps[19]);
                    float velocitySpeed = float.Parse(emitterProps[20]);
                    float angleSpeed = float.Parse(emitterProps[21]);
                    float sizeSpeed = float.Parse(emitterProps[22]);
                    float alphaSpeed = float.Parse(emitterProps[23]);
                    bool[][] hiden;
                    if (objects == null)
                    {
                        hiden = new bool[1][];
                        hiden[0] = new bool[1];
                    }
                    else
                    {
                        hiden = new bool[tempModel.Animations.Length][];
                        for (int j = 0; j < hiden.Length; j++)
                        {
                            hiden[j] = new bool[tempModel.Animations[j].Frames.Length];
                        }
                        if(emitterProps.Length>24)
                        {
                            for(int x = 0; x<tempModel.Animations.Length;x++)
                            {
                                string[] animas = emitterProps[x+24].Split(new char[]{':'});
                                for (int y = 0; y < tempModel.Animations[x].Frames.Length;y++ )
                                {
                                    hiden[x][y] = animas[y]=="1";
                                }
                            }
                        }
                    }
                    tempModel.Systems.Add( new ParticleEmitter(textureName, ParticleEmitter.NormalRule, positionStart, velocityStart,
                        sizeStart * 3f, alphaStart, lifeTimeStart, angleStart, positionRange, velocityRange, sizeRange * 3f, angleRange, velocitySpeed,
                        angleSpeed, sizeSpeed * 3f, alphaSpeed, numPerSecond, hiden, colorStart, attachedMesh, colorisation));
                    emitterView.Nodes.Add((tempModel.Systems.Count - 1).ToString(), "Emitter " + (tempModel.Systems.Count - 1).ToString());
                }
            }
            string[] subStrings = megaString.Split(new char[] { '\n' });
            string[] nodesConfig = subStrings[1].Split(new char[]{';'});
            string[] centersConfig = subStrings[2].Split(new char[]{';'});
            string[] colorisationConfig = subStrings[3].Split(new char[]{';'});
            string[] depthConfig = subStrings[4].Split(new char[] { ';' });
            string[] rotationConfig = subStrings[5].Split(new char[] { ';' });
            for (int i = 0; i < nodesConfig.Length; i++)
            {
                string[] strNodes = nodesConfig[i].Split(new char[] { '*' });
                int tempMesh = int.Parse(strNodes[1]);
                int parentMesh = int.Parse(strNodes[2]);
                TreeNode tempNode = FindNode(objects.Nodes[0], tempMesh);
                TreeNode parentNode = parentMesh >= 0 ? FindNode(objects.Nodes[0], parentMesh) : objects.Nodes[0];
                tempNode.Parent.Nodes.Remove(tempNode);
                parentNode.Nodes.Add(tempNode);
                string[] centers = centersConfig[i].Split(new char[] { '*' });
                tempModel.NodeCenters[i].X = float.Parse(centers[0]);
                tempModel.NodeCenters[i].Y = float.Parse(centers[1]);
                tempModel.Colorisation[i] = colorisationConfig[i] != "0";
                string[] depths = depthConfig[i].Split(new char[] { '*' });
                tempModel.Depth[i] = int.Parse(depths[0]);
                tempModel.BackDepth[i] = int.Parse(depths[1]);
                tempModel.RotationImpact[i] = rotationConfig[i] != "0";
            }
            numOfAnimasNUD.Value = subStrings.Length -7;
            for(int i = 7; i<subStrings.Length;i++)
            {
                string[] massives = subStrings[i].Split(new char[] { '@' });
                string[] animaInfo = massives[0].Split(new char[] { '*' });
                tempModel.Animations[i - 7].Speed = float.Parse(animaInfo[0]);
                tempModel.Animations[i - 7].Reverse = animaInfo[1] != "0";
                string[] frames = massives[1].Split(new char[] { ';' });
                tempModel.Animations[i - 7].MaxFrames = frames.Length;
                for(int f = 0; f<frames.Length; f++)
                {
                    string[] objectsNorm = frames[f].Split(new char[] { ':' });
                    tempModel.Animations[i - 7].Frames[f].Key = objectsNorm[0] != "0";
                    for(int o = 0; o<objectsNorm.Length-1;o++)
                    {
                        string[] coords = objectsNorm[o+1].Split(new char[] { '*' });
                        tempModel.Animations[i - 7].Frames[f].Hiden[o] = coords[0] != "0";
                        tempModel.Animations[i - 7].Frames[f].TempTranslation[o].X = float.Parse(coords[1]);
                        tempModel.Animations[i - 7].Frames[f].TempTranslation[o].Y = float.Parse(coords[2]);
                        tempModel.Animations[i - 7].Frames[f].TempRotation[o] = float.Parse(coords[3]);
                        tempModel.Animations[i - 7].Frames[f].TempScale[o].X = float.Parse(coords[4]);
                        tempModel.Animations[i - 7].Frames[f].TempScale[o].Y = float.Parse(coords[4]);
                    }
                }
            }
            tempModel.SynchronizeNodesWithTree(objects.Nodes[0]);
            SetTempMesh(tempModel.ChosenMesh);
            ChangeAnima();
            ChangeFrame();
        }
    }
}
