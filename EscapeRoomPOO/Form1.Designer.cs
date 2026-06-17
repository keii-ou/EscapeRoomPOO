namespace EscapeRoomPOO
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblHistoria = new Label();
            btnInicio = new Button();
            pictureBox1 = new PictureBox();
            btnSalida = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Calisto MT", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(447, 148);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(385, 21);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "LA MALDICION DEL TEMPLO PERDIDO:";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtitulo.Location = new Point(513, 182);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(233, 25);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "EL ULTIMO DESAFIO.";
            lblSubtitulo.Click += lblSubtitulo_Click;
            // 
            // lblHistoria
            // 
            lblHistoria.AutoSize = true;
            lblHistoria.BackColor = Color.SaddleBrown;
            lblHistoria.Font = new Font("Lucida Calligraphy", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHistoria.ForeColor = Color.NavajoWhite;
            lblHistoria.Location = new Point(134, 240);
            lblHistoria.Name = "lblHistoria";
            lblHistoria.Size = new Size(1004, 200);
            lblHistoria.TabIndex = 2;
            lblHistoria.Text = resources.GetString("lblHistoria.Text");
            // 
            // btnInicio
            // 
            btnInicio.Font = new Font("Papyrus", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInicio.Location = new Point(503, 514);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(256, 29);
            btnInicio.TabIndex = 3;
            btnInicio.Text = "¡ENTRAR AL TEMPLO!";
            btnInicio.UseVisualStyleBackColor = true;
            btnInicio.Click += btnInicio_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-71, -53);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1418, 799);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // btnSalida
            // 
            btnSalida.Font = new Font("Papyrus", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalida.Location = new Point(503, 549);
            btnSalida.Name = "btnSalida";
            btnSalida.Size = new Size(260, 29);
            btnSalida.TabIndex = 5;
            btnSalida.Text = "¡SALIR!";
            btnSalida.UseVisualStyleBackColor = true;
            btnSalida.Click += btnSalida_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1306, 680);
            Controls.Add(btnSalida);
            Controls.Add(btnInicio);
            Controls.Add(lblHistoria);
            Controls.Add(lblSubtitulo);
            Controls.Add(lblTitulo);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblHistoria;
        private Button btnInicio;
        private PictureBox pictureBox1;
        private Button btnSalida;
    }
}
