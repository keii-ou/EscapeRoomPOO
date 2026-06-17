namespace EscapeRoomPOO
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            FormDesafio desafio = new FormDesafio();
            desafio.Show();
            this.Hide();
        }

        private void btnSalida_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
                GameTexts.T("msg.exit_confirm"),
                GameTexts.T("title.confirm_exit"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void lblSubtitulo_Click(object sender, EventArgs e)
        {
        }
    }
}
