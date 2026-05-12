using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelEditor
{
    class ActionsSet
    {
        Action previousState;
        Action tempState;

        public Action PreviousState { get { return previousState; } }
        public Action TempState { get { return tempState; } }

        public ActionsSet (Action prevAction)
        {
            this.previousState = prevAction;
            this.tempState = null;
        }

        public void AddTempState (Action tempAction)
        {
            this.tempState = tempAction;
        }
    }

    enum TypeOfOperation { Translation, Rotation, Scale};
    class FrameMatrixAction : Action
    {
        int animaNum;
        int frameNum;
        int meshNum;
        Vector2 tempChange;
        TypeOfOperation typeChange;

        public int FrameNum { get { return frameNum; } }
        public int AnimaNum { get { return animaNum; } }
        public TypeOfOperation TypeChange { get { return typeChange; } }
        public Vector2 TempChange { get { return tempChange; } }
        public int MeshNum { get { return meshNum; } }

        public FrameMatrixAction(int mesh, int frameNum, int animaNum, Vector2 tempChange, TypeOfOperation typeChange)
        {
            this.frameNum = frameNum;
            this.animaNum = animaNum;
            this.typeChange = typeChange;
            this.meshNum = mesh;
            this.tempChange = tempChange;
        }

        public override string ToString()
        {
            return "FrameMatrixAction";
        }
    }

    class NodeMatrixAction : Action
    {
        int meshNum;
        Vector2 tempChange;

        public Vector2 TempChange { get { return tempChange; } }
        public int MeshNum { get { return meshNum; } }

        public NodeMatrixAction(int mesh, Vector2 tempChange)
        {
            this.meshNum = mesh;
            this.tempChange = tempChange;
        }

        public override string ToString()
        {
            return "NodeMatrixAction";
        }
    }

    enum TypeOfBool { Hiden };
    class ChangeBoolAction: Action
    {
        int meshNum;
        int frameNum;
        int animaNum;
        bool value;
        TypeOfBool type;

        public bool Value { get { return value; } }
        public TypeOfBool Type { get { return type; } }
        public int MeshNum { get { return meshNum; }}
        public int FrameNum { get { return frameNum; }}
        public int AnimaNum { get { return animaNum; }}

        public ChangeBoolAction (int mesh, int frame, int anima, bool value, TypeOfBool type)
        {
            this.meshNum = mesh;
            this.frameNum = frame;
            this.animaNum = anima;
            this.value = value;
            this.type = type;
        }

        public override string ToString()
        {
            return "ChangeBoolAction";
        }
    }

    class FrameAllMatrixAction : Action
    {
        int animaNum;
        int frameNum;
        int meshNum;
        Vector2 scaleChange;
        Vector2 transChange;
        float rotChange;

        public int FrameNum { get { return frameNum; } }
        public int AnimaNum { get { return animaNum; } }
        public Vector2 ScaleChange { get { return scaleChange; } }
        public Vector2 TransChange { get { return transChange; } }
        public float RotChange { get { return rotChange; } }
        public int MeshNum { get { return meshNum; } }

        public FrameAllMatrixAction(int mesh, int frameNum, int animaNum, Vector2 transChange, float rotChange, Vector2 scaleChange)
        {
            this.animaNum = animaNum;
            this.frameNum = frameNum;
            this.meshNum = mesh;
            this.scaleChange = scaleChange;
            this.rotChange = rotChange;
            this.transChange = transChange;
        }

        public override string ToString()
        {
            return "FrameAllMatrixAction";
        }
    }

    abstract class Action
    {

    }
}
