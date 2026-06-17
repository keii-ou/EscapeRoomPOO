namespace EscapeRoomPOO
{
    partial class TirePuzzle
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TirePuzzle));
            BrazoGruapb = new PictureBox();
            TirePb = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)BrazoGruapb).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TirePb).BeginInit();
            SuspendLayout();
            // 
            // BrazoGruapb
            // 
            BrazoGruapb.BackColor = Color.Transparent;
            BrazoGruapb.BackgroundImage = (Image)resources.GetObject("BrazoGruapb.BackgroundImage");
            BrazoGruapb.BackgroundImageLayout = ImageLayout.Stretch;
            BrazoGruapb.Location = new Point(653, 91);
            BrazoGruapb.Name = "BrazoGruapb";
            BrazoGruapb.Size = new Size(243, 251);
            BrazoGruapb.TabIndex = 0;
            BrazoGruapb.TabStop = false;
            // 
            // TirePb
            // 
            TirePb.BackColor = Color.Transparent;
            TirePb.Location = new Point(347, 91);
            TirePb.Name = "TirePb";
            TirePb.Size = new Size(99, 72);
            TirePb.TabIndex = 1;
            TirePb.TabStop = false;
            // 
            // TirePuzzle
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(TirePb);
            Controls.Add(BrazoGruapb);
            KeyPreview = true;
            Name = "TirePuzzle";
            Text = "TirePuzzle";
            ((System.ComponentModel.ISupportInitialize)BrazoGruapb).EndInit();
            ((System.ComponentModel.ISupportInitialize)TirePb).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox BrazoGruapb;
        private PictureBox TirePb;
    }
}