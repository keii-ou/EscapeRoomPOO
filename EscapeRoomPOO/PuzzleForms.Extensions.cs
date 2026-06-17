namespace EscapeRoomPOO
{
    public partial class TimePuzzleForm
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ReadTime_btn.Text = GameTexts.T("label.read");
            Text = GameTexts.T("title.time_puzzle");
        }
    }

    public partial class RotationForm
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            CheckDisks_btn.Text = GameTexts.T("label.read");
            Text = GameTexts.T("title.rotation_puzzle");
        }
    }

    public partial class TranslationPuzzleForm
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            VrifyText_Lbl.Text = GameTexts.T("label.read");
            Text = GameTexts.T("title.translation_puzzle");
        }
    }

    public partial class FormDoorPuzzle
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Text = GameTexts.T("title.door_puzzle");
        }
    }

    public partial class FormTorches
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Text = GameTexts.T("title.torches_puzzle");
        }
    }

    public partial class GasolinePuzzle
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Text = GameTexts.T("title.gasoline_puzzle");
            Updatevalves();
        }
    }

    public partial class TirePuzzle
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Text = GameTexts.T("title.tire_puzzle");
        }
    }

    public partial class KeyPuzzle
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            Text = GameTexts.T("title.key_puzzle");
        }
    }
}
