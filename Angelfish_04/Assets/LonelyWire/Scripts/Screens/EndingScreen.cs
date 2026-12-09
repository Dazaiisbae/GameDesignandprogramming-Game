using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// The ending text, fading in one line at a time.
namespace LonelyWire
{
    public class EndingScreen : MonoBehaviour
    {
        public TextMeshProUGUI[] lines;   // up to 5 lines
        public TextMeshProUGUI summary;
        public Button againButton;

        void Awake() { againButton.onClick.AddListener(() => GameManager.I.PlayAgain()); }

        public void Hide() => gameObject.SetActive(false);

        public IEnumerator Show(string kind)
        {
            gameObject.SetActive(true);
            var text = GameText.EndingLines(kind);
            for (int i = 0; i < lines.Length; i++)
            {
                lines[i].text = i < text.Length ? text[i] : "";
                lines[i].alpha = 0;
                lines[i].gameObject.SetActive(i < text.Length);
            }
            int found = SaveSystem.EndingCount();
            summary.text = "Ending found: " + GameText.EndingName(kind) + ". You've found " + found + " of " + GameText.TotalEndings + "."
                + (found < GameText.TotalEndings ? "\nSome files are locked. Some doors aren't." : "");
            summary.alpha = 0;
            againButton.gameObject.SetActive(false);

            for (int i = 0; i < text.Length && i < lines.Length; i++)
            {
                yield return new WaitForSeconds(1.2f);
                yield return Fade(lines[i]);
            }
            yield return new WaitForSeconds(1f);
            yield return Fade(summary);
            againButton.gameObject.SetActive(true);
        }

        IEnumerator Fade(TextMeshProUGUI t)
        {
            for (float a = 0; a < 1; a += Time.deltaTime / 1.6f) { t.alpha = a; yield return null; }
            t.alpha = 1;
        }
    }
}
