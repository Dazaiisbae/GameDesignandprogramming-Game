using System.Collections;
using UnityEngine;
using TMPro;

// Your inner thoughts, shown as an italic caption near the top of the screen.
namespace LonelyWire
{
    public class ThoughtCaption : MonoBehaviour
    {
        public CanvasGroup group;
        public TextMeshProUGUI text;
        Coroutine running;

        void Awake() { group.alpha = 0; }

        public void Show(string t, float seconds = 5f)
        {
            text.text = t;
            if (running != null) StopCoroutine(running);
            running = StartCoroutine(Run(seconds));
        }

        IEnumerator Run(float seconds)
        {
            for (float a = group.alpha; a < 1; a += Time.deltaTime / .6f) { group.alpha = a; yield return null; }
            group.alpha = 1;
            yield return new WaitForSeconds(seconds);
            for (float a = 1; a > 0; a -= Time.deltaTime / .7f) { group.alpha = a; yield return null; }
            group.alpha = 0;
        }
    }
}
