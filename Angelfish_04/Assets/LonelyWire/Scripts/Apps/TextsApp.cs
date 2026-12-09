using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Phone Sync: texts show up one at a time when you press "Check for new texts".
namespace LonelyWire
{
    public class TextsApp : AppWindow
    {
        [Header("Texts")]
        public RectTransform content;

        public override void OnOpened()
        {
            if (S.night >= 3) AudioManager.I.Buzz();
            Show();
        }

        void Show()
        {
            UIKit.Clear(content);
            var list = GameText.Texts(S.night);

            if (S.night >= 5) Line("<i>No signal. No contacts. Just your own name.</i>");
            else if (list.Length == 0) Line("<i>No texts. There never are.</i>");
            else
            {
                if (S.texts == 0) Line("<i>No new texts.</i>");
                for (int i = 0; i < S.texts && i < list.Length; i++)
                {
                    string color = list[i][0].StartsWith("angel") ? "#c2187c" : "#3f6ee0";
                    Line("<color=" + color + "><b>" + list[i][0] + ":</b></color> " + UIKit.Plain(list[i][1]));
                }
                if (S.texts < list.Length)
                    UIKit.MakeButton(content, "Check for new texts", 24, Palette.Gloss, Palette.Ink, () =>
                    {
                        S.texts++;
                        AudioManager.I.Buzz();
                        Show();
                    }, 56, TextAlignmentOptions.Center);
            }
        }

        void Line(string t) => UIKit.MakeText("Text", content, t, 24, Palette.Ink);
    }
}
