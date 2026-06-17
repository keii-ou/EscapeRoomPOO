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
    public partial class RotationForm : Form
    {

        public bool SolvedPuzzle { get; private set; } = false;

        private Dictionary<int, Image> ogImages = new Dictionary<int, Image>();
        private Dictionary<int, int> currentAngles = new Dictionary<int, int>();
        private Dictionary<int, int> correctAngles = new Dictionary<int, int>();

        public RotationForm()
        {
            InitializeComponent();

            correctAngles[1] = 0;
            correctAngles[2] = 0;
            correctAngles[3] = 0;

            ogImages[1] = RingDisk1_pb.BackgroundImage;
            ogImages[2] = RingDisk2_pb.BackgroundImage;
            ogImages[3] = RingDisk3_pb.BackgroundImage;

            RingDisk1_pb.BackgroundImage = null;
            RingDisk2_pb.BackgroundImage = null;
            RingDisk3_pb.BackgroundImage = null;

            Random rand = new Random();
            int[] starterAngles = { 90, 180, 270 };

            for (int i = 1; i <= 3; i++)
            {
                currentAngles[i] = starterAngles[rand.Next(starterAngles.Length)];
            }

            UpdateRotation(RingDisk1_pb);
            UpdateRotation(RingDisk2_pb);
            UpdateRotation(RingDisk3_pb);

            RingDisk1_pb.Click += Control_Piece_Click;
            RingDisk2_pb.Click += Control_Piece_Click;
            RingDisk3_pb.Click += Control_Piece_Click;
        }

        private void Control_Piece_Click(object sender, EventArgs e)
        {
            PictureBox clickedDisk = (PictureBox)sender;
            int DiskId = Convert.ToInt32(clickedDisk.Tag);
            currentAngles[DiskId] = (currentAngles[DiskId] + 45) % 360;
            UpdateRotation(clickedDisk);
        }

        private void UpdateRotation(PictureBox disk)
        {
            int IdDisk = Convert.ToInt32(disk.Tag);
            Image ogImage = ogImages[IdDisk];
            int angle = currentAngles[IdDisk];

            Bitmap bmp = new Bitmap(ogImage.Width, ogImage.Height);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.TranslateTransform(bmp.Width / 2f, bmp.Height / 2f);
                g.RotateTransform(angle);
                g.TranslateTransform(-bmp.Width / 2f, -bmp.Height / 2f);
                g.DrawImage(ogImage, new Point(0, 0));
            }

            if (disk.Image != null)
            {
                disk.Image.Dispose();
            }
            disk.Image = bmp;

           
        }

        private void CheckDisks_btn_Click(object sender, EventArgs e)
        {
            if (currentAngles[1] == correctAngles[1] && currentAngles[2] == correctAngles[2] && currentAngles[3] == correctAngles[3])
            {
                MessageBox.Show(GameTexts.T("msg.disks_correct"));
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
