using Microsoft.Xna.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AgribattleShell.Engine
{
    struct Request
    {
        Squad founder;
        Point targetPoint;

        public Squad Founder { get { return founder; } }
        public Point TargetPoint { get { return targetPoint; } }

        public Request (Squad founder, Point targetPoint)
        {
            this.founder = founder;
            this.targetPoint = targetPoint;
        }
    }

    class APoint
    {
        int x;
        int y;
        APoint parent;
        int g;
        int h;

        public int X { get { return x; } }
        public int Y { get { return y; } }
        public APoint Parent { get { return parent; } set { parent = value; } }
        public int G { get { return g + (parent!=null?parent.G:0); }}
        public int H { get { return h; } }
        public int F { get { return G + H; } }

        public APoint (int x, int y, APoint parent, int g, int h)
        {
            this.x = x;
            this.y = y;
            this.parent = parent;
            //this.parent = null;
            this.g = g;
            this.h = h;
        }

        public APoint(int x, int y, int h)
        {
            this.x=x;
            this.y=y;
            this.g=0;
            this.parent = null;
            this.h = h;
        }
    }

    class PathFinding
    {
        Thread mainThread;
        Queue<Request> queue = new Queue<Request>();
        
        List<APoint> openArray = new List<APoint>();
        List<APoint> closedArray = new List<APoint>();

        public Thread MainThread { get { return mainThread; } }

        public PathFinding ()
        {
            mainThread = new Thread(new ThreadStart(QueueOperation));
            mainThread.IsBackground = true;
        }

        public void QueueOperation ()
        {
                if(queue.Count!=0)
                {
                    Request tempRequest = queue.Dequeue();
                    Stack<APoint> path = BuildPath(tempRequest);
                    if (path != null)
                    {
                        tempRequest.Founder.Ai.TempPath = path;
                        QueueOperation();
                    }
                }
        }
        //PathFind
        APoint PathTick (APoint parent, Squad mainSquad, Point targetPoint, int iteration)
        {
            openArray.Remove(parent);
            closedArray.Add(parent);            //
            APoint fPoint = closedArray.Find(x => x.X == parent.X + 1 && x.Y == parent.Y);
            if (fPoint == null && (AIClass.CheckCollision(mainSquad, parent.X, parent.Y, 1, 0)
                || (parent.X + 1 == targetPoint.X && parent.Y == targetPoint.Y)))
            {
                int g = 8;
                int pX;
                int pY;
                if(parent.Parent!=null)
                {
                    pX = parent.Parent.X;
                    pY = parent.Parent.Y;
                }
                else
                {
                    pX = parent.X + (mainSquad.Direction == Directions.Left ? 1 : 
                        mainSquad.Direction == Directions.Right ? -1 : 0);
                    pY = parent.Y + (mainSquad.Direction == Directions.Up ? 1 :
                        mainSquad.Direction == Directions.Down ? -1 : 0);
                }
                g += (pX - parent.X /*Math.Abs(pY - parent.Y)*/) * 2;
                APoint newPoint = new APoint(parent.X + 1, parent.Y, parent, g,
                    (Math.Abs(parent.Y - targetPoint.Y) + Math.Abs(parent.X+1 - targetPoint.X))*10);
                fPoint = openArray.Find(x => x.X == parent.X + 1 && x.Y == parent.Y);
                if(fPoint==null)
                {
                    openArray.Add(newPoint);
                }
                else if (fPoint.F>newPoint.F)
                {
                    openArray.Add(newPoint);
                    openArray.Remove(fPoint);
                }
            }
            //
            fPoint = closedArray.Find(x => x.X == parent.X - 1 && x.Y == parent.Y);
            if (fPoint == null && (AIClass.CheckCollision(mainSquad, parent.X, parent.Y, -1, 0)
                                || (parent.X - 1 == targetPoint.X && parent.Y == targetPoint.Y)))
            {
                int g = 8;
                int pX;
                int pY;
                if (parent.Parent != null)
                {
                    pX = parent.Parent.X;
                    pY = parent.Parent.Y;
                }
                else
                {
                    pX = parent.X + (mainSquad.Direction == Directions.Left ? 1 :
                        mainSquad.Direction == Directions.Right ? -1 : 0);
                    pY = parent.Y + (mainSquad.Direction == Directions.Up ? 1 :
                        mainSquad.Direction == Directions.Down ? -1 : 0);
                }
                g += (-pX + parent.X  /*Math.Abs(pY - parent.Y)*/) * 2;
                APoint newPoint = new APoint(parent.X - 1, parent.Y, parent, g,
                    (Math.Abs(parent.Y - targetPoint.Y) + Math.Abs(parent.X-1 - targetPoint.X)) * 10);
                fPoint = openArray.Find(x => x.X == parent.X - 1 && x.Y == parent.Y);
                if (fPoint == null)
                {
                    openArray.Add(newPoint);
                }
                else if (fPoint.F > newPoint.F)
                {
                    openArray.Add(newPoint);
                    openArray.Remove(fPoint);
                }
            }
            //
            fPoint = closedArray.Find(x => x.X == parent.X && x.Y == parent.Y+1);
            if (fPoint == null && (AIClass.CheckCollision(mainSquad, parent.X, parent.Y, 0, 1)
                                || (parent.X == targetPoint.X && parent.Y+1 == targetPoint.Y)))
            {
                int g = 8;
                int pX;
                int pY;
                if (parent.Parent != null)
                {
                    pX = parent.Parent.X;
                    pY = parent.Parent.Y;
                }
                else
                {
                    pX = parent.X + (mainSquad.Direction == Directions.Left ? 1 :
                        mainSquad.Direction == Directions.Right ? -1 : 0);
                    pY = parent.Y + (mainSquad.Direction == Directions.Up ? 1 :
                        mainSquad.Direction == Directions.Down ? -1 : 0);
                }
                g += (pY - parent.Y  /*Math.Abs(pX - parent.X)*/) * 2;
                APoint newPoint = new APoint(parent.X, parent.Y+1, parent, g,
                    (Math.Abs(parent.Y+1 - targetPoint.Y) + Math.Abs(parent.X - targetPoint.X)) * 10);
                fPoint = openArray.Find(x => x.X == parent.X && x.Y == parent.Y+1);
                if (fPoint == null)
                {
                    openArray.Add(newPoint);
                }
                else if (fPoint.F > newPoint.F)
                {
                    openArray.Add(newPoint);
                    openArray.Remove(fPoint);
                }
            }
            //
            fPoint = closedArray.Find(x => x.X == parent.X && x.Y == parent.Y - 1);
            if (fPoint == null && (AIClass.CheckCollision(mainSquad, parent.X, parent.Y, 0, -1)
                                || (parent.X + 1 == targetPoint.X && parent.Y == targetPoint.Y)))
            {
                int g = 8;
                int pX;
                int pY;
                if (parent.Parent != null)
                {
                    pX = parent.Parent.X;
                    pY = parent.Parent.Y;
                }
                else
                {
                    pX = parent.X + (mainSquad.Direction == Directions.Left ? 1 :
                        mainSquad.Direction == Directions.Right ? -1 : 0);
                    pY = parent.Y + (mainSquad.Direction == Directions.Up ? 1 :
                        mainSquad.Direction == Directions.Down ? -1 : 0);
                }
                g += (-pY + parent.Y /* Math.Abs(pX - parent.X)*/) * 2;
                APoint newPoint = new APoint(parent.X, parent.Y - 1, parent, g,
                    (Math.Abs(parent.Y-1 - targetPoint.Y) + Math.Abs(parent.X - targetPoint.X)) * 10);
                fPoint = openArray.Find(x => x.X == parent.X && x.Y == parent.Y - 1);
                if (fPoint == null)
                {
                    openArray.Add(newPoint);
                }
                else if (fPoint.F > newPoint.F)
                {
                    openArray.Add(newPoint);
                    openArray.Remove(fPoint);
                }
            }
            //
            if (openArray.Count == 0 || iteration >= 200)
            {
                return null;
            }
            APoint chosenOne = openArray[0];
            for (int i = 1; i < openArray.Count;i++ )
            {
                if(openArray[i].F<chosenOne.F)
                {
                    chosenOne = openArray[i];
                }
            }
            if(chosenOne.X == targetPoint.X && chosenOne.Y == targetPoint.Y)
            {
                return chosenOne;
            }
            return PathTick(chosenOne, mainSquad, targetPoint,iteration+1);
        }

        Stack<APoint> BuildPath (Request tempRequest)
        {
            openArray.Clear();
            closedArray.Clear();
            //A*
            Squad mainSquad = tempRequest.Founder;
            if (mainSquad != null)
            {
                APoint tempPoint = new APoint(mainSquad.Position.X, mainSquad.Position.Y, 0);
                openArray.Add(tempPoint);
                APoint lastPoint = PathTick(tempPoint, mainSquad, tempRequest.TargetPoint, 0);
                //
                Stack<APoint> thisPath = new Stack<APoint>();
                if (lastPoint != null)
                {
                    while (lastPoint.Parent != null)
                    {
                        thisPath.Push(lastPoint);
                        lastPoint = lastPoint.Parent;
                    }
                }
                else
                {
                    mainSquad.Ai.WantedX = mainSquad.Position.X;
                    mainSquad.Ai.WantedY = mainSquad.Position.Y;
                    mainSquad.Ai.X = mainSquad.Ai.WantedX;
                    mainSquad.Ai.Y = mainSquad.Ai.WantedY;
                }
                return thisPath;
            }
            else
            {
                return null;
            }
        }
        //
        public void AddRequest (Squad squad, Point targetPoint)
        {
            Request request = new Request(squad,targetPoint);
            squad.Ai.TempPath = null;
            queue.Enqueue(request);
            if(mainThread.IsAlive == false)
            {
                mainThread = new Thread(new ThreadStart(QueueOperation));
                mainThread.IsBackground = true;
                mainThread.Start();
            }
        }
    }
}
