namespace EscapeRoomPOO
{
    partial class RotationForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RotationForm));
            RingDisk2_pb = new PictureBox();
            RingDisk1_pb = new PictureBox();
            RingDisk3_pb = new PictureBox();
            CheckDisks_btn = new Button();
            ((System.ComponentModel.ISupportInitialize)RingDisk2_pb).BeginInit();
            ((System.ComponentModel.ISupportInitialize)RingDisk1_pb).BeginInit();
            ((System.ComponentModel.ISupportInitialize)RingDisk3_pb).BeginInit();
            SuspendLayout();
            // 
            // RingDisk2_pb
            // 
            RingDisk2_pb.BackColor = Color.Transparent;
            RingDisk2_pb.BackgroundImage = (Image)resources.GetObject("RingDisk2_pb.BackgroundImage");
            RingDisk2_pb.BackgroundImageLayout = ImageLayout.Zoom;
            RingDisk2_pb.Cursor = Cursors.Hand;
            RingDisk2_pb.Location = new Point(225, 43);
            RingDisk2_pb.Name = "RingDisk2_pb";
            RingDisk2_pb.Size = new Size(137, 190);
            RingDisk2_pb.SizeMode = PictureBoxSizeMode.Zoom;
            RingDisk2_pb.TabIndex = 1;
            RingDisk2_pb.TabStop = false;
            RingDisk2_pb.Tag = "2";
            // 
            // RingDisk1_pb
            // 
            RingDisk1_pb.BackColor = Color.Transparent;
            RingDisk1_pb.BackgroundImage = (Image)resources.GetObject("RingDisk1_pb.BackgroundImage");
            RingDisk1_pb.BackgroundImageLayout = ImageLayout.Zoom;
            RingDisk1_pb.Cursor = Cursors.Hand;
            RingDisk1_pb.Location = new Point(160, 3);
            RingDisk1_pb.Name = "RingDisk1_pb";
            RingDisk1_pb.Size = new Size(262, 274);
            RingDisk1_pb.SizeMode = PictureBoxSizeMode.Zoom;
            RingDisk1_pb.TabIndex = 0;
            RingDisk1_pb.TabStop = false;
            RingDisk1_pb.Tag = "1";
            // 
            // RingDisk3_pb
            // 
            RingDisk3_pb.BackColor = Color.Transparent;
            RingDisk3_pb.BackgroundImage = (Image)resources.GetObject("RingDisk3_pb.BackgroundImage");
            RingDisk3_pb.BackgroundImageLayout = ImageLayout.Zoom;
            RingDisk3_pb.Cursor = Cursors.Hand;
            RingDisk3_pb.Location = new Point(267, 98);
            RingDisk3_pb.Name = "RingDisk3_pb";
            RingDisk3_pb.Size = new Size(54, 83);
            RingDisk3_pb.SizeMode = PictureBoxSizeMode.Zoom;
            RingDisk3_pb.TabIndex = 2;
            RingDisk3_pb.TabStop = false;
            RingDisk3_pb.Tag = "3";
            // 
            // CheckDisks_btn
            // 
            CheckDisks_btn.BackColor = Color.FromArgb(128, 64, 0);
            CheckDisks_btn.BackgroundImage = (Image)resources.GetObject("CheckDisks_btn.BackgroundImage");
            CheckDisks_btn.Font = new Font("Viner Hand ITC", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CheckDisks_btn.ForeColor = Color.BurlyWood;
            CheckDisks_btn.Image = (Image)resources.GetObject("CheckDisks_btn.Image");
            CheckDisks_btn.ImageAlign = ContentAlignment.TopCenter;
            CheckDisks_btn.Location = new Point(255, 308);
            CheckDisks_btn.Name = "CheckDisks_btn";
            CheckDisks_btn.Size = new Size(94, 29);
            CheckDisks_btn.TabIndex = 3;
            CheckDisks_btn.Text = "LEER";
            CheckDisks_btn.UseVisualStyleBackColor = false;
            CheckDisks_btn.Click += CheckDisks_btn_Click;
            // 
            // RotationForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(589, 393);
            Controls.Add(CheckDisks_btn);
            Controls.Add(RingDisk3_pb);
            Controls.Add(RingDisk2_pb);
            Controls.Add(RingDisk1_pb);
            Name = "RotationForm";
            Text = "RotationForm";
            ((System.ComponentModel.ISupportInitialize)RingDisk2_pb).EndInit();
            ((System.ComponentModel.ISupportInitialize)RingDisk1_pb).EndInit();
            ((System.ComponentModel.ISupportInitialize)RingDisk3_pb).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox RingDisk2_pb;
        private PictureBox RingDisk1_pb;
        private PictureBox RingDisk3_pb;
        private Button CheckDisks_btn;
    }
}