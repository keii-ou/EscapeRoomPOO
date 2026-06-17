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
    public partial class TranslationPuzzleForm : Form
    {
        private TranslationPuzzle PuzzleLogic = new TranslationPuzzle();
        public bool SolvedPuzzle { get; private set; } = false;
        public TranslationPuzzleForm()
        {
            InitializeComponent();
        }

        private void Translate_btn_Click(object sender, EventArgs e)
        {
            if (PuzzleLogic.TranslationAttempt(TranlationBox.Text.Trim()))
            {
                MessageBox.Show(GameTexts.T("msg.translation_correct"));
                SolvedPuzzle = true;
                this.Close();
            }
            else
            {
                MessageBox.Show(GameTexts.T("msg.translation_wrong"));
            }
        }
    }
}
