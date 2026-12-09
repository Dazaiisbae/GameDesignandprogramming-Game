using UnityEngine;
using UnityEngine.UI;

// Faint CRT scanlines over everything. Delete the object if you don't like it.
namespace LonelyWire
{
    [RequireComponent(typeof(RawImage))]
    public class ScanlineOverlay : MonoBehaviour
    {
        [Range(0, 1)] public float strength = .06f;
        public float lineSpacing = 3f;

        void Start()
        {
            var tex = new Texture2D(1, 2) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point };
            tex.SetPixel(0, 0, new Color(0, 0, 0, strength));
            tex.SetPixel(0, 1, new Color(0, 0, 0, 0));
            tex.Apply();
            var img = GetComponent<RawImage>();
            img.texture = tex;
            img.raycastTarget = false;
            img.uvRect = new Rect(0, 0, 1, Screen.height / lineSpacing / 2f);
        }
    }
}
