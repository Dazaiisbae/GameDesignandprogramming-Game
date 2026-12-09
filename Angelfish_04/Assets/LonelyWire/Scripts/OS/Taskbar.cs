using UnityEngine;
using UnityEngine.UI;
using TMPro;

// The bar along the bottom: start button, open-window tabs, monitor power,
// sound toggle, and the clock.
namespace LonelyWire
{
    public class Taskbar : MonoBehaviour
    {
        public Button startButton;
        public RectTransform startMenu;
        public RectTransform tabsRoot;
        public Button powerButton;
        public Button muteButton;
        public TextMeshProUGUI muteLabel;
        public TextMeshProUGUI clockText;

        Image chatTab;

        void Awake()
        {
            startButton.onClick.AddListener(ToggleMenu);
            powerButton.onClick.AddListener(() => GameManager.I.ToggleMonitor());
            muteButton.onClick.AddListener(() =>
            {
                bool muted = AudioManager.I.ToggleMute();
                muteLabel.text = muted ? "Sound off" : "Sound on";
            });
            startMenu.gameObject.SetActive(false);
        }

        void Update()
        {
            // The Messenger tab flashes pink when angelfish is waiting on you.
            if (chatTab == null) return;
            bool flash = ChatManager.I.NeedsAttention && GameManager.I.desktop.Top != "chat";
            chatTab.color = flash && Mathf.Repeat(Time.time, .8f) < .4f ? Palette.Rose : new Color(1, 1, 1, .25f);
        }

        public void SetClock(GameState s)
        {
            int t = ((s.minutes % 1440) + 1440) % 1440;
            int h = t / 60, m = t % 60;
            int h12 = h % 12 == 0 ? 12 : h % 12;
            string date = s.night >= 5 ? "11/12/02" : "11/" + (11 + s.night) + "/02";
            clockText.text = h12 + ":" + m.ToString("00") + (h < 12 ? " AM" : " PM") + "\n" + date;
        }

        public void Refresh()
        {
            UIKit.Clear(tabsRoot);
            chatTab = null;
            var desk = GameManager.I != null ? GameManager.I.desktop : null;
            if (desk == null) return;
            foreach (var w in desk.OpenWindows())
            {
                string id = w.appId;
                var b = UIKit.MakeButton(tabsRoot, w.displayName, 20, new Color(1, 1, 1, desk.Top == id ? .45f : .25f), Color.white,
                    () => desk.Focus(id), 48);
                UIKit.Layout(b, -1, -1, 170);
                if (id == "chat") chatTab = b.GetComponent<Image>();
            }
        }

        void ToggleMenu()
        {
            AudioManager.I.Click();
            bool show = !startMenu.gameObject.activeSelf;
            startMenu.gameObject.SetActive(show);
            if (!show) return;

            UIKit.Clear(startMenu);
            var s = GameManager.I.S;
            foreach (var icon in GameManager.I.desktop.icons)
            {
                if (s.night < icon.minNight) continue;
                var app = GameManager.I.desktop.Get(icon.appId);
                string id = icon.appId;
                UIKit.MakeButton(startMenu, app.displayName, 22, Palette.Paper, Palette.Ink, () => { startMenu.gameObject.SetActive(false); GameManager.I.desktop.Open(id); });
            }
            UIKit.MakeButton(startMenu, "Turn off monitor", 22, Palette.Paper, Palette.Ink, () => { startMenu.gameObject.SetActive(false); GameManager.I.ToggleMonitor(); });
            UIKit.MakeButton(startMenu, "Turn off computer", 22, Palette.Paper, Palette.Ink, () => { startMenu.gameObject.SetActive(false); GameManager.I.TryShutDown(); });
        }
    }
}
