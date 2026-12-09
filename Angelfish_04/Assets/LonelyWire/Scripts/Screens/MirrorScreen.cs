using System.Collections;
using UnityEngine;

// Turning the monitor off: the black glass becomes a mirror.
// From Night 4, the reflection is someone else in a different room.
namespace LonelyWire
{
    public class MirrorScreen : MonoBehaviour
    {
        public CanvasGroup reflection;
        public float maxAlpha = .42f;
        public float fadeSeconds = 2.5f;

        public void Open(int night)
        {
            gameObject.SetActive(true);
            reflection.alpha = 0;
        }

        public IEnumerator Reveal()
        {
            for (float t = 0; t < 1; t += Time.deltaTime / fadeSeconds) { reflection.alpha = t * maxAlpha; yield return null; }
            reflection.alpha = maxAlpha;
        }

        public void Close() => gameObject.SetActive(false);
    }
}
