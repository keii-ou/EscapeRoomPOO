using System;
using System.Drawing;
using System.Windows.Forms;

namespace EscapeRoomPOO
{
    public partial class TirePuzzle : Form
    {
        
        public bool PuzzleSolved { get; private set; } = false;

      
        private const int VelocidadMovimiento = 8;

        public TirePuzzle()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += TirePuzzle_KeyDown;
        }

       
        private void TirePuzzle_KeyDown(object sender, KeyEventArgs e)
        {

            switch (e.KeyCode)
            {
                case Keys.Left:
                case Keys.A:
                    BrazoGruapb.Left -= VelocidadMovimiento;
                    break;

                case Keys.Right:
                case Keys.D:
                    BrazoGruapb.Left += VelocidadMovimiento;
                    break;

                case Keys.Up:
                case Keys.W:
                    BrazoGruapb.Top -= VelocidadMovimiento;
                    break;

                case Keys.Down:
                case Keys.S:
                    BrazoGruapb.Top += VelocidadMovimiento;
                    break;
            }

            BrazoGruapb.Left = Math.Max(0, Math.Min(BrazoGruapb.Left,
                          this.ClientSize.Width - BrazoGruapb.Width));
            BrazoGruapb.Top = Math.Max(0, Math.Min(BrazoGruapb.Top,
                               this.ClientSize.Height - BrazoGruapb.Height));

            VerificarContacto();
        }

        private void VerificarContacto()
        {
           
            if (BrazoGruapb.Bounds.IntersectsWith(TirePb.Bounds))
            {
                PuzzleSolved = true;
                MessageBox.Show(
                    GameTexts.T("msg.tire_recovered"),
                    GameTexts.T("title.tire_recovered"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                this.Close();
            }
        }
    }
}
