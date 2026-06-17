using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EscapeRoomPOO
{
    public partial class FormTorches : Form
    {
        private List<int> correctPattern = new List<int> { 2, 4, 1, 3 };
        private List<int> userPattern = new List<int>();

        public bool SolvedPuzzle { get; private set; } = false;
        private bool isChecking = false;

        public FormTorches()
        {
            InitializeComponent();
            ClickArea1.Tag = 1;
            ClickArea2.Tag = 2;
            ClickArea3.Tag = 3;
            ClickArea4.Tag = 4;

        }

        private async void FormTorches_Shown(object sender, EventArgs e)
        {
            await Task.Delay(1000);
            await ShowExtinctionPattern();
        }

        private async Task ShowExtinctionPattern()
        {
            isChecking = false;
            userPattern.Clear();
            ResetTorches(true);
            this.Refresh();

            await Task.Delay(1000);
            foreach (int id in correctPattern)
            {
                Control Fire = this.Controls.Find("picFire" + id, true).FirstOrDefault();
                if (Fire != null)
                {
                    Fire.Visible = false;
                    this.Refresh();
                    await Task.Delay(800);

                    Fire.Visible = true;
                    this.Refresh();
                    await Task.Delay(300);
                }
            }

            isChecking = true;

        }

        private void ClickArea_Click(object sender, EventArgs e)
        {


            if (!isChecking) return;
            {
                PictureBox ClickedArea = (PictureBox)sender;
                int id = int.Parse(ClickedArea.Tag.ToString());

                ValidateClick(id);
            }
        }



        private void ValidateClick(int id)
        {
            userPattern.Add(id);
            int currentIndex = userPattern.Count - 1;

            if (userPattern[currentIndex] != correctPattern[currentIndex])
            {
                MessageBox.Show(GameTexts.T("msg.pattern_wrong"));
                _ = ShowExtinctionPattern();
                return;
            }

            Control Fire = this.Controls.Find("picFire" + id, true).FirstOrDefault();
            if (Fire != null)
            {
                Fire.Visible = false;
            }

            if (userPattern.Count == correctPattern.Count)
            {
                SolvedPuzzle = true;
                MessageBox.Show(GameTexts.T("msg.torches_solved"));

                this.Close();
            }
        }

        private void ResetTorches(bool visible)
        {
            for (int i = 1; i < 4; i++)
            {
                Control Fire = this.Controls.Find("picFire" + i, true).FirstOrDefault();
                if (Fire != null)
                {
                    Fire.Visible = visible;
                }
            }
        }


    }
}
