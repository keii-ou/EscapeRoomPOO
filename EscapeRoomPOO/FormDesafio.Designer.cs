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
            btnInventario = new Button();
            btnPausa = new Button();
            btnReiniciar = new Button();
            btnSalir = new Button();
            label1 = new Label();
            lblCronometro = new Label();
            TimerEscape = new System.Windows.Forms.Timer(components);
            txtGameLog = new RichTextBox();
            RotPuzzle_pb = new PictureBox();
            toolTip1 = new ToolTip(components);
            TorPuzzle_pb = new PictureBox();
            TranslatPuzzle_pb = new PictureBox();
            hiddenPuzzle_pb = new PictureBox();
            doorPuzzle_pb = new PictureBox();
            TimePuzzle_pb = new PictureBox();
            PiedraRosetta_pb = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)RotPuzzle_pb).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TorPuzzle_pb).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TranslatPuzzle_pb).BeginInit();
            ((System.ComponentModel.ISupportInitialize)hiddenPuzzle_pb).BeginInit();
            ((System.ComponentModel.ISupportInitialize)doorPuzzle_pb).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TimePuzzle_pb).BeginInit();
            ((System.ComponentModel.ISupportInitialize)PiedraRosetta_pb).BeginInit();
            SuspendLayout();
            // 
            // btnInventario
            // 
            btnInventario.Location = new Point(21, 611);
            btnInventario.Name = "btnInventario";
            btnInventario.Size = new Size(111, 29);
            btnInventario.TabIndex = 1;
            btnInventario.Text = "INVENTARIO";
            btnInventario.UseVisualStyleBackColor = true;
            btnInventario.Click += btnInventario_Click;
            // 
            // btnPausa
            // 
            btnPausa.Location = new Point(138, 611);
            btnPausa.Name = "btnPausa";
            btnPausa.Size = new Size(157, 29);
            btnPausa.TabIndex = 4;
            btnPausa.Text = "PAUSA/CONTINUAR";
            btnPausa.UseVisualStyleBackColor = true;
            btnPausa.Click += btnPausa_Click;
            // 
            // btnReiniciar
            // 
            btnReiniciar.Location = new Point(301, 611);
            btnReiniciar.Name = "btnReiniciar";
            btnReiniciar.Size = new Size(152, 29);
            btnReiniciar.TabIndex = 5;
            btnReiniciar.Text = "REINICIAR JUEGO";
            btnReiniciar.UseVisualStyleBackColor = true;
            btnReiniciar.Click += btnReiniciar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(459, 611);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(94, 29);
            btnSalir.TabIndex = 6;
            btnSalir.Text = "SALIR";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.BurlyWood;
            label1.Font = new Font("Palatino Linotype", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(85, 9);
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
            // txtGameLog
            // 
            txtGameLog.BackColor = Color.Black;
            txtGameLog.ForeColor = Color.SaddleBrown;
            txtGameLog.Location = new Point(921, 445);
            txtGameLog.Name = "txtGameLog";
            txtGameLog.Size = new Size(373, 204);
            txtGameLog.TabIndex = 10;
            txtGameLog.Text = "";
            // 
            // RotPuzzle_pb
            // 
            RotPuzzle_pb.BackColor = Color.Transparent;
            RotPuzzle_pb.Location = new Point(551, 269);
            RotPuzzle_pb.Name = "RotPuzzle_pb";
            RotPuzzle_pb.Size = new Size(86, 101);
            RotPuzzle_pb.TabIndex = 11;
            RotPuzzle_pb.TabStop = false;
            toolTip1.SetToolTip(RotPuzzle_pb, "Esos discos se ven interesantes.");
            RotPuzzle_pb.Click += RotPuzzle_pb_Click;
            // 
            // TorPuzzle_pb
            // 
            TorPuzzle_pb.BackColor = Color.Transparent;
            TorPuzzle_pb.BackgroundImageLayout = ImageLayout.None;
            TorPuzzle_pb.Location = new Point(1026, 208);
            TorPuzzle_pb.Name = "TorPuzzle_pb";
            TorPuzzle_pb.Size = new Size(149, 121);
            TorPuzzle_pb.TabIndex = 12;
            TorPuzzle_pb.TabStop = false;
            toolTip1.SetToolTip(TorPuzzle_pb, "Las antorchas parpadean raro, devería revisarlas");
            TorPuzzle_pb.Click += TorPuzzle_pb_Click;
            // 
            // TranslatPuzzle_pb
            // 
            TranslatPuzzle_pb.BackColor = Color.Transparent;
            TranslatPuzzle_pb.Location = new Point(242, 248);
            TranslatPuzzle_pb.Name = "TranslatPuzzle_pb";
            TranslatPuzzle_pb.Size = new Size(249, 123);
            TranslatPuzzle_pb.TabIndex = 14;
            TranslatPuzzle_pb.TabStop = false;
            toolTip1.SetToolTip(TranslatPuzzle_pb, "Creo que esto dice algo..pero cómo lo puedo decifrar?");
            TranslatPuzzle_pb.Click += TranslatPuzzle_pb_Click;
            // 
            // hiddenPuzzle_pb
            // 
            hiddenPuzzle_pb.BackColor = Color.Transparent;
            hiddenPuzzle_pb.Location = new Point(151, 445);
            hiddenPuzzle_pb.Name = "hiddenPuzzle_pb";
            hiddenPuzzle_pb.Size = new Size(177, 104);
            hiddenPuzzle_pb.TabIndex = 15;
            hiddenPuzzle_pb.TabStop = false;
            toolTip1.SetToolTip(hiddenPuzzle_pb, "Qué es esto?");
            hiddenPuzzle_pb.Click += hiddenPuzzle_pb_Click;
            // 
            // doorPuzzle_pb
            // 
            doorPuzzle_pb.BackColor = Color.Transparent;
            doorPuzzle_pb.Location = new Point(737, 259);
            doorPuzzle_pb.Name = "doorPuzzle_pb";
            doorPuzzle_pb.Size = new Size(125, 133);
            doorPuzzle_pb.TabIndex = 16;
            doorPuzzle_pb.TabStop = false;
            toolTip1.SetToolTip(doorPuzzle_pb, "Esa debe ser la puerta para salir, que hay en ella?");
            doorPuzzle_pb.Click += doorPuzzle_pb_Click;
            // 
            // TimePuzzle_pb
            // 
            TimePuzzle_pb.BackColor = Color.Transparent;
            TimePuzzle_pb.Location = new Point(886, 123);
            TimePuzzle_pb.Name = "TimePuzzle_pb";
            TimePuzzle_pb.Size = new Size(120, 287);
            TimePuzzle_pb.TabIndex = 19;
            TimePuzzle_pb.TabStop = false;
            toolTip1.SetToolTip(TimePuzzle_pb, "Esa debe ser la puerta para salir, que hay en ella?");
            TimePuzzle_pb.Click += TimePuzzle_pb_Click;
            // 
            // PiedraRosetta_pb
            // 
            PiedraRosetta_pb.BackColor = Color.Transparent;
            PiedraRosetta_pb.BackgroundImage = (Image)resources.GetObject("PiedraRosetta_pb.BackgroundImage");
            PiedraRosetta_pb.BackgroundImageLayout = ImageLayout.Zoom;
            PiedraRosetta_pb.Location = new Point(551, 424);
            PiedraRosetta_pb.Margin = new Padding(3, 4, 3, 4);
            PiedraRosetta_pb.Name = "PiedraRosetta_pb";
            PiedraRosetta_pb.Size = new Size(230, 151);
            PiedraRosetta_pb.TabIndex = 20;
            PiedraRosetta_pb.TabStop = false;
            // 
            // FormDesafio
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1306, 677);
            Controls.Add(PiedraRosetta_pb);
            Controls.Add(TimePuzzle_pb);
            Controls.Add(doorPuzzle_pb);
            Controls.Add(hiddenPuzzle_pb);
            Controls.Add(TranslatPuzzle_pb);
            Controls.Add(TorPuzzle_pb);
            Controls.Add(RotPuzzle_pb);
            Controls.Add(txtGameLog);
            Controls.Add(lblCronometro);
            Controls.Add(label1);
            Controls.Add(btnSalir);
            Controls.Add(btnReiniciar);
            Controls.Add(btnPausa);
            Controls.Add(btnInventario);
            Name = "FormDesafio";
            Text = " ";
            ((System.ComponentModel.ISupportInitialize)RotPuzzle_pb).EndInit();
            ((System.ComponentModel.ISupportInitialize)TorPuzzle_pb).EndInit();
            ((System.ComponentModel.ISupportInitialize)TranslatPuzzle_pb).EndInit();
            ((System.ComponentModel.ISupportInitialize)hiddenPuzzle_pb).EndInit();
            ((System.ComponentModel.ISupportInitialize)doorPuzzle_pb).EndInit();
            ((System.ComponentModel.ISupportInitialize)TimePuzzle_pb).EndInit();
            ((System.ComponentModel.ISupportInitialize)PiedraRosetta_pb).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnInventario;
        private Button btnPausa;
        private Button btnReiniciar;
        private Button btnSalir;
        private Label label1;
        private Label lblCronometro;
        private System.Windows.Forms.Timer TimerEscape;
        private RichTextBox txtGameLog;
        private PictureBox RotPuzzle_pb;
        private ToolTip toolTip1;
        private PictureBox TorPuzzle_pb;
        private PictureBox TranslatPuzzle_pb;
        private PictureBox hiddenPuzzle_pb;
        private PictureBox doorPuzzle_pb;
        private PictureBox TimePuzzle_pb;
        private PictureBox PiedraRosetta_pb;
    }
}