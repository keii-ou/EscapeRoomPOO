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
    public partial class FormDesafio : Form
    {
        Puzzle currentPuzzle;
        List<InventoryItem> myItems = new List<InventoryItem>();
        bool GamePaused = false;

        private int RemainingTime = 600;

        PiedraRosettaPuzzle logicRosetta = new PiedraRosettaPuzzle();





        public FormDesafio()
        {
            InitializeComponent();
            TimerEscape.Interval = 1000;
            TimerEscape.Start();
            PiedraRosetta_pb.Visible = false;
        }

       

        private void TimerEscape_Tick(object sender, EventArgs e)
        {
            if (RemainingTime > 0)
            {
                RemainingTime--;

                int minutes = RemainingTime / 60;
                int seconds = RemainingTime % 60;

                lblCronometro.Text = $"{minutes:D2}:{seconds:D2}";
            }

            else
            {
                TimerEscape.Stop();
                MessageBox.Show(GameTexts.T("msg.tomb_sealed"), GameTexts.T("title.game_over"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        //BOTONES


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
        

        private void btnPausa_Click(object sender, EventArgs e)
        {
            GamePaused = !GamePaused;

            if (GamePaused)
            {
                TimerEscape.Stop();
                btnPausa.Text = GameTexts.T("resume");
                btnPausa.BackColor = Color.Gold;
                AlternateGameState(false);
                WriteInLog("----JUEGO EN PAUSA----.", Color.Red);

            }

            else
            {
                TimerEscape.Start();
                btnPausa.Text = GameTexts.T("pause_short");
                btnPausa.BackColor = Color.White;
                AlternateGameState(true);
                WriteInLog("----JUEGO REANUDADO----.", Color.Green);
            }
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(GameTexts.T("msg.restart_confirm"),
                GameTexts.T("title.restart_game"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                RestartGame();
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult confirmation = MessageBox.Show(GameTexts.T("msg.exit_unsaved_confirm"),
                GameTexts.T("title.confirm_exit"), MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmation == DialogResult.Yes)
            {
                Form1 menu = new Form1();
                menu.Show();
                this.Close();

            }

        }


        private void hiddenPuzzle_pb_Click(object sender, EventArgs e) 
        {
            if (logicRosetta.CheckSolution())
            {
                PiedraRosetta_pb.Visible = true;
                hiddenPuzzle_pb.Enabled = false;

                
                PickUpitem(5, "Piedra Rosetta");

                WriteInLog("¡Has encontrado la Piedra Rosetta! Ahora puedes usarla para entender los grabados antiguos.", Color.Green);
            }

        }


        private void TorPuzzle_pb_Click(object sender, EventArgs e)
        {

            if(!logicRosetta.Found)
            {
                MessageBox.Show(GameTexts.T("msg.need_rosetta"), GameTexts.T("title.hint"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                WriteInLog("JUGADOR: No entiendo los grabados, necesito algo que me ayude a entenderlos.", Color.Yellow);
                return;
            }

            using (FormTorches firepuzzle = new FormTorches())
            {
                firepuzzle.ShowDialog();
                {

                    if (firepuzzle.SolvedPuzzle)
                    {
                        WriteInLog("¡Has resuelto el puzzle de las antorchas!", Color.Green);
                        WriteInLog("DESBLOQUEASTE EL SELLO DEL FUEGO", Color.Orange);
                        TorPuzzle_pb.Enabled = false;
                        PickUpitem(1, "Sello del Fuego");

                    }
                    else
                    {
                        WriteInLog("No resolviste el puzzle de las antorchas. Inténtalo de nuevo.", Color.Red);
                    }
                }
            }
        }


        private void TimePuzzle_pb_Click(object sender, EventArgs e)
        {

            if (!logicRosetta.Found)
            {
                MessageBox.Show(GameTexts.T("msg.need_rosetta"), GameTexts.T("title.hint"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                WriteInLog("JUGADOR: No entiendo los grabados, necesito algo que me ayude a entenderlos.", Color.Yellow);
                return;
            }

            WriteInLog("INSCRIPCIÓN:Tu hora está aquí. Solo aquel que sea consiente de su tiempo, logrará continuar.", Color.White);
            using (TimePuzzleForm timePuzzle = new TimePuzzleForm())
            {
                timePuzzle.ShowDialog();
                {
                    if (timePuzzle.SolvedPuzzle)
                    {
                        WriteInLog("Resolviste el puzzle del tiempo!", Color.Green);
                        WriteInLog("DESBLOQUEASTE EL SELLO DEL TIEMPO", Color.Orange);
                        TimePuzzle_pb.Enabled = false;
                        PickUpitem(2, "Sello del Tiempo");

                    }
                    else
                    {
                        WriteInLog("No resolviste el puzzle del tiempo. Inténtalo de nuevo.", Color.Red);
                    }
                }
            }
        }

        private void TranslatPuzzle_pb_Click(object sender, EventArgs e)
        {

            if (!logicRosetta.Found)
            {
                MessageBox.Show(GameTexts.T("msg.need_rosetta"), GameTexts.T("title.hint"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                WriteInLog("JUGADOR: No entiendo los grabados, necesito algo que me ayude a entenderlos.", Color.Yellow);
                return;
            }

            WriteInLog("INSCRIPCIÓN:Los antiguos mayas jamás se irían sin dejar registros. Traducir sus palabras es la clave para avanzar.", Color.White);
            using (TranslationPuzzleForm translationPuzzle = new TranslationPuzzleForm())
            {
                translationPuzzle.ShowDialog();
                if (translationPuzzle.SolvedPuzzle)
                {
                    WriteInLog("¡Has resuelto el puzzle de traducción!", Color.Green);
                    WriteInLog("DESBLOQUEASTE EL SELLO DE LA TRADUCCIÓN", Color.Orange);
                    TranslatPuzzle_pb.Enabled = false;
                    PickUpitem(3, "Sello de la Traducción");

                }
                else
                {
                    WriteInLog("No resolviste el puzzle de traducción. Inténtalo de nuevo.", Color.Red);
                }
            }
        }

        private void RotPuzzle_pb_Click(object sender, EventArgs e)
        {

            if (!logicRosetta.Found)
            {
                MessageBox.Show(GameTexts.T("msg.need_rosetta"), GameTexts.T("title.hint"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                WriteInLog("JUGADOR: No entiendo los grabados, necesito algo que me ayude a entenderlos.", Color.Yellow);
                return;
                
            }


            WriteInLog("INSCRPCIÓN: Los discos se ven algo forzados en este estado, tal vez necesiten un pequeño ajuste", Color.White);
            using (RotationForm rotationPuzzle = new RotationForm())
            {
                rotationPuzzle.ShowDialog();
                if (rotationPuzzle.SolvedPuzzle)
                {
                    WriteInLog("Resolviste el puzzle de los discos!", Color.Green);
                    WriteInLog("DESBLOQUEASTE EL SELLO DEL DISCO", Color.Orange);
                    RotPuzzle_pb.Enabled = false;
                    PickUpitem(4, "Sello del Disco");

                }
                else
                {
                    WriteInLog("No resolviste el puzzle del disco. Inténtalo de nuevo", Color.Red);
                }

            }
        }

        private void doorPuzzle_pb_Click(object sender, EventArgs e)
        {
            bool hasFire = myItems.Any(item => item.ID == 1);
            bool hasTime = myItems.Any(item => item.ID == 2);
            bool hasTranslation = myItems.Any(item => item.ID == 3);
            bool hasDisk = myItems.Any(item => item.ID == 4);
            bool hasRosetta = myItems.Any(item => item.ID == 5);
            if (!hasFire || !hasTime || !hasTranslation || !hasDisk || !hasRosetta)
            {
                MessageBox.Show(GameTexts.T("msg.need_all_seals"), GameTexts.T("title.hint"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                WriteInLog("JUGADOR: No tengo todos los sellos necesarios para desbloquear la puerta. Necesito resolver más puzzles y recoger los sellos correspondientes.", Color.Yellow);
                return;
            }

            WriteInLog("INSCRIPCIÓN: Primero entre las sombras encontraste tu guía para el desafío, luego el fuego alumbró el camino, después el Disco Dorado te forzó a ayudarlo, vuelve al momento en el que recordaste tu tiempo, y al final, la traducción te dió el último señuelo para tu escape, solo así romperás el sello ancestral!", Color.White); 
            using (FormDoorPuzzle doorPuzzle = new FormDoorPuzzle())
            {
                doorPuzzle.ShowDialog();
                if (doorPuzzle.SolvedPuzzle)
                {
                    WriteInLog("¡Has resuelto el puzzle de la puerta! La salida se abre ante ti, revelando la libertad que tanto anhelas. ¡Felicidades por escapar del templo!", Color.Green);
                    TimerEscape.Stop();
                    MessageBox.Show(GameTexts.T("msg.temple_escape"), GameTexts.T("title.congratulations"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Level2 Jungle = new Level2();
                    Jungle.Show();
                    this.Close();
                }
                else
                {
                    WriteInLog("No resolviste el puzzle de la puerta. Inténtalo de nuevo.", Color.Red);
                }
            }

        }

        public class InventoryItem
        {
            public string Name { get; set; }
            public int ID { get; set; }
            public InventoryItem(string name, int id)
            {
                Name = name;
                ID = id;
            }
        }


        //METODOS

        private void Loadgame()
        {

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

        private void PickUpitem(int id, string name)
        {
            InventoryItem newItem = new InventoryItem(name, id);
            myItems.Add(newItem);

            WriteInLog("-------------------------", Color.SandyBrown);
            WriteInLog($"Has recogido: {name}", Color.SandyBrown);
            WriteInLog("-------------------------", Color.SandyBrown);
        }

        private void RestartGame()
        {
            RemainingTime = 600;
            GamePaused = false;
            currentPuzzle = null;
            TorPuzzle_pb.Enabled = true;
            PiedraRosetta_pb.Visible = false;
            hiddenPuzzle_pb.Enabled = true;
            TimePuzzle_pb.Enabled = true;
            RotPuzzle_pb.Enabled = true;
            myItems.Clear();
            txtGameLog.Clear();
            lblCronometro.Text = "10:00";
            btnPausa.Text = GameTexts.T("pause_short");
            btnPausa.BackColor = Color.White;
            AlternateGameState(true);
            WriteInLog("----JUEGO REINICIADO----.", Color.Green);
            TimerEscape.Start();

        }

       
    }
}
