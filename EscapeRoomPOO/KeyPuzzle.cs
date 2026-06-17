using System;
using System.Drawing;
using System.Windows.Forms;

namespace EscapeRoomPOO
{
    public partial class KeyPuzzle : Form
    {
        public bool PuzzleSolved { get; private set; } = false;
        private PictureBox SymbolSelected = null;
        private int CorrectPairs = 0;

        public KeyPuzzle()
        {
            InitializeComponent();
            ManageTags();
        }

        private void ManageTags()
        {
            
            pbFire.Tag = 1;
            pbWater.Tag = 2;
            pbEarth.Tag = 3;
            pbAir.Tag = 4;

            
            btnFire.Tag = 1;
            btnWater.Tag = 2;
            btnEarth.Tag = 3;
            btnAir.Tag = 4;

           
            pbFire.Click += PbSymbol_Click;
            pbWater.Click += PbSymbol_Click;
            pbEarth.Click += PbSymbol_Click;
            pbAir.Click += PbSymbol_Click;

            
            btnFire.Click += PbWord_Click;
            btnWater.Click += PbWord_Click;
            btnEarth.Click += PbWord_Click;
            btnAir.Click += PbWord_Click;
        }

        
        private void PbSymbol_Click(object sender, EventArgs e)
        {
           
             

            SymbolSelected = sender as PictureBox;

            
            if (SymbolSelected != null)
            {
                SymbolSelected.BorderStyle = BorderStyle.Fixed3D;
            }
        }

        
        private void PbWord_Click(object sender, EventArgs e)
        {
            if (SymbolSelected == null)
            {
                MessageBox.Show("Selecciona un símbolo antes de hacer clic en una palabra.");
                return;
            }

            PictureBox pbWord = sender as PictureBox;
            if (pbWord == null) return;

            if ((int)SymbolSelected.Tag == (int)pbWord.Tag)
            {
                
                SymbolSelected.BorderStyle = BorderStyle.None;
                SymbolSelected.Enabled = false;
                pbWord.Enabled = false;
                SymbolSelected = null;
                CorrectPairs++;
                CheckPuzzleSolved();
            }
            else
            {
                
                MessageBox.Show("¡Esa no es la pareja correcta! Intenta de nuevo.");
                SymbolSelected.BorderStyle = BorderStyle.None;
                SymbolSelected = null;
            }
        }

        private void CheckPuzzleSolved()
        {
            if (CorrectPairs == 4)
            {
                PuzzleSolved = true;
                MessageBox.Show("¡Has resuelto el puzzle!");
                this.Close();
            }
        }
    }
}