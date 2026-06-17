namespace EscapeRoomPOO
{
    partial class GasolinePuzzle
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GasolinePuzzle));
            btnValve1 = new Button();
            btnValve2 = new Button();
            btnValve3 = new Button();
            btnValve4 = new Button();
            SuspendLayout();
            // 
            // btnValve1
            // 
            btnValve1.Location = new Point(240, 172);
            btnValve1.Name = "btnValve1";
            btnValve1.Size = new Size(57, 27);
            btnValve1.TabIndex = 0;
            btnValve1.UseVisualStyleBackColor = true;
            btnValve1.Click += btnValve1_Click_1;
            // 
            // btnValve2
            // 
            btnValve2.Location = new Point(325, 172);
            btnValve2.Name = "btnValve2";
            btnValve2.Size = new Size(57, 27);
            btnValve2.TabIndex = 1;
            btnValve2.UseVisualStyleBackColor = true;
            btnValve2.Click += btnValve2_Click_1;
            // 
            // btnValve3
            // 
            btnValve3.Location = new Point(412, 172);
            btnValve3.Name = "btnValve3";
            btnValve3.Size = new Size(57, 27);
            btnValve3.TabIndex = 2;
            btnValve3.UseVisualStyleBackColor = true;
            btnValve3.Click += btnValve3_Click_1;
            // 
            // btnValve4
            // 
            btnValve4.Location = new Point(499, 172);
            btnValve4.Name = "btnValve4";
            btnValve4.Size = new Size(57, 27);
            btnValve4.TabIndex = 3;
            btnValve4.UseVisualStyleBackColor = true;
            btnValve4.Click += btnValve4_Click_1;
            // 
            // GasolinePuzzle
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnValve4);
            Controls.Add(btnValve3);
            Controls.Add(btnValve2);
            Controls.Add(btnValve1);
            ForeColor = SystemColors.ControlText;
            Name = "GasolinePuzzle";
            Text = "GasolinePuzzle";
            ResumeLayout(false);
        }

        #endregion

        private Button btnValve1;
        private Button btnValve2;
        private Button btnValve3;
        private Button btnValve4;
    }
}