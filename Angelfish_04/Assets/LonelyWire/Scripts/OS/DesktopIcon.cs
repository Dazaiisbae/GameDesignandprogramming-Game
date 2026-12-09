using UnityEngine;
using UnityEngine.UI;

// A desktop icon. Clicking it opens the app with the same id.
namespace LonelyWire
{
    [RequireComponent(typeof(Button))]
    public class DesktopIcon : MonoBehaviour
    {
        public string appId;
        public int minNight = 1;   // the icon only appears from this night on

        void Awake()
        {
            GetComponent<Button>().onClick.AddListener(() => GameManager.I.desktop.Open(appId));
        }
    }
}
