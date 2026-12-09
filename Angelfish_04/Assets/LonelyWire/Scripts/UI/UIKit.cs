using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Small helpers for making UI from code: panels, text, buttons, scroll views.
// The apps use these for things that change at runtime (reply buttons, file lists),
// and the scene builder uses them to build the scene once.
namespace LonelyWire
{
    public static class Palette
    {
        public static readonly Color Ink = UIKit.Hex("#0d1a40");
        public static readonly Color Paper = UIKit.Hex("#eef3fb");
        public static readonly Color White = Color.white;
        public static readonly Color Dusk = UIKit.Hex("#1d3478");
        public static readonly Color DuskGlow = UIKit.Hex("#6f8fe8");
        public static readonly Color TitleBar = UIKit.Hex("#3d6ad8");
        public static readonly Color Taskbar = UIKit.Hex("#2a4fb0");
        public static readonly Color Orb = UIKit.Hex("#2c8be0");
        public static readonly Color Close = UIKit.Hex("#e0507a");
        public static readonly Color Rose = UIKit.Hex("#c2187c");
        public static readonly Color Moth = UIKit.Hex("#3f6ee0");
        public static readonly Color Muted = UIKit.Hex("#6a7ba3");
        public static readonly Color Gloss = UIKit.Hex("#d7e5ff");
        public static readonly Color ChoicesBg = UIKit.Hex("#c6d4ee");
        public static readonly Color NightPage = UIKit.Hex("#170c2a");
        public static readonly Color NightText = UIKit.Hex("#f3e6ff");
        public static readonly Color NightLink = UIKit.Hex("#9fd0ff");
        public static readonly Color Link = UIKit.Hex("#2347c9");
        public static readonly Color Phosphor = UIKit.Hex("#a9d4ff");
        public static readonly Color NotePaper = UIKit.Hex("#fffef4");
    }

    public static class UIKit
    {
        public static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out var c);
            return c;
        }

        public static RectTransform MakeRect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        public static void Stretch(RectTransform r, float left = 0, float top = 0, float right = 0, float bottom = 0)
        {
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.pivot = new Vector2(.5f, .5f);
            r.offsetMin = new Vector2(left, bottom);
            r.offsetMax = new Vector2(-right, -top);
        }

        // Place at an anchor point (0..1) with a position offset and size.
        public static void Place(RectTransform r, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            r.anchorMin = anchor; r.anchorMax = anchor; r.pivot = anchor;
            r.anchoredPosition = pos; r.sizeDelta = size;
        }

        public static Image MakePanel(string name, Transform parent, Color color)
        {
            var img = MakeRect(name, parent).gameObject.AddComponent<Image>();
            img.color = color;
            return img;
        }

        public static TextMeshProUGUI MakeText(string name, Transform parent, string text, float size, Color color,
            TextAlignmentOptions align = TextAlignmentOptions.TopLeft)
        {
            var t = MakeRect(name, parent).gameObject.AddComponent<TextMeshProUGUI>();
            t.text = text; t.fontSize = size; t.color = color; t.alignment = align;
            t.raycastTarget = false;
            Wrap(t);
            return t;
        }

        // Long lines wrap onto the next line instead of running off the edge.
        public static void Wrap(TMP_Text t)
        {
#if UNITY_2023_2_OR_NEWER
            t.textWrappingMode = TextWrappingModes.Normal;
#else
            t.enableWordWrapping = true;
#endif
            t.overflowMode = TextOverflowModes.Overflow;
        }

        public static Button MakeButton(Transform parent, string label, float fontSize, Color bg, Color fg, Action onClick,
            float height = 56, TextAlignmentOptions align = TextAlignmentOptions.MidlineLeft)
        {
            var img = MakePanel("Button", parent, bg);
            var b = img.gameObject.AddComponent<Button>();
            var colors = b.colors; colors.highlightedColor = new Color(.92f, .95f, 1f); colors.pressedColor = new Color(.8f, .85f, .95f); b.colors = colors;
            var t = MakeText("Label", img.transform, label, fontSize, fg, align);
            Stretch(t.rectTransform, 16, 4, 16, 4);
            var le = img.gameObject.AddComponent<LayoutElement>();
            le.minHeight = height; le.preferredHeight = height;
            if (onClick != null) b.onClick.AddListener(() => onClick());
            return b;
        }

        public static LayoutElement Layout(Component c, float prefHeight = -1, float flexHeight = -1, float minWidth = -1)
        {
            var le = c.GetComponent<LayoutElement>();
            if (le == null) le = c.gameObject.AddComponent<LayoutElement>();
            if (prefHeight >= 0) { le.preferredHeight = prefHeight; le.minHeight = prefHeight; }
            if (flexHeight >= 0) le.flexibleHeight = flexHeight;
            if (minWidth >= 0) { le.minWidth = minWidth; le.preferredWidth = minWidth; }
            return le;
        }

        public static VerticalLayoutGroup VList(Component c, int padding = 0, float spacing = 0)
        {
            var v = c.gameObject.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(padding, padding, padding, padding);
            v.spacing = spacing;
            v.childControlWidth = true; v.childControlHeight = true;
            v.childForceExpandWidth = true; v.childForceExpandHeight = false;
            return v;
        }

        // A vertical scrolling list. Returns the Content object to put things in.
        public static RectTransform MakeScroll(Transform parent, Color bg, out ScrollRect scroll)
        {
            var root = MakePanel("Scroll", parent, bg);
            scroll = root.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 30;

            var viewport = MakeRect("Viewport", root.transform);
            Stretch(viewport);
            viewport.gameObject.AddComponent<RectMask2D>();

            var content = MakeRect("Content", viewport);
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1); content.pivot = new Vector2(.5f, 1);
            content.sizeDelta = Vector2.zero;
            VList(content, 18, 12);
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.viewport = viewport;
            scroll.content = content;
            return content;
        }

        public static void Clear(Transform t)
        {
            for (int i = t.childCount - 1; i >= 0; i--)
            {
                var c = t.GetChild(i).gameObject;
                c.SetActive(false);
                UnityEngine.Object.Destroy(c);
            }
        }

        // TextMeshPro treats <...> as formatting. This keeps story text exactly as written.
        public static string Plain(string s) => "<noparse>" + s + "</noparse>";
    }
}
