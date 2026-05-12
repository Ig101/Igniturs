using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelEditor
{
    public enum AnimaNames { Stand, StandCd, Move, MoveCd, Attack, Skill1, Skill2, Skill3, Skill4, Skill5};
    struct AnimationClass
    {
        FrameClass[] frames;
        int maxFrames;
        int number;
        float speed;
        bool reverse;

        public bool Reverse { get { return reverse; } set { reverse = value; } }
        public float Speed { get { return speed; } set { speed = value; } }
        public int MaxFrames { get { return maxFrames; } set { maxFrames = value; } }
        public FrameClass[] Frames { get { return frames; } }
        public int Number { get { return number; } }

        public AnimationClass(int number, int numOfObjects, TextureTreeNode[] nodes, Vector2[] nodeCenters)
        {
            this.reverse = false;
            this.speed = 1;
            this.number = number;
            this.frames = new FrameClass[98];
            for (int i = 0; i < 98;i++ )
            {
                frames[i] = new FrameClass(i, numOfObjects, nodes, nodeCenters);
            }
            this.maxFrames = 1;
        }
    }

    class TextureTreeNode
    {
        TextureTreeNode parent;
        List<TextureTreeNode> children = new List<TextureTreeNode>();
        int numberOfTexture;

        public TextureTreeNode Parent { get { return parent; } }
        public List<TextureTreeNode> Children { get { return children; } }
        public int NumberOfTexture { get { return numberOfTexture; } }

        public TextureTreeNode (int num, TextureTreeNode parent)
        {
            this.numberOfTexture = num;
            this.parent = parent;
            if(parent!=null)
                parent.Children.Add(this);
        }
    }

    struct TempPosition
    {
        Vector2 position;
        float rotation;
        float size;

        public Vector2 Position { get { return position; } }
        public float Rotation { get { return rotation; } }
        public float Size { get { return size; } }

        public TempPosition (Vector2 pos, float rot, float size)
        {
            this.position = pos;
            this.rotation = rot;
            this.size = size;
        }
    }

    class FrameClass
    {
        int number;
        bool key;
        TextureTreeNode[] nodes;
        bool[] hiden;
        Vector2[] tempTranslation;
        float[] tempRotation;
        Vector2[] tempScale;
        Vector2[] nodeCenters;
        public Vector2[] NodeCenters { get { return nodeCenters; } }
        public bool[] Hiden { get { return hiden; } }
        public Vector2[] TempTranslation { get { return tempTranslation; } }
        public float[] TempRotation { get { return tempRotation; } }
        public Vector2[] TempScale { get { return tempScale; } }
        public int Number{get{return number;}}
        public bool Key { get { return key; } set { key = value||number==0; } }
        public TempPosition[] Transformations { get { 
            TempPosition[] matrixs = new TempPosition[tempTranslation.Length];
            for (int i = 0; i < matrixs.Length;i++ )
            {
                matrixs[i] = new TempPosition(GetTempPosition(i), GetTempRotation(i), GetTempScale(i));
                //matrixs[i] = GetTranslationMatrix(i);
            }
            return matrixs;
        } }

        public FrameClass(int num, int numOfObjects, TextureTreeNode[] nodes, Vector2[] nodeCenters)
        {
            this.nodes = nodes;
            this.number = num;
            this.key = num==0;
            this.tempTranslation = new Vector2[numOfObjects];
            this.tempRotation = new float[numOfObjects];
            this.tempScale = new Vector2[numOfObjects];
            this.hiden = new bool[numOfObjects];
            this.nodeCenters = nodeCenters;
            for (int i = 0; i < numOfObjects;i++ )
            {
                tempTranslation[i] = new Vector2(0, 0);
                tempRotation[i] = 0;
                TempScale[i] = new Vector2(1, 1);
                hiden[i] = true;
            }
        }

        Vector2 GetTempPosition (int meshNum)
        {
            Vector2 pos = new Vector2(0,0);
            Matrix matrix = GetTranslationMatrix(meshNum);
            Vector2 nextPosition = Vector2.Transform(pos, matrix);
            return nextPosition;
        }

        float GetTempRotation (int meshNum)
        {
            Matrix matrix = GetTranslationMatrix(meshNum);
            Vector2 translation = Vector2.Transform(Vector2.Zero, matrix);
            Vector2 resultVector = Vector2.Transform(new Vector2(1, 0), matrix) - translation;
            return (float)Math.Atan2(resultVector.Y, resultVector.X);
        }

        float GetTempScale (int meshNum)
        {
            Matrix matrix = GetTranslationMatrix(meshNum);
            Vector2 translation = Vector2.Transform(Vector2.Zero, matrix);
            Vector2 resultVector = Vector2.Transform(new Vector2(1, 0), matrix) - translation;
            return (float)Math.Sqrt(resultVector.X*resultVector.X + resultVector.Y*resultVector.Y);
        }

        public Matrix GetTranslationMatrix (int meshNum)
        {
            Matrix returnedMatrix = Matrix.CreateTranslation(-nodeCenters[meshNum].X, -nodeCenters[meshNum].Y,0) *
                    Matrix.CreateScale(tempScale[meshNum].X,tempScale[meshNum].Y,0) *
                    Matrix.CreateRotationZ(tempRotation[meshNum]) *
                    Matrix.CreateTranslation(nodeCenters[meshNum].X,nodeCenters[meshNum].Y,0) *
                    Matrix.CreateTranslation(tempTranslation[meshNum].X,tempTranslation[meshNum].Y,0);
            if (nodes[meshNum].Parent != null)
            {
                return returnedMatrix*GetTranslationMatrix(nodes[meshNum].Parent.NumberOfTexture);
            }
            else
            {
                return returnedMatrix;
            }
        }

        public void SetTempRotation(int chosenMesh, float value)
        {
            while (value < -MathHelper.Pi)
            {
                value += MathHelper.TwoPi;
            }
            while (value > MathHelper.Pi)
            {
                value -= MathHelper.TwoPi;
            }
            tempRotation[chosenMesh] = value;
        }
    }

}
