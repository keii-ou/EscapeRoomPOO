namespace EscapeRoomPOO
{
    partial class FormDesafio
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDesafio));
            btnPistas = new Button();
            btnInventario = new Button();
            btnPausa = new Button();
            btnReiniciar = new Button();
            btnSalir = new Button();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            lblCronometro = new Label();
            TimerEscape = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnPistas
            // 
            btnPistas.Location = new Point(196, 536);
            btnPistas.Name = "btnPistas";
            btnPistas.Size = new Size(94, 29);
            btnPistas.TabIndex = 0;
            btnPistas.Text = "PISTAS";
            btnPistas.UseVisualStyleBackColor = true;
            // 
            // btnInventario
            // 
            btnInventario.Location = new Point(296, 536);
            btnInventario.Name = "btnInventario";
            btnInventario.Size = new Size(111, 29);
            btnInventario.TabIndex = 1;
            btnInventario.Text = "INVENTARIO";
            btnInventario.UseVisualStyleBackColor = true;
            // 
            // btnPausa
            // 
            btnPausa.Location = new Point(413, 536);
            btnPausa.Name = "btnPausa";
            btnPausa.Size = new Size(157, 29);
            btnPausa.TabIndex = 4;
            btnPausa.Text = "PAUSA/CONTINUAR";
            btnPausa.UseVisualStyleBackColor = true;
            // 
            // btnReiniciar
            // 
            btnReiniciar.Location = new Point(576, 536);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(152, 29);
            btnReiniciar.TabIndex = 5;
            btnReiniciar.Text = "REINICIAR JUEGO";
            btnReiniciar.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(734, 536);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(94, 29);
            btnSalir.TabIndex = 6;
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, -52);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1373, 757);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.BurlyWood;
            label1.Font = new Font("Palatino Linotype", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(224, 56);
            label1.Name = "label1";
            label1.Size = new Size(312, 76);
            label1.TabIndex = 8;
            label1.Text = "LA MALDICION DEL \r\nTEMPLO PERDIDO";
            // 
            // lblCronometro
            // 
            lblCronometro.AutoSize = true;
            lblCronometro.Font = new Font("Comic Sans MS", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCronometro.Location = new Point(1026, 9);
            lblCronometro.Name = "lblCronometro";
            lblCronometro.Size = new Size(165, 21);
            lblCronometro.TabIndex = 9;
            lblCronometro.Text = "TIEMPO RESTANTE ";
            // 
            // TimerEscape
            // 
            TimerEscape.Tick += TimerEscape_Tick;
            // 
            // FormDesafio
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1306, 678);
            Controls.Add(lblCronometro);
            Controls.Add(label1);
            Controls.Add(btnSalir);
            Controls.Add(btnReiniciar);
            Controls.Add(btnPausa);
            Controls.Add(btnInventario);
            Controls.Add(btnPistas);
            Controls.Add(pictureBox1);
            Name = "FormDesafio";
            Text = "FormDesafio";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnPistas;
        private Button btnInventario;
        private Button btnPausa;
        private Button btnReiniciar;
        private Button btnSalir;
        private PictureBox pictureBox1;
        private Label label1;
        private Label lblCronometro;
        private System.Windows.Forms.Timer TimerEscape;
    }
}