namespace EscapeRoomPOO
{
    partial class FormDoorPuzzle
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDoorPuzzle));
            FireButton_pb = new PictureBox();
            TimeButton_pb = new PictureBox();
            DiskButton_pb = new PictureBox();
            TranslateButton_pb = new PictureBox();
            HiddenButton_pb = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)FireButton_pb).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TimeButton_pb).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DiskButton_pb).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TranslateButton_pb).BeginInit();
            ((System.ComponentModel.ISupportInitialize)HiddenButton_pb).BeginInit();
            SuspendLayout();
            // 
            // FireButton_pb
            // 
            FireButton_pb.BackColor = Color.Transparent;
            FireButton_pb.Location = new Point(292, 104);
            FireButton_pb.Name = "FireButton_pb";
            FireButton_pb.Size = new Size(51, 50);
            FireButton_pb.TabIndex = 0;
            FireButton_pb.TabStop = false;
            FireButton_pb.Tag = "1";
            // 
            // TimeButton_pb
            // 
            TimeButton_pb.BackColor = Color.Transparent;
            TimeButton_pb.Location = new Point(292, 151);
            TimeButton_pb.Name = "TimeButton_pb";
            TimeButton_pb.Size = new Size(51, 50);
            TimeButton_pb.TabIndex = 1;
            TimeButton_pb.TabStop = false;
            TimeButton_pb.Tag = "2";
            // 
            // DiskButton_pb
            // 
            DiskButton_pb.BackColor = Color.Transparent;
            DiskButton_pb.Location = new Point(295, 200);
            DiskButton_pb.Name = "DiskButton_pb";
            DiskButton_pb.Size = new Size(51, 50);
            DiskButton_pb.TabIndex = 2;
            DiskButton_pb.TabStop = false;
            DiskButton_pb.Tag = "3";
            // 
            // TranslateButton_pb
            // 
            TranslateButton_pb.BackColor = Color.Transparent;
            TranslateButton_pb.Location = new Point(292, 256);
            TranslateButton_pb.Name = "TranslateButton_pb";
            TranslateButton_pb.Size = new Size(51, 50);
            TranslateButton_pb.TabIndex = 3;
            TranslateButton_pb.TabStop = false;
            TranslateButton_pb.Tag = "4";
            // 
            // HiddenButton_pb
            // 
            HiddenButton_pb.BackColor = Color.Transparent;
            HiddenButton_pb.Location = new Point(292, 303);
            HiddenButton_pb.Name = "HiddenButton_pb";
            HiddenButton_pb.Size = new Size(51, 50);
            HiddenButton_pb.TabIndex = 4;
            HiddenButton_pb.TabStop = false;
            HiddenButton_pb.Tag = "5";
            // 
            // FormDoorPuzzle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(641, 450);
            Controls.Add(HiddenButton_pb);
            Controls.Add(TranslateButton_pb);
            Controls.Add(DiskButton_pb);
            Controls.Add(TimeButton_pb);
            Controls.Add(FireButton_pb);
            Name = "FormDoorPuzzle";
            Text = "FormDoorPuzzle";
            ((System.ComponentModel.ISupportInitialize)FireButton_pb).EndInit();
            ((System.ComponentModel.ISupportInitialize)TimeButton_pb).EndInit();
            ((System.ComponentModel.ISupportInitialize)DiskButton_pb).EndInit();
            ((System.ComponentModel.ISupportInitialize)TranslateButton_pb).EndInit();
            ((System.ComponentModel.ISupportInitialize)HiddenButton_pb).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox FireButton_pb;
        private PictureBox TimeButton_pb;
        private PictureBox DiskButton_pb;
        private PictureBox TranslateButton_pb;
        private PictureBox HiddenButton_pb;
    }
}