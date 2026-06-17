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
    public partial class GasolinePuzzle : Form
    {
        public bool PuzzleSolved { get; private set; } = false;

        public GasolinePuzzle()
        {
            InitializeComponent();
            Updatevalves();
        }

        
        private bool valve1 = false;
        private bool valve2 = false;
        private bool valve3 = false;
        private bool valve4 = false;

       
        private void btnValve1_Click(object sender, EventArgs e)
        {
            valve1 = !valve1;
            valve2 = !valve2;
            VerifyPuzzle();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            btnValve1_Click(sender, e);
        }

        private void btnValve1_Click_1(object sender, EventArgs e)
        {
            btnValve1_Click(sender, e);
        }

       
        private void btnValve2_Click(object sender, EventArgs e)
        {
            valve1 = !valve1;
            valve2 = !valve2;
            valve3 = !valve3;
            VerifyPuzzle();
        }

        private void btnValve2_Click_1(object sender, EventArgs e)
        {
            btnValve2_Click(sender, e);
        }

        
        private void btnValve3_Click(object sender, EventArgs e)
        {
            valve2 = !valve2;
            valve3 = !valve3;
            valve4 = !valve4;
            VerifyPuzzle();
        }

        private void btnValve3_Click_1(object sender, EventArgs e)
        {
            btnValve3_Click(sender, e);
        }

        
        private void btnValve4_Click(object sender, EventArgs e)
        {
            valve3 = !valve3;
            valve4 = !valve4;
            VerifyPuzzle();
        }

        private void btnValve4_Click_1(object sender, EventArgs e)
        {
            btnValve4_Click(sender, e);
        }

        private void Updatevalves()
        {
            btnValve1.BackColor = valve1 ? Color.Green : Color.Red;
            btnValve1.Text = valve1 ? GameTexts.T("label.open") : GameTexts.T("label.closed");
            btnValve2.BackColor = valve2 ? Color.Green : Color.Red;
            btnValve2.Text = valve2 ? GameTexts.T("label.open") : GameTexts.T("label.closed");
            btnValve3.BackColor = valve3 ? Color.Green : Color.Red;
            btnValve3.Text = valve3 ? GameTexts.T("label.open") : GameTexts.T("label.closed");
            btnValve4.BackColor = valve4 ? Color.Green : Color.Red;
            btnValve4.Text = valve4 ? GameTexts.T("label.open") : GameTexts.T("label.closed");
        }

        private void VerifyPuzzle()
        {
            Updatevalves();
            if (valve1 && valve2 && valve3 && valve4)
            {
                PuzzleSolved = true;
                MessageBox.Show(GameTexts.T("msg.gasoline_opened"), GameTexts.T("title.take_gasoline"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }
    }
}
