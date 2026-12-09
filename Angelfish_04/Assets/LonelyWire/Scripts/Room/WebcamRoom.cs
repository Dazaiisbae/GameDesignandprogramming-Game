using UnityEngine;

// Your bedroom, as a little 2D scene off to the side of the main camera.
// A second camera films it into a RenderTexture, which the Webcam app shows.
// Each night this turns pieces on and off to make the room wrong.
// To use your own art: swap the sprites on these objects. Nothing else changes.
namespace LonelyWire
{
    public class WebcamRoom : MonoBehaviour
    {
        public Camera webcamCamera;

        [Header("Window (one shows at a time)")]
        public GameObject windowCity;      // Nights 1-2
        public GameObject windowDesktop;   // Night 3: the window shows your own desktop
        public GameObject windowGrid;      // Night 4+

        [Header("Room pieces")]
        public Transform poster;           // upside down on Night 2 until you fix it
        public GameObject chairSideways;   // Nights 1-2
        public GameObject chairFacing;     // Night 3+: the kitchen chair faces you
        public GameObject figure;          // Night 4+: someone sitting in it
        public GameObject faceBox;         // Night 4+: "1 face detected"
        public GameObject writingSheMadeYou;
        public GameObject writing2026;
        public SpriteRenderer mirrorGlass;
        public Color mirrorNormal = new Color(.44f, .49f, .6f);
        public Color mirrorLit = new Color(.79f, .82f, .75f);

        [HideInInspector] public bool flashFigure;  // the figure flickers when she says "look behind you"
        int night;

        public void ApplyNight(GameState s)
        {
            night = s.night;
            windowCity.SetActive(night <= 2);
            windowDesktop.SetActive(night == 3);
            windowGrid.SetActive(night >= 4);

            poster.localRotation = Quaternion.Euler(0, 0, night == 2 && !s.Has("poster") ? 180 : 0);
            chairSideways.SetActive(night <= 2);
            chairFacing.SetActive(night >= 3);
            figure.SetActive(night >= 4);
            faceBox.SetActive(night >= 4);
            writingSheMadeYou.SetActive(night >= 4);
            writing2026.SetActive(night >= 5);
            mirrorGlass.color = night >= 4 ? mirrorLit : mirrorNormal;
        }

        void Update()
        {
            if (flashFigure) figure.SetActive(Random.value < .22f);
            else if (figure.activeSelf != (night >= 4)) figure.SetActive(night >= 4);
        }

        // uv is where you clicked on the webcam image (0..1). Returns the RoomObject's id, if any.
        public string Pick(Vector2 uv)
        {
            Vector3 world = webcamCamera.ViewportToWorldPoint(new Vector3(uv.x, uv.y, -webcamCamera.transform.localPosition.z));
            var hit = Physics2D.OverlapPoint(world);
            if (hit == null) return null;
            var obj = hit.GetComponentInParent<RoomObject>();
            return obj != null ? obj.id : null;
        }
    }
}
