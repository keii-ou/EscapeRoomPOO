namespace EscapeRoomPOO
{
    public partial class Level2
    {
        private readonly GameSaveData? savedGame;
        private readonly HashSet<int> scoredJungleItems = new();
        private readonly System.Windows.Forms.Timer jungleScoreTimer = new();
        private Button btnGuardar = new();
        private Label lblScore = new();
        private bool finalScoreSaved;

        public Level2(GameSaveData save) : this()
        {
            savedGame = save;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            CreateJungleSaveAndScoreControls();
            ApplyJungleTexts();

            btnSalir.Click += (_, _) => ReturnToMenu();
            btnReiniciar.Click += (_, _) => RestartJungle();

            jungleScoreTimer.Interval = 1000;
            jungleScoreTimer.Tick += (_, _) => UpdateJungleScoreFromInventory();
            jungleScoreTimer.Start();

            if (savedGame != null)
            {
                RestoreJungleGame(savedGame);
            }
        }

        private void CreateJungleSaveAndScoreControls()
        {
            btnGuardar.Location = new Point(499, 487);
            btnGuardar.Size = new Size(100, 29);
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += (_, _) => SaveJungleGame();

            lblScore.Location = new Point(1016, 478);
            lblScore.Size = new Size(180, 29);
            lblScore.BackColor = Color.Black;
            lblScore.ForeColor = Color.Gold;
            lblScore.TextAlign = ContentAlignment.MiddleCenter;

            Controls.Add(btnGuardar);
            Controls.Add(lblScore);
            btnGuardar.BringToFront();
            lblScore.BringToFront();
        }

        private void ApplyJungleTexts()
        {
            btnInventario.Text = GameTexts.T("inventory");
            btnPausa.Text = GameTexts.T("pause");
            btnReiniciar.Text = GameTexts.T("restart");
            btnSalir.Text = GameTexts.T("exit");
            btnGuardar.Text = GameTexts.T("save");
            Text = GameTexts.T("title.jungle_form");
            toolTip1.SetToolTip(pbJeep, GameTexts.T("tooltip.jungle.jeep"));
            toolTip1.SetToolTip(pbTire, GameTexts.T("tooltip.jungle.tire"));
            toolTip1.SetToolTip(pbKey, GameTexts.T("tooltip.jungle.key"));
            toolTip1.SetToolTip(pbGasoline, GameTexts.T("tooltip.jungle.gasoline"));
            UpdateJungleScoreLabel();
        }

        private void SaveJungleGame()
        {
            UpdateJungleScoreFromInventory();

            GameSaveManager.Save(new GameSaveData
            {
                Language = GameSession.Language,
                Level = "Level2",
                Score = GameSession.Score,
                JungleX = myMap.X,
                JungleY = myMap.Y,
                Items = myItems.ToList()
            });

            WriteInLog(GameTexts.T("saved"), Color.LightGreen);
        }

        private void RestoreJungleGame(GameSaveData save)
        {
            GameSession.Language = save.Language;
            GameSession.Score = save.Score;
            myItems.Clear();

            foreach (InventoryItem item in save.Items)
            {
                myItems.Add(new InventoryItem(item.Name, item.Id));
                scoredJungleItems.Add(item.Id);
            }

            myMap.SetPosition(save.JungleX, save.JungleY);
            UpdateBg();
            pbGasoline.Visible = !myItems.Any(item => item.Id == 1);
            pbGasoline.Enabled = !myItems.Any(item => item.Id == 1);
            pbTire.Enabled = !myItems.Any(item => item.Id == 2);
            pbKey.Enabled = !myItems.Any(item => item.Id == 3);
            ApplyJungleTexts();
            WriteInLog(GameTexts.T("loaded"), Color.LightGreen);
        }

        private void UpdateJungleScoreFromInventory()
        {
            foreach (InventoryItem item in myItems)
            {
                if (scoredJungleItems.Add(item.Id))
                {
                    ScoreManager.AddPoints(100);
                }
            }

            bool hasAllItems = myItems.Any(item => item.Id == 1) &&
                               myItems.Any(item => item.Id == 2) &&
                               myItems.Any(item => item.Id == 3);

            if (hasAllItems && !finalScoreSaved)
            {
                finalScoreSaved = true;
                ScoreManager.AddPoints(200);
                ScoreManager.SaveFinalScore();
                WriteInLog(GameTexts.T("score_saved"), Color.Gold);
            }

            UpdateJungleScoreLabel();
        }

        private void UpdateJungleScoreLabel()
        {
            lblScore.Text = $"{GameTexts.T("score")}: {GameSession.Score}";
        }

        private void ReturnToMenu()
        {
            Form1 menu = new Form1();
            menu.Show();
            Close();
        }

        private void RestartJungle()
        {
            myItems.Clear();
            scoredJungleItems.Clear();
            finalScoreSaved = false;
            GameSession.Score = 0;
            myMap.SetPosition(0, 0);
            pbGasoline.Visible = true;
            pbTire.Enabled = true;
            pbKey.Enabled = true;
            txtGameLog.Clear();
            UpdateBg();
            UpdateJungleScoreLabel();
        }
    }
}
