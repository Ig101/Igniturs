using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignitus
{
    public class Particle
    {
        Color color;
        EmittersInfo parent;
        Vector3 position;
        float angle;
        float size;
        float alpha;
        float velocity;
        float lifeTime;

        public Color Color { get { return color; } set { color = value; } }
        public float Velocity { get { return velocity; } set { velocity = value; } }
        public EmittersInfo Parent { get { return parent; } set { parent = value; } }
        public Vector3 Position { get { return position; } set { position = value; } }
        public float Angle { get { return angle; } set { angle = value; } }
        public float Size { get { return size; } set { size = value; } }
        public float Alpha { get { return alpha; } set { alpha = value; } }
        public float LifeTime { get { return lifeTime; } set { lifeTime = value; } }

        public Particle(Vector3 position, float velocity, float angle, float size, float alpha, float lifeTime, 
            EmittersInfo parent, Color color)
        {
            this.velocity = velocity;
            this.position = position;
            this.angle = angle;
            this.size = size;
            this.alpha = alpha;
            this.lifeTime = lifeTime;
            this.parent = parent;
            this.color = color;
        }

        public void ReplaceParticle(Vector3 position, float velocity, float angle, float size, float alpha, float lifeTime,
            Color color)
        {
            this.velocity = velocity;
            this.position = position;
            this.angle = angle;
            this.size = size;
            this.alpha = alpha;
            this.lifeTime = lifeTime;
            this.color = color;
        }

        public bool Update(float milliseconds)
        {
            milliseconds /= 1000;
            velocity += parent.VelocitySpeed * milliseconds;
            angle += parent.AngleSpeed * milliseconds;
            size += parent.SizeSpeed * milliseconds;
            alpha -= parent.AlphaSpeed * milliseconds;
            lifeTime -= milliseconds;
            if (size <= 0 || alpha <= 0 || lifeTime <= 0)
            {
                parent.ParticlesPool.Push(this);
                return false;
            }
            else
            {
                position = parent.Rule(this);
                return true;
            }
        }
    }

    public class EmittersInfo
    {
        public delegate Particle SpawningMethod(Vector3 position, Vector2 pos2D, EmittersInfo emitter, 
            Vector3 postionRange, float velocity,
            float angle, float size, float alphaStart, float lifeTimeStart,
            object[] objects);
        public delegate Vector3 MoveRule(Particle particle);
        
        string textureName;
        MoveRule rule;
        SpawningMethod spawning;
        Vector3 startPosition;
        float velocityStart;
        float sizeStart;
        float alphaStart;
        float lifeTimeStart;
        float angleStart;
        Vector3 positionRange;
        float velocityRange;
        float sizeRange;
        float angleRange;
        float velocitySpeed;
        float angleSpeed;
        float sizeSpeed;
        float alphaSpeed;
        int numberPerOperation;
        Color color;
        int parentMesh;
        bool colorisation;
        bool[][] hiden;

        Stack<Particle> particlesPool = new Stack<Particle>();

        public Color Color { get { return color; } set { color = value; } }
        public Stack<Particle> ParticlesPool { get { return particlesPool; } }
        public bool Colorisation { get { return colorisation; } }
        public bool[][] Hiden { get { return hiden; } }
        public string TextureName { get { return textureName; } }
        public MoveRule Rule { get { return rule; } }
        public float VelocitySpeed { get { return velocitySpeed; } }
        public float AngleSpeed { get { return angleSpeed; } }
        public float SizeSpeed { get { return sizeSpeed; } }
        public float AlphaSpeed { get { return alphaSpeed; } }

        public EmittersInfo (SpawningMethod spawning, MoveRule rule, string textureName, Vector3 startPosition, float velocityStart,
            float sizeStart, float alphaStart, float lifeTimeStart, float angleStart, Vector3 positionRange,
            float velocityRange, float sizeRange, float angleRange, float velocitySpeed, float angleSpeed, float sizeSpeed, float alphaSpeed,
            int numberPerOperation, Color color, int parentMesh, bool colorisation, bool[][] hiden)
        {
            this.spawning = spawning;
            this.rule = rule;
            this.textureName = textureName;
            this.startPosition = startPosition;
            this.velocityStart = velocityStart;
            this.sizeStart = sizeStart;
            this.alphaStart = alphaStart;
            this.lifeTimeStart = lifeTimeStart;
            this.angleStart = angleStart;
            this.lifeTimeStart = lifeTimeStart;
            this.angleStart = angleStart;
            this.positionRange = positionRange;
            this.velocityRange = velocityRange;
            this.sizeRange = sizeRange;
            this.angleRange = angleRange;
            this.velocitySpeed = velocitySpeed;
            this.angleSpeed = angleSpeed;
            this.sizeSpeed = sizeSpeed;
            this.alphaSpeed = alphaSpeed;
            this.numberPerOperation = numberPerOperation;
            this.color = color;
            this.parentMesh = parentMesh;
            this.colorisation = colorisation;
            this.hiden = hiden;
        }

        public void Update(float milliseconds, Vector3 position, Sprite sprite, Random rand, object[] objects)
        {
            int number = (int)(numberPerOperation * milliseconds / 1000);
            for (int i = 0; i < number; i++)
            {
                Vector2 pos2D = Vector2.Zero;
                if (sprite.Info.Objects != null && parentMesh >= 0)
                {
                    pos2D = Vector2.Transform(Vector2.Zero, sprite.Info.Objects[parentMesh].
                        Animations[(int)sprite.Animation].Frames[(int)sprite.Frame].WholeMatrix);
                }
                float velocity = velocityStart + velocityRange * (float)(rand.NextDouble() * 2 - 1);
                float angle = angleStart + angleRange * (float)(rand.NextDouble() * 2 - 1);
                float size = sizeStart + sizeRange * (float)(rand.NextDouble() * 2 - 1);
                Particle particle = spawning(position, pos2D, this, positionRange, velocity, angle, size, alphaStart, lifeTimeStart, objects);
            }
        }

	public Particle AddNewParticle (Vector3 position, float velocity, float angle, float size, float alpha, float lifeTime,
            Color color)
	{
	    Particle particle;
	    if(particlesPool.Count>0)
	    {
		    particle = particlesPool.Pop();
		    particle.ReplaceParticle(position, velocity, angle, size, alpha, lifeTime, color);
	    }
	    else
	    {
		    particle = new Particle(position, velocity, angle, size, alpha, lifeTime, this, color);
	    }
	    return particle;	    
	}
    }
}
