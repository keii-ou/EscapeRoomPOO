namespace EscapeRoomPOO
{
    partial class TimePuzzleForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TimePuzzleForm));
            ReadTime_btn = new Button();
            dosPuntos_lbl = new Label();
            HourNum = new NumericUpDown();
            MinNum = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)HourNum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)MinNum).BeginInit();
            SuspendLayout();
            // 
            // ReadTime_btn
            // 
            ReadTime_btn.BackColor = Color.Black;
            ReadTime_btn.FlatStyle = FlatStyle.Flat;
            ReadTime_btn.Font = new Font("Viner Hand ITC", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ReadTime_btn.ForeColor = Color.Black;
            ReadTime_btn.Image = (Image)resources.GetObject("ReadTime_btn.Image");
            ReadTime_btn.ImageAlign = ContentAlignment.TopCenter;
            ReadTime_btn.Location = new Point(222, 325);
            ReadTime_btn.Name = "ReadTime_btn";
            ReadTime_btn.Size = new Size(94, 29);
            ReadTime_btn.TabIndex = 1;
            ReadTime_btn.Text = "Leer";
            ReadTime_btn.UseVisualStyleBackColor = false;
            ReadTime_btn.Click += ReadTime_btn_Click;
            // 
            // dosPuntos_lbl
            // 
            dosPuntos_lbl.AutoSize = true;
            dosPuntos_lbl.BackColor = Color.Transparent;
            dosPuntos_lbl.Font = new Font("Showcard Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dosPuntos_lbl.Location = new Point(262, 304);
            dosPuntos_lbl.Name = "dosPuntos_lbl";
            dosPuntos_lbl.Size = new Size(14, 18);
            dosPuntos_lbl.TabIndex = 3;
            dosPuntos_lbl.Text = ":";
            // 
            // HourNum
            // 
            HourNum.BackColor = Color.FromArgb(128, 64, 0);
            HourNum.ForeColor = Color.WhiteSmoke;
            HourNum.Location = new Point(206, 295);
            HourNum.Name = "HourNum";
            HourNum.Size = new Size(50, 27);
            HourNum.TabIndex = 4;
            // 
            // MinNum
            // 
            MinNum.BackColor = Color.FromArgb(128, 64, 0);
            MinNum.ForeColor = SystemColors.InactiveBorder;
            MinNum.Location = new Point(282, 295);
            MinNum.Name = "MinNum";
            MinNum.Size = new Size(49, 27);
            MinNum.TabIndex = 5;
            // 
            // TimePuzzleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(536, 413);
            Controls.Add(MinNum);
            Controls.Add(HourNum);
            Controls.Add(dosPuntos_lbl);
            Controls.Add(ReadTime_btn);
            Name = "TimePuzzleForm";
            Text = "TimePuzzleForm";
            ((System.ComponentModel.ISupportInitialize)HourNum).EndInit();
            ((System.ComponentModel.ISupportInitialize)MinNum).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button ReadTime_btn;
        private Label dosPuntos_lbl;
        private NumericUpDown HourNum;
        private NumericUpDown MinNum;
    }
}