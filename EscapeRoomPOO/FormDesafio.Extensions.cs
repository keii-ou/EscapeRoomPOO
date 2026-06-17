namespace EscapeRoomPOO
{
    public partial class FormDesafio
    {
        private readonly GameSaveData? savedGame;
        private readonly HashSet<int> scoredTempleItems = new();
        private readonly System.Windows.Forms.Timer scoreTimer = new();
        private Button btnGuardar = new();
        private Label lblScore = new();

        public FormDesafio(GameSaveData save) : this()
        {
            savedGame = save;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            CreateSaveAndScoreControls();
            ApplyTempleTexts();

            scoreTimer.Interval = 1000;
            scoreTimer.Tick += (_, _) => UpdateTempleScoreFromInventory();
            scoreTimer.Start();

            if (savedGame != null)
            {
                RestoreTempleGame(savedGame);
            }
        }

        private void CreateSaveAndScoreControls()
        {
            btnGuardar.Location = new Point(559, 611);
            btnGuardar.Size = new Size(110, 29);
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += (_, _) => SaveTempleGame();

            lblScore.Location = new Point(675, 611);
            lblScore.Size = new Size(180, 29);
            lblScore.BackColor = Color.Black;
            lblScore.ForeColor = Color.Gold;
            lblScore.TextAlign = ContentAlignment.MiddleCenter;

            Controls.Add(btnGuardar);
            Controls.Add(lblScore);
            btnGuardar.BringToFront();
            lblScore.BringToFront();
        }

        private void ApplyTempleTexts()
        {
            btnInventario.Text = GameTexts.T("inventory");
            btnPausa.Text = GameTexts.T("pause");
            btnReiniciar.Text = GameTexts.T("restart");
            btnSalir.Text = GameTexts.T("exit");
            btnGuardar.Text = GameTexts.T("save");
            label1.Text = GameTexts.T("label.temple_title");
            if (!lblCronometro.Text.Contains(':'))
            {
                lblCronometro.Text = GameTexts.T("label.remaining_time");
            }
            Text = GameTexts.T("title.temple_form");
            toolTip1.SetToolTip(RotPuzzle_pb, GameTexts.T("tooltip.temple.rotation"));
            toolTip1.SetToolTip(TorPuzzle_pb, GameTexts.T("tooltip.temple.torches"));
            toolTip1.SetToolTip(TranslatPuzzle_pb, GameTexts.T("tooltip.temple.translation"));
            toolTip1.SetToolTip(hiddenPuzzle_pb, GameTexts.T("tooltip.temple.hidden"));
            toolTip1.SetToolTip(doorPuzzle_pb, GameTexts.T("tooltip.temple.door"));
            toolTip1.SetToolTip(TimePuzzle_pb, GameTexts.T("tooltip.temple.time"));
            UpdateTempleScoreLabel();
        }

        private void SaveTempleGame()
        {
            UpdateTempleScoreFromInventory();

            GameSaveManager.Save(new GameSaveData
            {
                Language = GameSession.Language,
                Level = "FormDesafio",
                RemainingTime = RemainingTime,
                Score = GameSession.Score,
                Items = myItems
                    .Select(item => new EscapeRoomPOO.InventoryItem(item.Name, item.ID))
                    .ToList()
            });

            WriteInLog(GameTexts.T("saved"), Color.LightGreen);
        }

        private void RestoreTempleGame(GameSaveData save)
        {
            GameSession.Language = save.Language;
            GameSession.Score = save.Score;
            RemainingTime = save.RemainingTime;
            myItems.Clear();

            foreach (EscapeRoomPOO.InventoryItem item in save.Items)
            {
                myItems.Add(new InventoryItem(item.Name, item.Id));
                scoredTempleItems.Add(item.Id);
            }

            bool hasFire = myItems.Any(item => item.ID == 1);
            bool hasTime = myItems.Any(item => item.ID == 2);
            bool hasTranslation = myItems.Any(item => item.ID == 3);
            bool hasDisk = myItems.Any(item => item.ID == 4);
            bool hasRosetta = myItems.Any(item => item.ID == 5);

            TorPuzzle_pb.Enabled = !hasFire;
            TimePuzzle_pb.Enabled = !hasTime;
            TranslatPuzzle_pb.Enabled = !hasTranslation;
            RotPuzzle_pb.Enabled = !hasDisk;
            hiddenPuzzle_pb.Enabled = !hasRosetta;
            PiedraRosetta_pb.Visible = hasRosetta;

            if (hasRosetta)
            {
                logicRosetta.CheckSolution();
            }

            int minutes = RemainingTime / 60;
            int seconds = RemainingTime % 60;
            lblCronometro.Text = $"{minutes:D2}:{seconds:D2}";
            ApplyTempleTexts();
            WriteInLog(GameTexts.T("loaded"), Color.LightGreen);
        }

        private void UpdateTempleScoreFromInventory()
        {
            foreach (InventoryItem item in myItems)
            {
                if (scoredTempleItems.Add(item.ID))
                {
                    ScoreManager.AddPoints(item.ID == 5 ? 50 : 100);
                }
            }

            UpdateTempleScoreLabel();
        }

        private void UpdateTempleScoreLabel()
        {
            lblScore.Text = $"{GameTexts.T("score")}: {GameSession.Score}";
        }
    }
}
