using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// A small notification at the top of the screen. Clicking it opens Messenger.
namespace LonelyWire
{
    public class Toast : MonoBehaviour
    {
        public CanvasGroup group;
        public TextMeshProUGUI text;
        public Button button;
        Coroutine running;

        void Awake()
        {
            group.alpha = 0; group.blocksRaycasts = false;
            button.onClick.AddListener(() => { group.alpha = 0; group.blocksRaycasts = false; GameManager.I.desktop.Open("chat"); });
        }

        public void Show(string t)
        {
            text.text = t;
            if (running != null) StopCoroutine(running);
            if (isActiveAndEnabled) running = StartCoroutine(Run());
        }

        IEnumerator Run()
        {
            group.alpha = 1; group.blocksRaycasts = true;
            yield return new WaitForSeconds(3.4f);
            for (float a = 1; a > 0; a -= Time.deltaTime / .4f) { group.alpha = a; yield return null; }
            group.alpha = 0; group.blocksRaycasts = false;
        }
    }
}
