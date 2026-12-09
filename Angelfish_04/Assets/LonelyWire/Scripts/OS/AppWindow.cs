using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

// Base class for every window on the desktop (Messenger, Orbit, Discman...).
// Each app inherits from this and fills in OnOpened / OnClosed.
namespace LonelyWire
{
    public class AppWindow : MonoBehaviour, IPointerDownHandler
    {
        [Header("Window")]
        public string appId;          // "chat", "web", "disc", "cam", "files", "texts"
        public string displayName;    // shown on the taskbar
        public TextMeshProUGUI titleText;
        public Button closeButton;
        public RectTransform body;    // where the app's content lives

        protected GameState S => GameManager.I.S;

        protected virtual void Awake()
        {
            if (closeButton != null) closeButton.onClick.AddListener(() => GameManager.I.desktop.Close(appId));
        }

        public void OnPointerDown(PointerEventData e)
        {
            var desk = GameManager.I.desktop;
            if (desk.Top != appId) desk.Focus(appId);
        }

        public void SetTitle(string t) { if (titleText != null) titleText.text = t; }

        public virtual void OnOpened() { }
        public virtual void OnClosed() { }
    }
}
