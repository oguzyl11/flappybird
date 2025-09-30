namespace FlappyBirdGame
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox pictureBird;
        private System.Windows.Forms.PictureBox pictureBoxPipeTop;
        private System.Windows.Forms.PictureBox pictureBoxPipeBottom;
        private System.Windows.Forms.PictureBox pictureBoxGround;
        private System.Windows.Forms.Label skorLabel;
        private System.Windows.Forms.Timer gameTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.pictureBird = new System.Windows.Forms.PictureBox();
            this.pictureBoxPipeTop = new System.Windows.Forms.PictureBox();
            this.pictureBoxPipeBottom = new System.Windows.Forms.PictureBox();
            this.pictureBoxGround = new System.Windows.Forms.PictureBox();
            this.skorLabel = new System.Windows.Forms.Label();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBird)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPipeTop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPipeBottom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxGround)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBird
            // 
            this.pictureBird.BackColor = System.Drawing.Color.Transparent;
            this.pictureBird.Image = ((System.Drawing.Image)(resources.GetObject("pictureBird.Image")));
            this.pictureBird.Location = new System.Drawing.Point(67, 308);
            this.pictureBird.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBird.Name = "pictureBird";
            this.pictureBird.Size = new System.Drawing.Size(105, 76);
            this.pictureBird.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBird.TabIndex = 0;
            this.pictureBird.TabStop = false;
            // 
            // pictureBoxPipeTop
            // 
            this.pictureBoxPipeTop.BackColor = System.Drawing.Color.Transparent;
            this.pictureBoxPipeTop.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxPipeTop.Image")));
            this.pictureBoxPipeTop.Location = new System.Drawing.Point(667, -123);
            this.pictureBoxPipeTop.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBoxPipeTop.Name = "pictureBoxPipeTop";
            this.pictureBoxPipeTop.Size = new System.Drawing.Size(107, 379);
            this.pictureBoxPipeTop.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxPipeTop.TabIndex = 1;
            this.pictureBoxPipeTop.TabStop = false;
            // 
            // pictureBoxPipeBottom
            // 
            this.pictureBoxPipeBottom.BackColor = System.Drawing.Color.Transparent;
            this.pictureBoxPipeBottom.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxPipeBottom.Image")));
            this.pictureBoxPipeBottom.Location = new System.Drawing.Point(667, 500);
            this.pictureBoxPipeBottom.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBoxPipeBottom.Name = "pictureBoxPipeBottom";
            this.pictureBoxPipeBottom.Size = new System.Drawing.Size(107, 361);
            this.pictureBoxPipeBottom.TabIndex = 2;
            this.pictureBoxPipeBottom.TabStop = false;
            // 
            // pictureBoxGround
            // 
            this.pictureBoxGround.BackColor = System.Drawing.Color.Transparent;
            this.pictureBoxGround.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxGround.Image")));
            this.pictureBoxGround.Location = new System.Drawing.Point(0, 738);
            this.pictureBoxGround.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBoxGround.Name = "pictureBoxGround";
            this.pictureBoxGround.Size = new System.Drawing.Size(1089, 92);
            this.pictureBoxGround.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxGround.TabIndex = 3;
            this.pictureBoxGround.TabStop = false;
            // 
            // skorLabel
            // 
            this.skorLabel.AutoSize = true;
            this.skorLabel.Font = new System.Drawing.Font("Arial", 20F, System.Drawing.FontStyle.Bold);
            this.skorLabel.Location = new System.Drawing.Point(16, 11);
            this.skorLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.skorLabel.Name = "skorLabel";
            this.skorLabel.Size = new System.Drawing.Size(133, 40);
            this.skorLabel.TabIndex = 4;
            this.skorLabel.Text = "Skor: 0";
            // 
            // gameTimer
            // 
            this.gameTimer.Interval = 20;
            this.gameTimer.Tick += new System.EventHandler(this.GameTimerEvent);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Cyan;
            this.ClientSize = new System.Drawing.Size(1045, 814);
            this.Controls.Add(this.skorLabel);
            this.Controls.Add(this.pictureBoxGround);
            this.Controls.Add(this.pictureBoxPipeBottom);
            this.Controls.Add(this.pictureBoxPipeTop);
            this.Controls.Add(this.pictureBird);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Flappy Bird";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.GameKeyIsDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.GameKeyIsUp);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBird)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPipeTop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPipeBottom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxGround)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}