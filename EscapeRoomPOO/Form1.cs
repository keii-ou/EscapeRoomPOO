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
            desafio.ShowDialog();
            this.Close();

        }

        private void btnSalida_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show(
        "¿Está seguro de que desea salir? Se perderá todo su progreso no guardado.",
        "Confirmar Salida",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning);
            if (resultado == DialogResult.Yes)
            {
                Application.Exit(); 
            }
        }
    }
}
