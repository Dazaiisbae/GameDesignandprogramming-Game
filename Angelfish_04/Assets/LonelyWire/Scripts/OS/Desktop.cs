using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// The fake computer: opens, closes and stacks windows, lays out the icons,
// and changes the wallpaper as the nights get worse.
namespace LonelyWire
{
    public class Desktop : MonoBehaviour
    {
        public Taskbar taskbar;
        public AppWindow[] windows;
        public DesktopIcon[] icons;

        [Header("Wallpaper")]
        public RawImage wallpaperRoom;   // Night 3+: the webcam feed becomes your wallpaper
        public RawImage wallpaperGrid;   // Night 5: everything turns to wireframe

        [Header("Icon layout")]
        public Vector2 iconStart = new Vector2(24, -24);
        public float iconSpacing = 140;

        readonly Dictionary<string, AppWindow> map = new Dictionary<string, AppWindow>();
        public string Top { get; private set; }

        void Awake()
        {
            foreach (var w in windows) map[w.appId] = w;
            if (wallpaperGrid != null) wallpaperGrid.texture = MakeGrid();
        }

        public AppWindow Get(string id) => map.TryGetValue(id, out var w) ? w : null;
        public T Get<T>(string id) where T : AppWindow => Get(id) as T;
        public bool IsOpen(string id) { var w = Get(id); return w != null && w.gameObject.activeSelf; }

        public void Open(string id)
        {
            var w = Get(id);
            if (w == null) return;
            if (!w.gameObject.activeSelf)
            {
                w.gameObject.SetActive(true);
                w.OnOpened();
                AudioManager.I.Click();
            }
            Focus(id);
        }

        public void Close(string id)
        {
            var w = Get(id);
            if (w == null || !w.gameObject.activeSelf) return;
            w.OnClosed();
            w.gameObject.SetActive(false);
            AudioManager.I.Click();
            if (Top == id) Top = null;
            taskbar.Refresh();
        }

        public void CloseAll()
        {
            foreach (var w in windows)
                if (w.gameObject.activeSelf) { w.OnClosed(); w.gameObject.SetActive(false); }
            Top = null;
            taskbar.Refresh();
        }

        public void Focus(string id)
        {
            var w = Get(id);
            if (w == null) return;
            w.transform.SetAsLastSibling();
            Top = id;
            taskbar.Refresh();
        }

        public List<AppWindow> OpenWindows()
        {
            var list = new List<AppWindow>();
            foreach (var w in windows) if (w.gameObject.activeSelf) list.Add(w);
            return list;
        }

        // ------------------------------------------------------------ per-night look
        public void ApplyNight(GameState s)
        {
            int slot = 0;
            bool shuffle = s.Has("iconsShuffled");
            foreach (var icon in icons)
            {
                bool show = s.night >= icon.minNight;
                icon.gameObject.SetActive(show);
                if (!show) continue;
                var r = (RectTransform)icon.transform;
                r.anchoredPosition = iconStart + new Vector2(0, -slot * iconSpacing);
                r.localRotation = Quaternion.identity;
                if (shuffle)
                {
                    r.anchoredPosition += new Vector2(Random.Range(0f, 260f), Random.Range(-40f, 40f));
                    r.localRotation = Quaternion.Euler(0, 0, Random.Range(-12f, 12f));
                }
                slot++;
            }
            if (wallpaperRoom != null) wallpaperRoom.gameObject.SetActive(s.Has("wallRoom"));
            if (wallpaperGrid != null) wallpaperGrid.gameObject.SetActive(s.night >= 5);
        }

        static Texture2D MakeGrid()
        {
            const int size = 32;
            var tex = new Texture2D(size, size) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point };
            var line = new Color(.55f, .75f, 1f, .35f);
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    tex.SetPixel(x, y, (x == 0 || y == 0) ? line : new Color(0, 0, 0, 0));
            tex.Apply();
            return tex;
        }
    }
}
