using UnityEngine;
using UnityEngine.EventSystems;

// Put this on a window's title bar so you can drag the window around.
namespace LonelyWire
{
    public class WindowDragger : MonoBehaviour, IBeginDragHandler, IDragHandler
    {
        public RectTransform window;
        Canvas canvas;

        void Awake() { canvas = GetComponentInParent<Canvas>(); }

        public void OnBeginDrag(PointerEventData e)
        {
            var app = window.GetComponent<AppWindow>();
            if (app != null) GameManager.I.desktop.Focus(app.appId);
        }

        public void OnDrag(PointerEventData e)
        {
            float scale = canvas != null ? canvas.scaleFactor : 1f;
            window.anchoredPosition += e.delta / scale;
        }
    }
}
