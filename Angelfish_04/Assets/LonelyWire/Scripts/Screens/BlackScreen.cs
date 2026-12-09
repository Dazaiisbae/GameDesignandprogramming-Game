using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// A black screen used for the opening dark, blackouts, and logging off.
namespace LonelyWire
{
    public class BlackScreen : MonoBehaviour
    {
        public CanvasGroup group;
        public GameObject powerLight;   // the little green LED during the intro
        public Button skipButton;       // full-screen invisible button: tap to skip the intro
        public GameObject skipHint;

        bool skip;

        void Awake() { skipButton.onClick.AddListener(() => skip = true); }

        public void ShowInstant()
        {
            gameObject.SetActive(true);
            group.alpha = 1;
            powerLight.SetActive(false); skipButton.gameObject.SetActive(false); skipHint.SetActive(false);
        }

        public void Hide() => gameObject.SetActive(false);

        public IEnumerator FadeIn(float seconds)
        {
            ShowInstant();
            for (float t = 0; t < 1; t += Time.deltaTime / seconds) { group.alpha = t; yield return null; }
            group.alpha = 1;
        }

        // The opening: darkness, the computer's hum, breathing, a creak, a chime.
        public IEnumerator Intro()
        {
            ShowInstant();
            powerLight.SetActive(true);
            skipButton.gameObject.SetActive(true);
            skip = false;
            AudioManager.I.Hum(true);
            yield return Wait(1.2f); if (!skip) AudioManager.I.Breath();
            skipHint.SetActive(true);
            yield return Wait(2.6f); if (!skip) AudioManager.I.Creak();
            yield return Wait(2.2f); if (!skip) AudioManager.I.Chime();
            yield return Wait(1.4f);
            AudioManager.I.Hum(false);
            Hide();
        }

        IEnumerator Wait(float s)
        {
            for (float t = 0; t < s && !skip; t += Time.deltaTime) yield return null;
        }
    }
}
