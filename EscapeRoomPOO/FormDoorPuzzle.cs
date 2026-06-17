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
    public partial class FormDoorPuzzle : Form
    {
        private List<int> correctOrder = new List<int> { 1, 3, 2, 5, 4 };
        private List<int> userOrder = new List<int>();

        public bool SolvedPuzzle { get; private set; } = false;


        public FormDoorPuzzle()
        {
            InitializeComponent();
            FireButton_pb.Tag = 1;
            TimeButton_pb.Tag = 2;
            DiskButton_pb.Tag = 3;
            TranslateButton_pb.Tag = 4;
            HiddenButton_pb.Tag = 5;

            FireButton_pb.Click += Button_Click;
            TimeButton_pb.Click += Button_Click;
            DiskButton_pb.Click += Button_Click;
            TranslateButton_pb.Click += Button_Click;
            HiddenButton_pb.Click += Button_Click;
        }

        private void Button_Click(object sender, EventArgs e)
        {
            PictureBox clickedButton = sender as PictureBox;
            int buttonId = (int)clickedButton.Tag;
            userOrder.Add(buttonId);
            clickedButton.Enabled = false;

            int currentIndex = userOrder.Count - 1;
            if(userOrder[currentIndex] != correctOrder[currentIndex])
            {
                MessageBox.Show(GameTexts.T("msg.wrong_order"));
                ResetButtons();
                userOrder.Clear();
            }
            else if(userOrder.Count == correctOrder.Count)
            {
                MessageBox.Show(GameTexts.T("msg.door_open"));
                SolvedPuzzle = true;
                this.Close();
            }

        }

        private void ResetButtons()
        {
            FireButton_pb.Enabled = true;
            TimeButton_pb.Enabled = true;
            DiskButton_pb.Enabled = true;
            TranslateButton_pb.Enabled = true;
            HiddenButton_pb.Enabled = true;
        }
    }
}
