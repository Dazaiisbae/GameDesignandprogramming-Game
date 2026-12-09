using System.Text;
using UnityEngine;
using TMPro;

// Night 5: everything goes black and the last conversation floats in the dark.
namespace LonelyWire
{
    public class VoidScreen : MonoBehaviour
    {
        public TextMeshProUGUI linesText;
        public TextMeshProUGUI typingText;
        public RectTransform choicesRoot;
        public int linesShown = 6;

        string shownChoices = "";

        public void Show() { gameObject.SetActive(true); shownChoices = null; Refresh(); }
        public void Hide() => gameObject.SetActive(false);

        public void Refresh()
        {
            var cm = ChatManager.I;
            var lines = new System.Collections.Generic.List<string>();
            for (int i = cm.voidStart; i < cm.log.Count; i++)
            {
                var m = cm.log[i];
                if (m.who == "sys") continue;
                lines.Add(m.who == "me"
                    ? "<align=right><color=#8fb3ff>" + UIKit.Plain(m.text) + "</color></align>"
                    : UIKit.Plain(m.text));
            }
            var sb = new StringBuilder();
            for (int i = Mathf.Max(0, lines.Count - linesShown); i < lines.Count; i++) sb.Append(lines[i]).Append("\n\n");
            linesText.text = sb.ToString();
            typingText.text = cm.typing ? ". . ." : "";

            string key = cm.choices != null ? string.Join("|", System.Array.ConvertAll(cm.choices, o => o.text)) : "";
            if (key == shownChoices) return;
            shownChoices = key;
            UIKit.Clear(choicesRoot);
            if (cm.choices == null) return;
            foreach (var o in cm.choices)
            {
                var opt = o;
                UIKit.MakeButton(choicesRoot, o.text, 26, new Color(1, 1, 1, .06f), UIKit.Hex("#dfe7f7"), () => ChatManager.I.Choose(opt), 60);
            }
        }
    }
}
