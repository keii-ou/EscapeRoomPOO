using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EscapeRoomPOO
{
    public partial class FormDesafio : Form
    {
        public FormDesafio()
        {
            InitializeComponent();
        }

        private void TimerEscape_Tick(object sender, EventArgs e)
        {
            int segundos = 0;
            int minutos = 0;    
            if (segundos > 0)
            {
                segundos--;
                lblCronometro.Text = $"Tiempo restante: {segundos} segundos";
            }
            else
            if (minutos > 0)
            {
                minutos--;
                segundos = 59;
                lblCronometro.Text = $"Tiempo restante: {minutos} minutos {segundos} segundos";
            }
            else
            {
                TimerEscape.Stop();
                MessageBox.Show("¡BOOM! ¡Se acabó el tiempo! Has perdido.", "Fin del Juego", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
                lblCronometro.Text = string.Format("{45:00}");

            }
        }
    }
}
