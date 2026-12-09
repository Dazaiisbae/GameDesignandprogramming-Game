using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

// The webcam window. It shows what the WebcamRoom's camera sees, with a
// green night-vision tint and static. Clicking the feed lets you poke at
// things in the room (the door, the poster, the mirror).
namespace LonelyWire
{
    public class WebcamApp : AppWindow, IPointerClickHandler
    {
        [Header("Webcam")]
        public RawImage feed;
        public RawImage staticNoise;
        public TextMeshProUGUI label;
        public WebcamRoom room;

        Texture2D noiseTex;
        Coroutine waitTimer;
        float nextNoise;

        protected override void Awake()
        {
            base.Awake();
            noiseTex = new Texture2D(80, 60) { filterMode = FilterMode.Point };
            staticNoise.texture = noiseTex;
        }

        public override void OnOpened()
        {
            label.text = S.night >= 4 ? "cam01  live  1 face detected" : "cam01  live";
            if (S.night >= 4) S.Add("writing");
            room.ApplyNight(S);
            var w = ChatManager.I.waiting;
            if (w == "webcam" || w == "behind") ArmWait();
        }

        public override void OnClosed()
        {
            if (waitTimer != null) StopCoroutine(waitTimer);
            room.flashFigure = false;
        }

        // Looking for a couple of seconds counts as "turning the webcam on".
        public void ArmWait()
        {
            if (waitTimer != null) StopCoroutine(waitTimer);
            waitTimer = StartCoroutine(WaitTimer());
        }

        IEnumerator WaitTimer()
        {
            bool behind = ChatManager.I.waiting == "behind";
            room.flashFigure = behind;
            yield return new WaitForSeconds(behind ? 4.2f : 2.6f);
            room.flashFigure = false;
            ChatManager.I.Complete("webcam");
            ChatManager.I.Complete("behind");
        }

        void Update()
        {
            if (Time.time < nextNoise) return;
            nextNoise = Time.time + .12f;
            var px = noiseTex.GetPixels32();
            for (int i = 0; i < px.Length; i++)
            {
                byte v = (byte)Random.Range(0, 255);
                px[i] = new Color32(v, v, v, (byte)Random.Range(0, 70));
            }
            noiseTex.SetPixels32(px);
            noiseTex.Apply();
        }

        public void OnPointerClick(PointerEventData e)
        {
            var rt = feed.rectTransform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, e.pressEventCamera, out var local)) return;
            var r = rt.rect;
            var uv = new Vector2((local.x - r.x) / r.width, (local.y - r.y) / r.height);
            if (uv.x < 0 || uv.x > 1 || uv.y < 0 || uv.y > 1) return;
            string id = room.Pick(uv);
            if (id != null) GameManager.I.OnRoomTapped(id);
        }
    }
}
