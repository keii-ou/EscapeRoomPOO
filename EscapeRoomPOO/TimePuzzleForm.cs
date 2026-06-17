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
    public partial class TimePuzzleForm : Form
    {
        private InscriptionPuzzle ClockLogic = new InscriptionPuzzle();

        public bool SolvedPuzzle { get; private set; } = false;


        public TimePuzzleForm()
        {
            InitializeComponent();
        }

        private void ReadTime_btn_Click(object sender, EventArgs e)
        {
            int HourReceived = (int)HourNum.Value;
            int MinReceived = (int)MinNum.Value;

            if (ClockLogic.CheckTime(HourReceived, MinReceived))
            {
                MessageBox.Show(GameTexts.T("msg.time_correct"));
                SolvedPuzzle = true;
                this.Close();
            }
            else
            {
                MessageBox.Show(GameTexts.T("msg.try_again"));
            }
        }
    }
}
