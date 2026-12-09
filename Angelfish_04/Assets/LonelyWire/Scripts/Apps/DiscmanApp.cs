using UnityEngine;
using UnityEngine.UI;
using TMPro;

// The Discman: play, swap between three albums, and read the liner notes
// (where the letter's password is hidden from Night 3 on).
namespace LonelyWire
{
    public class DiscmanApp : AppWindow
    {
        [Header("Discman")]
        public RectTransform cdArt;
        public TextMeshProUGUI screenText;
        public Button playButton;
        public TextMeshProUGUI playLabel;
        public Button swapButton;
        public Button notesButton;
        public GameObject linerPanel;
        public TextMeshProUGUI linerText;
        public GameObject stickyNote;

        protected override void Awake()
        {
            base.Awake();
            playButton.onClick.AddListener(Play);
            swapButton.onClick.AddListener(Swap);
            notesButton.onClick.AddListener(ToggleNotes);
        }

        public override void OnOpened()
        {
            linerPanel.SetActive(false);
            UpdateScreen();
        }

        void Update()
        {
            if (S.playing) cdArt.Rotate(0, 0, -160f * Time.deltaTime);
        }

        void Play()
        {
            AudioManager.I.Click();
            S.playing = !S.playing;
            if (S.playing)
            {
                AudioManager.I.PlayAlbum(S.cd, 1f - (S.night - 1) * .03f);
                ChatManager.I.Complete("disc");
            }
            else AudioManager.I.StopMusic();
            UpdateScreen();
        }

        void Swap()
        {
            AudioManager.I.Click();
            if (S.night >= 4)
            {
                GameManager.I.thought.Show("Every case is the same album now. I swap discs anyway. It's the same disc.");
                return;
            }
            S.cd = (S.cd + 1) % GameText.AlbumNames.Length;
            if (S.cd != 0) S.Add("cdswap");
            if (S.playing) AudioManager.I.PlayAlbum(S.cd, 1f - (S.night - 1) * .03f);
            UpdateScreen();
        }

        void ToggleNotes()
        {
            AudioManager.I.Click();
            linerPanel.SetActive(!linerPanel.activeSelf);
            bool hasNote = S.night >= 3;
            stickyNote.SetActive(hasNote);
            linerText.text = hasNote
                ? "A sticky note inside the case, in my handwriting. I don't remember writing it."
                : GameText.AlbumBands[S.cd] + ", " + GameText.AlbumNames[S.cd] + ". Thank yous to everyone on the forum. You know who you are.";
        }

        void UpdateScreen()
        {
            screenText.text = GameText.AlbumBands[S.cd] + "\n" + GameText.AlbumNames[S.cd] + (S.playing ? "   >" : "");
            playLabel.text = S.playing ? "Stop" : "Play";
        }
    }
}
