using System.Collections;
using UnityEngine;
using TMPro;

// The computer starting up and dialing in.
namespace LonelyWire
{
    public class BootScreen : MonoBehaviour
    {
        public TextMeshProUGUI logoText;
        public TextMeshProUGUI statusText;

        public IEnumerator Play(int night)
        {
            gameObject.SetActive(true);
            logoText.text = "";
            statusText.text = "";
            AudioManager.I.Hum(true);
            yield return new WaitForSeconds(.4f);

            logoText.text = "orbit";
            statusText.text = "starting up...";
            AudioManager.I.Boot();
            yield return new WaitForSeconds(1.6f);

            statusText.text = "welcome, nightmoth\n<size=70%>dialing... connecting at 56k</size>";
            AudioManager.I.Dialup();
            float t = 0;
            while (t < 2.6f)
            {
                // Night 5: the logo glitches
                if (night == 5) logoText.rectTransform.anchoredPosition = new Vector2(Random.Range(-6f, 6f), Random.Range(-3f, 3f));
                t += Time.deltaTime;
                yield return null;
            }
            logoText.rectTransform.anchoredPosition = Vector2.zero;
            gameObject.SetActive(false);
        }
    }
}
