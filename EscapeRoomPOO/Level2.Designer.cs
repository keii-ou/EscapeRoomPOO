namespace EscapeRoomPOO
{
    partial class Level2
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
            components = new System.ComponentModel.Container();
            btnUp = new Button();
            btnDown = new Button();
            btnRight = new Button();
            btnLeft = new Button();
            pbJeep = new PictureBox();
            pbTire = new PictureBox();
            pbKey = new PictureBox();
            pbGasoline = new PictureBox();
            txtGameLog = new RichTextBox();
            btnSalir = new Button();
            btnReiniciar = new Button();
            btnPausa = new Button();
            btnInventario = new Button();
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)pbJeep).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbTire).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbKey).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbGasoline).BeginInit();
            SuspendLayout();
            // 
            // btnUp
            // 
            btnUp.Location = new Point(564, 341);
            btnUp.Name = "btnUp";
            btnUp.Size = new Size(56, 44);
            btnUp.TabIndex = 0;
            btnUp.UseVisualStyleBackColor = true;
            btnUp.Click += btnUp_Click;
            // 
            // btnDown
            // 
            btnDown.Location = new Point(564, 407);
            btnDown.Name = "btnDown";
            btnDown.Size = new Size(56, 44);
            btnDown.TabIndex = 1;
            btnDown.UseVisualStyleBackColor = true;
            btnDown.Click += btnDown_Click;
            // 
            // btnRight
            // 
            btnRight.Location = new Point(646, 380);
            btnRight.Name = "btnRight";
            btnRight.Size = new Size(56, 44);
            btnRight.TabIndex = 2;
            btnRight.UseVisualStyleBackColor = true;
            btnRight.Click += btnRight_Click;
            // 
            // btnLeft
            // 
            btnLeft.Location = new Point(482, 380);
            btnLeft.Name = "btnLeft";
            btnLeft.Size = new Size(56, 44);
            btnLeft.TabIndex = 3;
            btnLeft.UseVisualStyleBackColor = true;
            btnLeft.Click += btnLeft_Click;
            // 
            // pbJeep
            // 
            pbJeep.BackColor = Color.Transparent;
            pbJeep.Location = new Point(722, 181);
            pbJeep.Name = "pbJeep";
            pbJeep.Size = new Size(298, 183);
            pbJeep.TabIndex = 4;
            pbJeep.TabStop = false;
            toolTip1.SetToolTip(pbJeep, "Una camioneta! Parece que funciona...pero faltan algunas piezas, ¿Dóne estarán?");
            pbJeep.Click += pbJeep_Click_1;
            // 
            // pbTire
            // 
            pbTire.BackColor = Color.Transparent;
            pbTire.Location = new Point(576, 29);
            pbTire.Name = "pbTire";
            pbTire.Size = new Size(245, 154);
            pbTire.TabIndex = 5;
            pbTire.TabStop = false;
            toolTip1.SetToolTip(pbTire, "Un neumático allá arriba..¿Cómo lo puedo bajar?");
            pbTire.Click += pbTire_Click_1;
            // 
            // pbKey
            // 
            pbKey.BackColor = Color.Transparent;
            pbKey.Location = new Point(1033, 29);
            pbKey.Name = "pbKey";
            pbKey.Size = new Size(192, 130);
            pbKey.TabIndex = 6;
            pbKey.TabStop = false;
            toolTip1.SetToolTip(pbKey, "Quizás hay algo que me pueda ayudar aquí adentro...");
            pbKey.Click += pbKey_Click_1;
            // 
            // pbGasoline
            // 
            pbGasoline.BackColor = Color.Transparent;
            pbGasoline.Location = new Point(944, 309);
            pbGasoline.Name = "pbGasoline";
            pbGasoline.Size = new Size(119, 100);
            pbGasoline.TabIndex = 7;
            pbGasoline.TabStop = false;
            toolTip1.SetToolTip(pbGasoline, "¿Eso es un bote de gasolina? ¿Cómo lo saco?");
            pbGasoline.Click += pbGasoline_Click_1;
            // 
            // txtGameLog
            // 
            txtGameLog.BackColor = Color.Black;
            txtGameLog.ForeColor = Color.SaddleBrown;
            txtGameLog.Location = new Point(588, 478);
            txtGameLog.Name = "txtGameLog";
            txtGameLog.Size = new Size(422, 85);
            txtGameLog.TabIndex = 15;
            txtGameLog.Text = "";
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(383, 522);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(94, 29);
            btnSalir.TabIndex = 14;
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // btnReiniciar
            // 
            btnReiniciar.Location = new Point(225, 522);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(152, 29);
            btnReiniciar.TabIndex = 13;
            btnReiniciar.Text = "REINICIAR JUEGO";
            btnReiniciar.UseVisualStyleBackColor = true;
            // 
            // btnPausa
            // 
            btnPausa.Location = new Point(336, 487);
            btnPausa.Name = "btnPausa";
            btnPausa.Size = new Size(157, 29);
            btnPausa.TabIndex = 12;
            btnPausa.Text = "PAUSA/CONTINUAR";
            btnPausa.UseVisualStyleBackColor = true;
            btnPausa.Click += btnPausa_Click;
            // 
            // btnInventario
            // 
            btnInventario.Location = new Point(219, 487);
            btnInventario.Name = "btnInventario";
            btnInventario.Size = new Size(111, 29);
            btnInventario.TabIndex = 11;
            btnInventario.Text = "INVENTARIO";
            btnInventario.UseVisualStyleBackColor = true;
            btnInventario.Click += btnInventario_Click_1;
            // 
            // Level2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.fondoLlanta;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1252, 618);
            Controls.Add(txtGameLog);
            Controls.Add(btnSalir);
            Controls.Add(btnReiniciar);
            Controls.Add(btnPausa);
            Controls.Add(btnInventario);
            Controls.Add(pbGasoline);
            Controls.Add(pbKey);
            Controls.Add(pbTire);
            Controls.Add(pbJeep);
            Controls.Add(btnLeft);
            Controls.Add(btnRight);
            Controls.Add(btnDown);
            Controls.Add(btnUp);
            Name = "Level2";
            Text = "Level2";
            ((System.ComponentModel.ISupportInitialize)pbJeep).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbTire).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbKey).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbGasoline).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnUp;
        private Button btnDown;
        private Button btnRight;
        private Button btnLeft;
        private PictureBox pbJeep;
        private PictureBox pbTire;
        private PictureBox pbKey;
        private PictureBox pbGasoline;
        private RichTextBox txtGameLog;
        private Button btnSalir;
        private Button btnReiniciar;
        private Button btnPausa;
        private Button btnInventario;
        private ToolTip toolTip1;
    }
}