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
    public partial class Level2 : Form
    {
        bool GamePaused = false;
        private Jungle myMap = new Jungle();
        List<InventoryItem> myItems = new List<InventoryItem>();

        public Level2()
        {
            InitializeComponent();
            UpdateBg();
        }

        private void btnInventario_Click(object sender, EventArgs e)
        {
            WriteInLog("MOCHILA: ", Color.Cyan);
            if (myItems.Count == 0)
            {
                WriteInLog("Tu mochila está vacía.", Color.Cyan);
            }
            else
            {
                foreach (var item in myItems)
                {
                    WriteInLog($"- {item.Name}", Color.Cyan);
                }
            }
        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            myMap.MoveNorth();
            UpdateBg();
        }
        private void btnDown_Click(object sender, EventArgs e)
        {
            myMap.MoveSouth();
            UpdateBg();
        }
        private void btnLeft_Click(object sender, EventArgs e)
        {
            myMap.MoveWest();
            UpdateBg();
        }
        private void btnRight_Click(object sender, EventArgs e)
        {
            myMap.MoveEast();
            UpdateBg();
        }


        private void pbJeep_Click(object sender, EventArgs e)
        {
            if (myItems.Any(item => item.Name == "Llanta de repuesto") &&
                myItems.Any(item => item.Name == "Galón de Gasolina") &&
                myItems.Any(item => item.Name == "Llave del Jeep"))
            {
                WriteInLog("¡Felicidades! Has reunido todos los objetos necesarios y has escapado de la jungla.", Color.Green);
                MessageBox.Show(GameTexts.T("msg.game_won"), GameTexts.T("title.victory"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                WriteInLog("Aún te faltan objetos para escapar. Sigue explorando la jungla.", Color.Red);
            }
        }

        private void btnInventario_Click_1(object sender, EventArgs e)
        {
            WriteInLog("MOCHILA: ", Color.Cyan);
            if (myItems.Count == 0)
            {
                WriteInLog("Tu mochila está vacía.", Color.Cyan);
            }
            else
            {
                foreach (var item in myItems)
                {
                    WriteInLog($"- {item.Name}", Color.Cyan);
                }
            }
        }

        //MÉTODOS
        private void PickUpitem(int id, string name)
        {
            InventoryItem newItem = new InventoryItem(name, id);
            myItems.Add(newItem);

            WriteInLog("-------------------------", Color.SandyBrown);
            WriteInLog($"Has recogido: {name}", Color.SandyBrown);
            WriteInLog("-------------------------", Color.SandyBrown);
        }

        private void WriteInLog(string message, Color color)
        {
            message = GameTexts.Log(message);
            txtGameLog.SelectionStart = txtGameLog.TextLength;
            txtGameLog.SelectionLength = 0;
            txtGameLog.SelectionColor = color;

            txtGameLog.AppendText($"---{message}{Environment.NewLine}---");
            txtGameLog.ScrollToCaret();
        }

        private void UpdateBg()
        {
            string scene = myMap.GetPosition();


            pbJeep.Enabled = false;
            pbTire.Enabled = false;
            pbGasoline.Enabled = false;
            pbKey.Enabled = true;

            this.BackgroundImageLayout = ImageLayout.Stretch;
            switch (scene)
            {
                case "Jungle Center":
                    this.BackgroundImage = Properties.Resources.fondoPrueba;
                    break;

                case "Parked jeep":
                    this.BackgroundImage = Properties.Resources.fondoJeep;
                    pbJeep.Enabled = true;
                    break;

                case "Tire Scene":
                    this.BackgroundImage = Properties.Resources.fondoLlanta;
                    pbTire.Enabled = true;
                    break;

                case "Gasoline Scene":
                    this.BackgroundImage = Properties.Resources.fondoGasolina;
                    pbGasoline.Enabled = true;
                    break;

                case "Key Scene":
                    this.BackgroundImage = Properties.Resources.fondoLlaves;
                    pbKey.Enabled = true;
                    break;
            }

            this.Invalidate();
            this.Update();
        }

        private void btnPausa_Click(object sender, EventArgs e)
        {
            GamePaused = !GamePaused;

            if (GamePaused)
            {

                btnPausa.Text = GameTexts.T("resume");
                btnPausa.BackColor = Color.Gold;
                AlternateGameState(false);
                WriteInLog("----JUEGO EN PAUSA----.", Color.Red);

            }

            else
            {

                btnPausa.Text = GameTexts.T("pause_short");
                btnPausa.BackColor = Color.White;
                AlternateGameState(true);
                WriteInLog("----JUEGO REANUDADO----.", Color.Green);
            }
        }

        private void AlternateGameState(bool Active)
        {
            Color colorMenuButtons = Active ? Color.White : Color.DimGray;


            btnInventario.Enabled = Active;
            btnInventario.BackColor = colorMenuButtons;

            foreach (Control c in this.Controls)
            {
                if (c is PictureBox pic && pic.Tag != null)
                {
                    pic.Enabled = Active;
                    pic.Cursor = Active ? Cursors.Hand : Cursors.No;
                }
            }

            txtGameLog.Enabled = Active;
        }

        private void pbJeep_Click_1(object sender, EventArgs e)
        {
            {

                bool tieneLlanta = myItems.Any(item => item.Id == 02);
                bool tieneGasolina = myItems.Any(item => item.Id == 01);
                bool tieneLlaves = myItems.Any(item => item.Id == 03);


                if (tieneLlanta && tieneGasolina && tieneLlaves)
                {
                    WriteInLog("SISTEMA: Colocas la llanta, vacías la gasolina y giras la llave...", Color.Lime);

                    MessageBox.Show(GameTexts.T("msg.jeep_escape"), GameTexts.T("title.escaped_maybe"), MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Close();
                    return;

                }

                else
                {
                    WriteInLog("SISTEMA: No tienes todos los objetos necesarios para reparar el jeep. Sigue buscando.", Color.Red);
                }
            }
        }

        private void pbGasoline_Click_1(object sender, EventArgs e)
        {
            if (myItems.Any(item => item.Name == "Galón de Gasolina"))
            {
                WriteInLog("Ya tienes el galón de gasolina en tu mochila.", Color.Yellow);
                return;
            }

            using (GasolinePuzzle puzzle = new GasolinePuzzle())
            {
                puzzle.ShowDialog();
                if (puzzle.PuzzleSolved)
                {
                    WriteInLog("Has resuelto el puzzle de la gasolina y has recogido el galón de gasolina.", Color.SandyBrown);
                    PickUpitem(01, "Galón de Gasolina");
                    pbGasoline.Visible = false;
                }
            }
        }

        private void pbTire_Click_1(object sender, EventArgs e)
        {
            using (TirePuzzle takeTheTire = new TirePuzzle())
            {
                takeTheTire.ShowDialog();
                if (takeTheTire.PuzzleSolved)
                {
                    WriteInLog("Has resuelto el puzzle de la llanta y has recogido la llanta de repuesto.", Color.SandyBrown);
                    PickUpitem(02, "Llanta de repuesto");
                    pbTire.Enabled = false;
                }
                else
                {
                    WriteInLog("No has resuelto el puzzle de la llanta. Intenta de nuevo.", Color.Red);
                }
            }
        }

        private void pbKey_Click_1(object sender, EventArgs e)
        {
            using (KeyPuzzle keypuzzle = new KeyPuzzle())
            {
                keypuzzle.ShowDialog();
                if (keypuzzle.PuzzleSolved)
                {
                    WriteInLog("Has resuelto el puzzle de la llave y has recogido la llave del jeep.", Color.SandyBrown);
                    PickUpitem(03, "Llave del Jeep");
                    pbKey.Enabled = false;
                }
            }
        }
    }
}
 
