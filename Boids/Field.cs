using Microsoft.VisualBasic.Devices;
using Microsoft.VisualBasic.Logging;
using System.Runtime.Intrinsics.X86;
using System.Windows.Forms;

namespace Boids
{
    public class Field
    {
        public readonly float width;
        public readonly float height;
        public readonly List<Boid> Boids = new List<Boid>();
        private readonly Random rnd = new Random();
        public int PredatorCount = 3;

        public float FlockPower = 0.0003f;
        public float AlignPower = 0.01f;
        public float AvoidPower = 0.001f;
        public float PredatorPower = .00005f;

        public float FlockDistance = 50f;
        public float AlignDistance = 50f;
        public float AvoidDistance = 20f;
        public float PredatorDistance = 150f;

        public Field(float w, float h, int count = 100)
        {
            width = w; height = h;
            for(int i=0; i< count; i++)
            {
                Boids.Add(new Boid(rnd, width, height));
            }

        }
        private void SetupParallelism()
        {
            int processorCount = Environment.ProcessorCount;
            ThreadPool.SetMinThreads(processorCount, processorCount);
            ThreadPool.SetMaxThreads(processorCount * 2, processorCount * 2);
        }


        private (float xVel,float yVel) Avoid(Boid boid,float distance, float power)
        {
            var neighbors = Boids.Where(x => x.GetDistance(boid) < distance);
            (float sumClosenessX, float sumClosenessY) = (0, 0);
            foreach(var n in neighbors)
            {
                float closeness = distance - boid.GetDistance(n);
                sumClosenessX += (boid.x - n.x)*closeness;
                sumClosenessY += (boid.y - n.y) * closeness;
            }
            return (sumClosenessX * power, sumClosenessY * power);


        }
        private (float xVel, float yVel) Align(Boid boid, float distance, float power)
        {
            var neighbors = Boids.Where(x => x.GetDistance(boid) < distance);
            float meanXvel = neighbors.Sum(x => x.xvel) / neighbors.Count();
            float meanYvel = neighbors.Sum(x => x.yvel) / neighbors.Count();
            float dXvel = meanXvel - boid.xvel;
            float dYvel = meanYvel - boid.yvel;
            return (dXvel * power, dYvel * power);
        }

        private (float xVel, float yVel) Flock(Boid boid, float distance, float power)
        {
            var neighbors = Boids.Where(x => x.GetDistance(boid) < distance);
            float meanX = neighbors.Sum(x => x.x) / neighbors.Count();
            float meanY = neighbors.Sum(x => x.x) / neighbors.Count();
            float deltaCenterX = meanX - boid.x;
            float deltaCenterY = meanY - boid.y;
            return (deltaCenterX * power, deltaCenterY * power);
        }
        public void SetBoidCount(int count)
        {
            while (Boids.Count < count)
                Boids.Add(new Boid(rnd, width, height));

            while (Boids.Count > count)
                Boids.RemoveAt(Boids.Count - 1);
        }


        public void Advance(bool bounceOffWalls = true, bool wrapAroundEdges = false)
        {
            foreach (var boid in Boids)
            {
                (float flockXvel, float flockYvel) = Flock(boid, FlockDistance, FlockPower);
                (float alignXvel, float alignYvel) = Align(boid, AlignDistance, AlignPower);
                (float avoidXvel, float avoidYvel) = Avoid(boid, AvoidDistance, AvoidPower);
                (float predXvel, float predYval) = Predator(boid, PredatorDistance, PredatorPower);
                boid.xvel += flockXvel + avoidXvel + alignXvel + predXvel;
                boid.yvel += flockYvel + avoidYvel + alignYvel + predYval;
            }

            foreach (var boid in Boids)
            {
                boid.Move();
                if (bounceOffWalls)
                    BounceOffWalls(boid);
                if (wrapAroundEdges)
                    WrapAround(boid);
            }


        }

        private readonly object updateLock = new object();

        public void AdvanceParallel(int degreeOfParallelism = 4)
        {
            int batchSize = Boids.Count / degreeOfParallelism;
            var tasks = new Task[degreeOfParallelism];

            for (int taskIndex = 0; taskIndex < degreeOfParallelism; taskIndex++)
            {
                int start = taskIndex * batchSize;
                int end = (taskIndex == degreeOfParallelism - 1) ? Boids.Count : start + batchSize;

                tasks[taskIndex] = Task.Run(() =>
                {
                    for (int i = start; i < end; i++)
                    {
                        var boid = Boids[i];
                        (float flockXvel, float flockYvel) = Flock(boid, FlockDistance, FlockPower);
                        (float alignXvel, float alignYvel) = Align(boid, AlignDistance, AlignPower);
                        (float avoidXvel, float avoidYvel) = Avoid(boid, AvoidDistance, AvoidPower);
                        (float predXvel, float predYval) = Predator(boid, PredatorDistance, PredatorPower);

                        lock (updateLock)
                        {
                            boid.xvel += flockXvel + avoidXvel + alignXvel + predXvel;
                            boid.yvel += flockYvel + avoidYvel + alignYvel + predYval;
                        }
                    }
                });
            }

            Task.WaitAll(tasks);

            Parallel.ForEach(Boids, boid =>
            {
                boid.Move();
                BounceOffWalls(boid);
            });
        }
        private void BounceOffWalls(Boid boid)
        {
            float pad = 50f;
            float turn = .5f;
            if (boid.x < pad)
                boid.xvel += turn;
            if (boid.x > width - pad)
                boid.xvel -= turn;
            if (boid.y < pad)
                boid.yvel += turn;
            if (boid.y > height - pad)
                boid.yvel -= turn;
        }
        private void WrapAround(Boid boid)
        {
            if (boid.x < 0)
                boid.x += width;
            if (boid.x > width)
                boid.x -= width;
            if (boid.y < 0)
                boid.y += height;
            if (boid.y > height)
                boid.y -= height;
        }


        private (float xVel, float yVel) Predator(Boid boid, float distance, float power)
        {
            (float sumClosenessX, float sumClosenessY) = (0, 0);
            for (int i = 0; i < PredatorCount; i++)
            {
                Boid predator = Boids[i];
                float distanceAway = boid.GetDistance(predator);
                if (distanceAway < distance)
                {
                    float closeness = distance - distanceAway;
                    sumClosenessX += (boid.x - predator.x) * closeness;
                    sumClosenessY += (boid.y - predator.y) * closeness;
                }
            }
            Point screenPos = Control.MousePosition;
            float dx = screenPos.X - boid.x;
            float dy = screenPos.Y - boid.y;
            float awaydistance = (float)Math.Sqrt(dx * dx + dy * dy);
            if(awaydistance < distance)
            {
                float closeness = distance - awaydistance;
                sumClosenessX += (boid.x - screenPos.X) * closeness;
                sumClosenessY += (boid.y - screenPos.Y) * closeness;
            }

            return (sumClosenessX * power, sumClosenessY * power);
        }
    }
}