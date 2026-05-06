using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace Boids
{
    public static class SDRender
    {

        public static Bitmap RenderField(Field field)
        {
            Bitmap bmp = GenerateNebulaBackground((int)field.width, (int)field.height);
            using (Graphics gfx = Graphics.FromImage(bmp))
            {
                gfx.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                for (int i = 0; i < field.Boids.Count(); i++)
                {
                    if (i < 3)
                        RenderBoid(gfx, field.Boids[i], Color.Red);
                    else
                    {
                        RenderBoid(gfx, field.Boids[i], Color.BlueViolet);
                    }
                    for (int j = 0; j < field.Boids[i].Trail.Count ; j++)
                    {
                        if (j % 2 == 0)
                        {
                            RenderBoidTrail(gfx, field.Boids[i], j, Color.White);
                        }
                    }
                       

                }
            }
            return bmp;
        }

        #region magic?
        public static Bitmap GenerateNebulaBackground(int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height);

            Color[] colors = new Color[width];
            for (int x = 0; x < width; x++)
            {
                float t = x / (float)width;
                int r = (int)(20 + Math.Sin(t * Math.PI * 4) * 15);
                int g = (int)(10 + Math.Cos(t * Math.PI * 3) * 10);
                int b = (int)(40 + Math.Sin(t * Math.PI * 5) * 25);
                colors[x] = Color.FromArgb(r, g, b);
            }

            using (Graphics g = Graphics.FromImage(bmp))
            {
                for (int y = 0; y < height; y++)
                {
                    float v = y / (float)height;
                    float wave = (float)(Math.Sin(v * Math.PI * 8) * 0.3f + 0.7f);

                    using (var brush = new SolidBrush(Color.FromArgb(
                        (int)(colors[0].R * wave),
                        (int)(colors[0].G * wave),
                        (int)(colors[0].B * wave))))
                    {
                        g.FillRectangle(brush, 0, y, width, 1);
                    }
                }

                Random rand = new Random();
                Bitmap starField = new Bitmap(width, height);
                for (int i = 0; i < 500; i++)
                {
                    starField.SetPixel(rand.Next(width), rand.Next(height),
                        Color.FromArgb(rand.Next(100, 255), 255, 255, 255));
                }
                g.DrawImage(starField, 0, 0);
            }

            return bmp;
        }
  
        #endregion


        private static void RenderBoid(Graphics gfx, Boid boid, Color color)
        {
            var boidOutline = new Point[]
            {
                new Point(0, 0),      
                new Point(-3, -2),    
                new Point(-2, -4),    
                new Point(0, -3),     
                new Point(2, -4),     
                new Point(3, -2),    
                new Point(6, 1),      
                new Point(0, 10),     
                new Point(-6, 1),    
                new Point(-3, -2)    
            };


            using (var brush = new SolidBrush(color))
            {
                gfx.TranslateTransform((float)boid.x, (float)boid.y);
                gfx.RotateTransform((float)boid.GetAngle());
                gfx.FillPolygon(brush, boidOutline);
                gfx.ResetTransform();
            }
        }

        private static void RenderBoidTrail(Graphics gfx, Boid boid, int trailindex, Color color)
        {
            float trailX = (float)boid.Trail[trailindex].x;
            float trailY = (float)boid.Trail[trailindex].y;
            float trailAlpha = boid.Trail[trailindex].a;
            if (trailAlpha <= 0.05f) return;
            int alpha = (int)(trailAlpha * 255);
            Color trailColor = Color.FromArgb(alpha, color.R, color.G, color.B);
            Point[] trailPoint = new Point[]
            {
            new Point((int)trailX - 1, (int)trailY - 1),
            new Point((int)trailX + 1, (int)trailY - 1),
            new Point((int)trailX + 1, (int)trailY + 1),
            new Point((int)trailX - 1, (int)trailY + 1)
            };

            using (var brush = new SolidBrush(trailColor))
            {
                gfx.FillPolygon(brush, trailPoint);
            }
        }
    }
}