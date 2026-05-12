using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ModelEditor
{
    class RedactModel
    {
        bool[] colorisation;
        bool[] rotationImpact;
        int[] depth;
        int[] backDepth;
        Texture2D[] textures;
        string[] textureNames;
        AnimationClass[] animations;
        TextureTreeNode[] nodes;
        Vector2[] nodeCenters;
        int chosenMesh;
        int maxAnimation;
        //
        List<ParticleEmitter> systems = new List<ParticleEmitter>();
        int chosenSystem = -1;

        public bool[] Colorisation { get { return colorisation; } set { colorisation = value; } }
        public int[] Depth { get { return depth; } set { depth = value; } }
        public int[] BackDepth { get { return backDepth; } set { backDepth = value; } }
        public bool[] RotationImpact { get { return rotationImpact; } set { rotationImpact = value; } }
        public int ChosenSystem { get { return chosenSystem; }
            set
            {
                chosenSystem = value < -1 ? -1 : value >= systems.Count ? systems.Count - 1 : value;
                if(chosenSystem>=0) chosenMesh = -1;
            }
        }
        public string[] TextureNames { get { return textureNames; } }
        public Texture2D[] Textures { get { return textures; }}
        public List<ParticleEmitter> Systems { get { return systems; } }
        public Vector2[] NodeCenters { get { return nodeCenters; } }
        public TextureTreeNode[] Nodes { get { return nodes; } }
        public int MaxAnimation { get { return maxAnimation; } set { maxAnimation = value; } }
        public AnimationClass[] Animations { get { return animations; } }
        public int ChosenMesh { get { return chosenMesh; } 
            set { 
                chosenMesh = value < -1 ? -1 : value >= Nodes.Length ? Nodes.Length - 1 : value;
                if(chosenMesh>=0) chosenSystem = -1;
            } }

        public RedactModel (Texture2D[] textures)
        {
            maxAnimation = 4;
            chosenMesh = -1;
            this.textures = textures;
            this.textureNames = new string[textures.Length];
            nodes = new TextureTreeNode[textures.Length];
            nodeCenters = new Vector2[textures.Length];
            rotationImpact = new bool[textures.Length];
            depth = new int[textures.Length];
            backDepth = new int[textures.Length];
            colorisation = new bool[textures.Length];
            for(int i =0;i<nodeCenters.Length;i++)
            {
                textureNames[i] = textures[i].Name.Substring(0,textures[i].Name.Length-4);
                nodeCenters[i] = new Vector2(0, 0);
            }
            animations = new AnimationClass[10];
            for(int i = 0; i<animations.Length;i++)
            {
                animations[i] = new AnimationClass(i,textures.Length,nodes, nodeCenters);
            }
        }
        
        public void LoadAnimation (string animas)
        {

        }

        public void SynchronizeNodesWithTree (TreeNode treeNode)
        {
            foreach(TreeNode node in treeNode.Nodes)
            {
                nodes[int.Parse(node.Name)] =
                    new TextureTreeNode(int.Parse(node.Name), treeNode.Name=="root"?null:nodes[int.Parse(treeNode.Name)]);
                SynchronizeNodesWithTree(node);
            }
        }
    }
}
