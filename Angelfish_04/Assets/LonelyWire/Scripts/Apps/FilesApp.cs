using UnityEngine;
using UnityEngine.UI;
using TMPro;

// My Files: a list of files, a reader, and the password lock on letter.txt.
namespace LonelyWire
{
    public class FilesApp : AppWindow
    {
        [Header("My Files")]
        public RectTransform content;
        public ScrollRect scroll;
        public Image background;

        public override void OnOpened() => ShowList();

        void ShowList()
        {
            SetTitle("My Files");
            background.color = Color.white;
            UIKit.Clear(content);
            foreach (var f in GameText.FileList(S.night))
            {
                string file = f;
                bool locked = f == "letter.txt" && !S.Has("knowsTruth");
                UIKit.MakeButton(content, f + (locked ? "   (locked)" : ""), 24, Palette.Paper, Palette.Ink, () => Open(file), 56);
            }
            scroll.verticalNormalizedPosition = 1;
        }

        void Open(string file)
        {
            AudioManager.I.Click();
            if (file == "notes_room_v3.txt") { S.Add("notes"); ChatManager.I.Complete("notes"); }
            if (file == "chatlogs") S.Add("box");
            if (file == "letter.txt" && !S.Has("knowsTruth")) { ShowLock(); return; }

            SetTitle(file);
            background.color = Palette.NotePaper;
            UIKit.Clear(content);
            UIKit.MakeText("FileText", content, UIKit.Plain(GameText.FileContents(file, SaveSystem.EndingCount())), 24, Palette.Ink);
            Back();
            scroll.verticalNormalizedPosition = 1;
        }

        void ShowLock()
        {
            SetTitle("letter.txt");
            background.color = Color.white;
            UIKit.Clear(content);
            UIKit.MakeText("Locked", content, "This file is locked.", 26, Palette.Ink);

            var fieldGO = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources());
            fieldGO.transform.SetParent(content, false);
            UIKit.Layout(fieldGO.transform, 56);
            var field = fieldGO.GetComponent<TMP_InputField>();
            field.pointSize = 24;
            if (field.placeholder is TextMeshProUGUI ph) ph.text = "Password";

            var hint = UIKit.MakeText("Hint", content, "Password hint: it's written on something you listen to.", 20, Palette.Muted);
            UIKit.MakeButton(content, "Unlock", 24, Palette.Gloss, Palette.Ink, () =>
            {
                if (field.text.Trim().ToLower() == GameText.Password)
                {
                    S.Add("knowsTruth");
                    AudioManager.I.Chime();
                    Open("letter.txt");
                }
                else
                {
                    AudioManager.I.Glitch();
                    hint.text = "Wrong password. Hint: it's written on something you listen to.";
                }
            }, 56, TextAlignmentOptions.Center);
            Back();
        }

        void Back()
        {
            UIKit.MakeButton(content, "Back", 24, Palette.Gloss, Palette.Ink, () => { AudioManager.I.Click(); ShowList(); }, 56, TextAlignmentOptions.Center);
        }
    }
}
