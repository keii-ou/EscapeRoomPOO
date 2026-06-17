namespace EscapeRoomPOO
{
    partial class KeyPuzzle
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KeyPuzzle));
            pbWater = new PictureBox();
            pbEarth = new PictureBox();
            pbFire = new PictureBox();
            pbAir = new PictureBox();
            btnEarth = new PictureBox();
            btnAir = new PictureBox();
            btnFire = new PictureBox();
            btnWater = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pbWater).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbEarth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbFire).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbAir).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnEarth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnAir).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnFire).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnWater).BeginInit();
            SuspendLayout();
            // 
            // pbWater
            // 
            pbWater.BackColor = Color.Transparent;
            pbWater.Location = new Point(203, 56);
            pbWater.Name = "pbWater";
            pbWater.Size = new Size(72, 62);
            pbWater.TabIndex = 0;
            pbWater.TabStop = false;
            // 
            // pbEarth
            // 
            pbEarth.BackColor = Color.Transparent;
            pbEarth.Location = new Point(462, 56);
            pbEarth.Name = "pbEarth";
            pbEarth.Size = new Size(72, 62);
            pbEarth.TabIndex = 1;
            pbEarth.TabStop = false;
            // 
            // pbFire
            // 
            pbFire.BackColor = Color.Transparent;
            pbFire.Location = new Point(370, 56);
            pbFire.Name = "pbFire";
            pbFire.Size = new Size(72, 62);
            pbFire.TabIndex = 2;
            pbFire.TabStop = false;
            // 
            // pbAir
            // 
            pbAir.BackColor = Color.Transparent;
            pbAir.Location = new Point(281, 56);
            pbAir.Name = "pbAir";
            pbAir.Size = new Size(72, 62);
            pbAir.TabIndex = 3;
            pbAir.TabStop = false;
            // 
            // btnEarth
            // 
            btnEarth.BackColor = Color.Transparent;
            btnEarth.Location = new Point(158, 381);
            btnEarth.Name = "btnEarth";
            btnEarth.Size = new Size(86, 32);
            btnEarth.TabIndex = 4;
            btnEarth.TabStop = false;
            btnEarth.Tag = "3";
            // 
            // btnAir
            // 
            btnAir.BackColor = Color.Transparent;
            btnAir.Location = new Point(489, 375);
            btnAir.Name = "btnAir";
            btnAir.Size = new Size(92, 38);
            btnAir.TabIndex = 5;
            btnAir.TabStop = false;
            btnAir.Tag = "4";
            // 
            // btnFire
            // 
            btnFire.BackColor = Color.Transparent;
            btnFire.Location = new Point(370, 375);
            btnFire.Name = "btnFire";
            btnFire.Size = new Size(99, 38);
            btnFire.TabIndex = 6;
            btnFire.TabStop = false;
            btnFire.Tag = "1";
            // 
            // btnWater
            // 
            btnWater.BackColor = Color.Transparent;
            btnWater.Location = new Point(265, 381);
            btnWater.Name = "btnWater";
            btnWater.Size = new Size(88, 32);
            btnWater.TabIndex = 7;
            btnWater.TabStop = false;
            btnWater.Tag = "2";
            // 
            // KeyPuzzle
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(731, 450);
            Controls.Add(btnWater);
            Controls.Add(btnFire);
            Controls.Add(btnAir);
            Controls.Add(btnEarth);
            Controls.Add(pbAir);
            Controls.Add(pbFire);
            Controls.Add(pbEarth);
            Controls.Add(pbWater);
            Name = "KeyPuzzle";
            Text = "KeyPuzzle";
            ((System.ComponentModel.ISupportInitialize)pbWater).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbEarth).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbFire).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbAir).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnEarth).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnAir).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnFire).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnWater).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pbWater;
        private PictureBox pbEarth;
        private PictureBox pbFire;
        private PictureBox pbAir;
        private PictureBox btnEarth;
        private PictureBox btnAir;
        private PictureBox btnFire;
        private PictureBox btnWater;
    }
}