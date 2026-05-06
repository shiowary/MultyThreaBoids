namespace Boids.Viewer
{
    partial class FormRender
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.boidScreen = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.boidScreen)).BeginInit();
            this.SuspendLayout();
            // 
            // boidScreen
            // 
            this.boidScreen.BackColor = System.Drawing.SystemColors.Control;
            this.boidScreen.BackColor = System.Drawing.Color.Black;
            this.boidScreen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.boidScreen.Location = new System.Drawing.Point(0, 0);
            this.boidScreen.Name = "boidScreen";
            this.boidScreen.Size = new System.Drawing.Size(584, 361);
            this.boidScreen.TabIndex = 0;
            this.boidScreen.TabStop = false;
            this.boidScreen.SizeChanged += new System.EventHandler(this.boidScreen_SizeChanged);
            this.boidScreen.Click += new System.EventHandler(this.boidScreen_Click);
            this.BackColor = Color.Black;

            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 16; // 1000 / 60 = 16.66666666f
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // FormRender
            // 
            this.trackFlock = new System.Windows.Forms.TrackBar();
            this.trackAlign = new System.Windows.Forms.TrackBar();
            this.trackAvoid = new System.Windows.Forms.TrackBar();
            this.trackBoidCount = new System.Windows.Forms.TrackBar();


            // FLOCK Slider
            this.trackFlock.Minimum = 0;
            this.trackFlock.Maximum = 150;
            this.trackFlock.Value = 3;
            this.trackFlock.Location = new System.Drawing.Point(120, 10);
            this.trackFlock.Width = 150;
            this.trackFlock.Name = "Cohesionforce";

            Label lblFlock = new Label();
            lblFlock.Text = "FLOCK:";
            lblFlock.ForeColor = Color.DarkRed;
            lblFlock.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblFlock.Location = new System.Drawing.Point(10, 12);
            lblFlock.Size = new System.Drawing.Size(100, 20);
            lblFlock.TextAlign = ContentAlignment.MiddleRight;



            // ALIGN Slider
            this.trackAlign.Minimum = 1;
            this.trackAlign.Maximum = 100;
            this.trackAlign.Value = 10;
            this.trackAlign.Location = new System.Drawing.Point(120, 50);
            this.trackAlign.Width = 150;

            Label lblAlign = new Label();
            lblAlign.Text = "ALIGN:";
            lblAlign.ForeColor = Color.DarkRed;
            lblAlign.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblAlign.Location = new System.Drawing.Point(10, 52);
            lblAlign.Size = new System.Drawing.Size(100, 20);
            lblAlign.TextAlign = ContentAlignment.MiddleRight;



            // AVOID Slider
            this.trackAvoid.Minimum = 1;
            this.trackAvoid.Maximum = 100;
            this.trackAvoid.Value = 10;
            this.trackAvoid.Location = new System.Drawing.Point(120, 90);
            this.trackAvoid.Width = 150;

            Label lblAvoid = new Label();
            lblAvoid.Text = "AVOID:";
            lblAvoid.ForeColor = Color.DarkRed;
            lblAvoid.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblAvoid.Location = new System.Drawing.Point(10, 92);
            lblAvoid.Size = new System.Drawing.Size(100, 20);
            lblAvoid.TextAlign = ContentAlignment.MiddleRight;



            // BOID COUNT Slider
            this.trackBoidCount.Minimum = 10;
            this.trackBoidCount.Maximum = 500;
            this.trackBoidCount.Value = 100;
            this.trackBoidCount.Location = new System.Drawing.Point(120, 130);
            this.trackBoidCount.Width = 150;

            Label lblBoidCount = new Label();
            lblBoidCount.Text = "BOID COUNT:";
            lblBoidCount.ForeColor = Color.DarkRed;
            lblBoidCount.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblBoidCount.Location = new System.Drawing.Point(10, 132);
            lblBoidCount.Size = new System.Drawing.Size(100, 20);
            lblBoidCount.TextAlign = ContentAlignment.MiddleRight;




            // Add all controls to the form
            this.Controls.Add(this.trackFlock);
            this.Controls.Add(lblFlock);
            this.Controls.Add(this.trackAlign);
            this.Controls.Add(lblAlign);
            this.Controls.Add(this.trackAvoid);
            this.Controls.Add(lblAvoid);
            this.Controls.Add(this.trackBoidCount);
            this.Controls.Add(lblBoidCount);

            this.Controls.Add(this.trackFlock);
            this.Controls.Add(this.trackAlign);
            this.Controls.Add(this.trackAvoid);
            this.Controls.Add(this.trackBoidCount);
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 361);
            this.Controls.Add(this.boidScreen);
            this.Name = "FormRender";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Boids - Swoosh Swish";
            ((System.ComponentModel.ISupportInitialize)(this.boidScreen)).EndInit();
            this.ResumeLayout(false);
            
        }

        #endregion

        private System.Windows.Forms.PictureBox boidScreen;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TrackBar trackFlock;
        private System.Windows.Forms.TrackBar trackAlign;
        private System.Windows.Forms.TrackBar trackAvoid;
        private System.Windows.Forms.TrackBar trackBoidCount;
    }
}