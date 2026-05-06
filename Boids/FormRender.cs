using Boids;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Boids.Viewer
{
    public partial class FormRender : Form
    {
        Field field;
        public FormRender()
        {

            InitializeComponent();
            trackFlock.Scroll += (s, e) =>
            {
                field.FlockPower = trackFlock.Value / 10000f;
            };

            trackAlign.Scroll += (s, e) =>
            {
                field.AlignPower = trackAlign.Value / 1000f;
            };

            trackAvoid.Scroll += (s, e) =>
            {
                field.AvoidPower = trackAvoid.Value / 1000f;
            };
            trackBoidCount.Scroll += (s, e) =>
            {
                field.SetBoidCount(trackBoidCount.Value);
            };
            Reset();
        }

        private void boidScreen_SizeChanged(object sender, EventArgs e) => Reset();
        private void boidScreen_Click(object sender, EventArgs e) => Reset();
        private void Reset() => field = new Field(boidScreen.Width, boidScreen.Height, 100);

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (field.Boids.Count > 200)
            {
                field.AdvanceParallel(Environment.ProcessorCount);
            }
            else
            {
                field.Advance(); 
            }
            boidScreen.Image?.Dispose();
            boidScreen.Image = SDRender.RenderField(field);
        }

    }
}