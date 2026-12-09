using System.Collections;
using UnityEngine;
using TMPro;

// "Night 3 / November 14, 2002" between nights.
namespace LonelyWire
{
    public class NightCard : MonoBehaviour
    {
        public TextMeshProUGUI titleText;
        public TextMeshProUGUI dateText;
        public float seconds = 2.6f;

        public IEnumerator Show(Night n)
        {
            gameObject.SetActive(true);
            titleText.text = "Night " + n.number;
            dateText.text = n.date;
            yield return new WaitForSeconds(seconds);
            gameObject.SetActive(false);
        }
    }
}
