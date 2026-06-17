namespace EscapeRoomPOO
{
    partial class TranslationPuzzleForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TranslationPuzzleForm));
            TranlationBox = new TextBox();
            VrifyText_Lbl = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // TranlationBox
            // 
            TranlationBox.BackColor = Color.Black;
            TranlationBox.ForeColor = Color.SaddleBrown;
            TranlationBox.Location = new Point(484, 342);
            TranlationBox.Name = "TranlationBox";
            TranlationBox.Size = new Size(401, 27);
            TranlationBox.TabIndex = 0;
            // 
            // VrifyText_Lbl
            // 
            VrifyText_Lbl.BackgroundImage = (Image)resources.GetObject("VrifyText_Lbl.BackgroundImage");
            VrifyText_Lbl.BackgroundImageLayout = ImageLayout.None;
            VrifyText_Lbl.FlatStyle = FlatStyle.Flat;
            VrifyText_Lbl.Font = new Font("Viner Hand ITC", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            VrifyText_Lbl.ForeColor = Color.Linen;
            VrifyText_Lbl.ImageAlign = ContentAlignment.TopLeft;
            VrifyText_Lbl.Location = new Point(641, 429);
            VrifyText_Lbl.Name = "VrifyText_Lbl";
            VrifyText_Lbl.Size = new Size(94, 29);
            VrifyText_Lbl.TabIndex = 1;
            VrifyText_Lbl.Text = "Leer";
            VrifyText_Lbl.UseVisualStyleBackColor = true;
            VrifyText_Lbl.Click += Translate_btn_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(95, 414);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(485, 313);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // TranslationPuzzleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1188, 739);
            Controls.Add(pictureBox1);
            Controls.Add(VrifyText_Lbl);
            Controls.Add(TranlationBox);
            Name = "TranslationPuzzleForm";
            Text = "TranslationPuzzleForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox TranlationBox;
        private Button VrifyText_Lbl;
        private PictureBox pictureBox1;
    }
}