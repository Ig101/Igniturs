using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModelEditor
{
    class Particle
    {

        ParticleEmitter parent;
        Vector3 position;
        float angle;
        float size;
        float alpha;
        float velocity;
        float lifeTime;

        public float Velocity { get { return velocity; } set { velocity = value; } }
        public ParticleEmitter Parent { get { return parent; } set { parent = value; } }
        public Vector3 Position { get { return position; } set { position = value; } }
        public float Angle { get { return angle; } set { angle = value; } }
        public float Size { get { return size; } set { size = value; } }
        public float Alpha { get { return alpha; } set { alpha = value; } }
        public float LifeTime { get { return lifeTime; } set { lifeTime = value; } }

        public Particle(Vector3 position, float velocity, float angle, float size, float alpha, float lifeTime, ParticleEmitter parent)
        {
            this.velocity = velocity;
            this.position = position;
            this.angle = angle;
            this.size = size;
            this.alpha = alpha;
            this.lifeTime = lifeTime;
            this.parent = parent;
        }

        public void ReplaceParticle(Vector3 position, float velocity, float angle, float size, float alpha, float lifeTime)
        {
            this.velocity = velocity;
            this.position = position;
            this.angle = angle;
            this.size = size;
            this.alpha = alpha;
            this.lifeTime = lifeTime;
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

    class ParticleEmitter
    {
        public delegate Vector3 MoveRule(Particle particle);

        MoveRule rule;
        string textureName;
        bool[][] hiden;
        bool colorisation;

        float velocityStart;
        float sizeStart;
        float alphaStart;
        float lifeTimeStart;
        float angleStart;
        Vector2 positionStart;
        Color colorStart;

        float velocityRange;
        float sizeRange;
        float angleRange;
        Vector3 positionRange;

        float velocitySpeed;
        float angleSpeed;
        float sizeSpeed;
        float alphaSpeed;
        Stack<Particle> particlesPool = new Stack<Particle>();

        int numberPerSecond;
        int attachedMesh;

        #region properties
        public bool Colorisation { get { return colorisation; } set { colorisation = value; } }
        public int AttachedMesh { get { return attachedMesh; } set { attachedMesh = value; } }
        public Color ColorStart { get { return colorStart; } set { colorStart = value; } }
        public int NumberPerSecond { get { return numberPerSecond; } set { numberPerSecond = value; } }
        public bool[][] Hiden { get { return hiden; } set { hiden = value; } }
        public Vector2 PositionStart { get { return positionStart; } set { positionStart = value; } }
        public Vector3 PositionRange { get { return positionRange; } set { positionRange = value; } }
        public Stack<Particle> ParticlesPool { get { return particlesPool; } }
        public MoveRule Rule { get { return rule; } set { rule = value; } }
        public string TextureName { get { return textureName; } set { textureName = value; } }
        public float VelocityStart { get { return velocityStart; } set { velocityStart = value; } }
        public float SizeStart { get { return sizeStart; } set { sizeStart = value; } }
        public float AlphaStart { get { return alphaStart; } set { alphaStart = value; } }
        public float LifeTimeStart { get { return lifeTimeStart; } set { lifeTimeStart = value; } }
        public float AngleStart { get { return angleStart; } set { angleStart = value; } }
        public float VelocityRange { get { return velocityRange; } set { velocityRange = value; } }
        public float SizeRange { get { return sizeRange; } set { sizeRange = value; } }
        public float AngleRange { get { return angleRange; } set { angleRange = value; } }
        public float VelocitySpeed { get { return velocitySpeed; } set { velocitySpeed = value; } }
        public float AngleSpeed { get { return angleSpeed; } set { angleSpeed = value; } }
        public float SizeSpeed { get { return sizeSpeed; } set { sizeSpeed = value; } }
        public float AlphaSpeed { get { return alphaSpeed; } set { alphaSpeed = value; } }
        #endregion

        //Object
        public ParticleEmitter(ParticleEmitter native)
        {
            this.colorisation = native.Colorisation;
            this.attachedMesh = native.AttachedMesh;
            this.colorStart = native.ColorStart;
            this.hiden = native.Hiden;
            this.numberPerSecond = native.NumberPerSecond;
            this.rule = native.Rule;
            this.textureName = native.TextureName;
            this.velocityStart = native.VelocityStart;
            this.sizeStart = native.SizeStart;
            this.alphaStart = native.AlphaStart;
            this.lifeTimeStart = native.LifeTimeStart;
            this.angleStart = native.AngleStart;
            this.velocityRange = native.VelocityRange;
            this.sizeRange = native.SizeRange;
            this.angleRange = native.AngleRange;
            this.velocitySpeed = native.VelocitySpeed;
            this.angleSpeed = native.AngleSpeed;
            this.sizeSpeed = native.SizeSpeed;
            this.alphaSpeed = native.AlphaSpeed;
            this.positionRange = native.PositionRange;
            this.positionStart = native.PositionStart;
        }

        public ParticleEmitter(string textureName, MoveRule rule, Vector2 positionStart, float velocityStart, float sizeStart,
            float alphaStart, float lifeTimeStart, float angleStart, Vector3 positionRange, float velocityRange, float sizeRange,
            float angleRange, float velocitySpeed, float angleSpeed, float sizeSpeed, float alphaSpeed, int numberPerOperation,
            bool[][] hiden, Color color, int parentMesh, bool colorisation)
        {
            this.colorisation = colorisation;
            this.attachedMesh = parentMesh;
            this.colorStart = color;
            this.numberPerSecond = numberPerOperation;
            this.hiden = hiden;
            this.rule = rule;
            this.textureName = textureName;
            this.velocityStart = velocityStart;
            this.sizeStart = sizeStart;
            this.alphaStart = alphaStart;
            this.lifeTimeStart = lifeTimeStart;
            this.angleStart = angleStart;
            this.velocityRange = velocityRange;
            this.sizeRange = sizeRange;
            this.angleRange = angleRange;
            this.velocitySpeed = velocitySpeed;
            this.angleSpeed = angleSpeed;
            this.sizeSpeed = sizeSpeed;
            this.alphaSpeed = alphaSpeed;
            this.positionStart = positionStart;
            this.positionRange = positionRange;
        }

        public void Update(float milliseconds, ModelEditorGame1 scene)
        {
            int number = (int)(numberPerSecond * milliseconds / 1000);
            if (!hiden[scene.tempAnimation][scene.tempFrame])
            {
                for (int i = 0; i < number; i++)
                {
                    Particle particle;
                    Vector2 pos2D;
                    if (AttachedMesh >= 0)
                    {
                        pos2D = Vector2.Transform(Vector2.Zero,
                            scene.tempModel.Animations[scene.tempAnimation].Frames[scene.tempFrame].
                            GetTranslationMatrix(AttachedMesh));
                    }
                    else pos2D = Vector2.Zero;
                    Vector3 position = new Vector3(pos2D.X + positionStart.X, 0, pos2D.Y + positionStart.Y) + positionRange *
                        new Vector3((float)(scene.rand.NextDouble() * 2 - 1), (float)(scene.rand.NextDouble() * 2 - 1),
                            (float)(scene.rand.NextDouble() * 2 - 1));
                    float velocity = velocityStart + velocityRange * (float)(scene.rand.NextDouble() * 2 - 1);
                    float angle = angleStart + angleRange * (float)(scene.rand.NextDouble() * 2 - 1);
                    float size = sizeStart + sizeRange * (float)(scene.rand.NextDouble() * 2 - 1);
                    if (particlesPool.Count > 0)
                    {
                        particle = particlesPool.Pop();
                        particle.ReplaceParticle(position, velocity, angle, size, alphaStart, lifeTimeStart);
                    }
                    else
                    {
                        particle = new Particle(position, velocity, angle, size, alphaStart, lifeTimeStart, this);
                    }
                    scene.particles.Add(particle);
                }
            }
        }

        #region Rules
        public static Vector3 NormalRule(Particle particle)
        {
            Vector3 position = particle.Position;
            Vector2 positionChange = new Vector2(particle.Velocity * (float)Math.Cos(particle.Angle) * 0.7f,
                particle.Velocity * (float)Math.Sin(particle.Angle));
            position += new Vector3(positionChange.X, positionChange.X, positionChange.Y);
            return position;
        }
        #endregion
    }
}

