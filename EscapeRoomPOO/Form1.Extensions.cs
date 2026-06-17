namespace EscapeRoomPOO
{
    public partial class Form1
    {
        private ComboBox cmbLanguage = new();
        private Label lblLanguage = new();
        private Button btnCargar = new();
        private Label lblBestScore = new();

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            CreateLanguageControls();
            ApplyMenuTexts();
        }

        private void CreateLanguageControls()
        {
            lblLanguage.Location = new Point(503, 454);
            lblLanguage.Size = new Size(95, 25);
            lblLanguage.BackColor = Color.SaddleBrown;
            lblLanguage.ForeColor = Color.NavajoWhite;

            cmbLanguage.Location = new Point(604, 451);
            cmbLanguage.Size = new Size(155, 28);
            cmbLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLanguage.DisplayMember = "Text";
            cmbLanguage.ValueMember = "Value";
            cmbLanguage.DataSource = new[]
            {
                new { Text = "Espanol", Value = "es" },
                new { Text = "English", Value = "en" }
            };
            cmbLanguage.SelectedValue = GameSession.Language;
            cmbLanguage.SelectedIndexChanged += (_, _) =>
            {
                GameSession.Language = cmbLanguage.SelectedValue?.ToString() ?? "es";
                ApplyMenuTexts();
            };

            btnCargar.Location = new Point(503, 584);
            btnCargar.Size = new Size(260, 29);
            btnCargar.Font = btnInicio.Font;
            btnCargar.UseVisualStyleBackColor = true;
            btnCargar.Click += btnCargar_Click;

            lblBestScore.Location = new Point(503, 622);
            lblBestScore.Size = new Size(260, 28);
            lblBestScore.BackColor = Color.SaddleBrown;
            lblBestScore.ForeColor = Color.NavajoWhite;
            lblBestScore.TextAlign = ContentAlignment.MiddleCenter;

            btnInicio.MouseDown += (_, _) => GameSession.Score = 0;

            Controls.Add(lblLanguage);
            Controls.Add(cmbLanguage);
            Controls.Add(btnCargar);
            Controls.Add(lblBestScore);

            lblLanguage.BringToFront();
            cmbLanguage.BringToFront();
            btnCargar.BringToFront();
            lblBestScore.BringToFront();
            btnInicio.BringToFront();
            btnSalida.BringToFront();
        }

        private void ApplyMenuTexts()
        {
            lblTitulo.Text = GameTexts.T("title");
            lblSubtitulo.Text = GameTexts.T("subtitle");
            lblHistoria.Text = GameTexts.T("history");
            btnInicio.Text = GameTexts.T("start");
            btnSalida.Text = GameTexts.T("exit");
            btnCargar.Text = GameTexts.T("load");
            lblLanguage.Text = GameTexts.T("language");
            lblBestScore.Text = $"{GameTexts.T("score")}: {ScoreManager.GetBestScore()}";
            Text = GameTexts.T("title.menu_form");
        }

        private void btnCargar_Click(object? sender, EventArgs e)
        {
            GameSaveData? save = GameSaveManager.Load();
            if (save == null || !GameSaveManager.HasSave())
            {
                MessageBox.Show(GameTexts.T("no_save"));
                return;
            }

            GameSession.Language = save.Language;
            GameSession.Score = save.Score;

            Form nextForm = save.Level == "Level2"
                ? new Level2(save)
                : new FormDesafio(save);

            nextForm.Show();
            Hide();
        }
    }
}
