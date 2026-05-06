using System;

namespace Boids
{
    public class Boid
    {
        public float x;
        public float y;
        public float xvel;
        public float yvel;
        public List<(float x, float y, float a)> Trail = new List<(float x, float y, float a)>();
        private float traildecayrate = 0.1f;
        public Boid(float x, float y, float xvel, float yvel)
        {
            this.x = x;
            this.y = y;
            this.xvel = xvel;
            this.yvel = yvel;
        }

        public Boid(Random rand, float width, float height)
        {
            x = (float)rand.NextDouble() * width;
            y = (float)rand.NextDouble() * height;
            xvel = (float)(rand.NextDouble() - 0.5) * 2f;
            yvel = (float)(rand.NextDouble() - 0.5) * 2f;
        }

        private float GetSpeed()
        {
            return (float)Math.Sqrt(xvel * xvel + yvel * yvel);
        }

        public void UpdateTrail()
        {
            Trail.Add((x, y, 1.0f)); 

            for (int i = 0; i < Trail.Count; i++)
            {
                float currentAlpha = Trail[i].a;
                float newAlpha = currentAlpha - traildecayrate;
                Trail[i] = (Trail[i].x, Trail[i].y, newAlpha);
            }

            Trail.RemoveAll(point => point.Item3 <= 0.0f);
        }

        public void Move(float minSpeed = 1f, float maxSpeed = 5f)
        {
            UpdateTrail();
            x += xvel;
            y += yvel;

            float speed = GetSpeed();
            if (speed == 0)
                return;
            if (speed > maxSpeed)
            {
                xvel = (xvel / speed) * maxSpeed;
                yvel = (yvel / speed) * maxSpeed;
            }
            else if (speed < minSpeed)
            {
                xvel = (xvel / speed) * minSpeed;
                yvel = (yvel / speed) * minSpeed;
            }


            if (float.IsNaN(xvel) || float.IsInfinity(xvel)) xvel = 0;
            if (float.IsNaN(yvel) || float.IsInfinity(yvel)) yvel = 0;
        }

        public float GetAngle()
        {
            if (float.IsNaN(xvel) || float.IsNaN(yvel))
                return 0;
            if (xvel == 0 && yvel == 0)
                return 0;
            float angle =(float)(Math.Atan(yvel / xvel) * 180 / Math.PI - 90);
            if (xvel < 0)
                angle += 180;
            return angle;
        }

        public float GetDistance(Boid other)
        {
            float dx = other.x - x;
            float dy = other.y - y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }
        public float GetDistanceSquared(Boid other)
        {
            float dx = other.x - x;
            float dy = other.y - y;
            return dx * dx + dy * dy;
        }

        private Point[] GetOrganicBoidOutline(float time)
        {
            float morph = (float)Math.Sin(time) * 0.5f;

            return new Point[]
            {
                new Point(0, 0),
                new Point((int)(-3 + morph), -1),
                new Point(-2, (int)(2 + morph)),
                new Point(0, 8),
                new Point((int)(3 - morph), -1),
                new Point((int)(2 + morph), -2)
            };
        }
    }
}