#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

// Menu: Lonely Wire > Build Game Scene
// Builds the whole game scene once: camera, canvas, desktop, every window,
// every overlay screen, the webcam room, and wires all the Inspector references.
// After that it's a normal scene. Edit anything you like, and you never need to run this again.
namespace LonelyWire.EditorTools
{
    public static class SceneBuilder
    {
        const string Root = "Assets/LonelyWire";
        const string Generated = Root + "/Generated";
        const string ScenePath = Root + "/Scenes/LonelyWire.unity";

        static Sprite square, circle;

        [MenuItem("Lonely Wire/Build Game Scene")]
        public static void Build()
        {
            if (!TmpReady())
            {
                EditorUtility.DisplayDialog("Lonely Wire",
                    "TextMeshPro isn't set up yet.\n\nGo to Window > TextMeshPro > Import TMP Essential Resources, then run this again.", "OK");
                return;
            }
            if (!EditorUtility.DisplayDialog("Lonely Wire",
                "This creates a new scene at " + ScenePath + " with the whole game in it.\n\nIf that scene already exists it will be replaced.", "Build it", "Cancel"))
                return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Directory.CreateDirectory(Generated);
            Directory.CreateDirectory(Root + "/Scenes");
            square = MakeSprite("Square", 4, false);
            circle = MakeSprite("Circle", 64, true);
            var feed = MakeRenderTexture();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cam = MakeMainCamera();
            MakeEventSystem();

            var managers = new GameObject("Managers");
            var gm = Child(managers.transform, "GameManager").AddComponent<GameManager>();
            Child(managers.transform, "AudioManager").AddComponent<AudioManager>();
            var chat = Child(managers.transform, "ChatManager").AddComponent<ChatManager>();

            var room = BuildRoom(feed);
            var canvas = MakeCanvas(cam);

            // Order matters: later objects draw on top.
            gm.desktop = BuildDesktop(canvas, feed, room, chat);
            gm.chat = chat;
            gm.room = room;
            gm.mirror = BuildMirror(canvas);
            gm.voidScreen = BuildVoid(canvas);
            gm.thought = BuildThought(canvas);
            gm.toast = BuildToast(canvas);
            gm.boot = BuildBoot(canvas);
            gm.nightCard = BuildNightCard(canvas);
            gm.black = BuildBlack(canvas);
            gm.ending = BuildEnding(canvas);
            gm.title = BuildTitle(canvas);
            BuildScanlines(canvas);
            chat.voidScreen = gm.voidScreen;

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddToBuildSettings();
            EditorUtility.DisplayDialog("Lonely Wire", "Done! The scene is saved at " + ScenePath + ".\n\nPress Play.", "OK");
        }

        // ================================================================== basics
        static bool TmpReady()
        {
            try { return TMP_Settings.instance != null && TMP_Settings.defaultFontAsset != null; }
            catch { return false; }
        }

        static GameObject Child(Transform parent, string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go;
        }

        static Camera MakeMainCamera()
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5.4f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            go.transform.position = new Vector3(0, 0, -10);
            go.AddComponent<AudioListener>();
            return cam;
        }

        static void MakeEventSystem()
        {
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
#if ENABLE_LEGACY_INPUT_MANAGER
            go.AddComponent<StandaloneInputModule>();
#else
            var t = System.Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (t != null) go.AddComponent(t); else go.AddComponent<StandaloneInputModule>();
#endif
        }

        static RectTransform MakeCanvas(Camera cam)
        {
            var go = new GameObject("Canvas", typeof(RectTransform));
            var c = go.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceCamera;
            c.worldCamera = cam;
            c.planeDistance = 5;
            var s = go.AddComponent<CanvasScaler>();
            s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            s.referenceResolution = new Vector2(1920, 1080);
            s.matchWidthOrHeight = .5f;
            go.AddComponent<GraphicRaycaster>();
            return (RectTransform)go.transform;
        }

        static Sprite MakeSprite(string name, int size, bool round)
        {
            string path = Generated + "/" + name + ".png";
            if (!File.Exists(path))
            {
                var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                float r = size / 2f;
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        float a = 1;
                        if (round) { float d = Vector2.Distance(new Vector2(x + .5f, y + .5f), new Vector2(r, r)); a = Mathf.Clamp01(r - d + .5f); }
                        tex.SetPixel(x, y, new Color(1, 1, 1, a));
                    }
                File.WriteAllBytes(path, tex.EncodeToPNG());
                AssetDatabase.ImportAsset(path);
            }
            var imp = (TextureImporter)AssetImporter.GetAtPath(path);
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.spritePixelsPerUnit = size;          // every sprite is exactly 1 unit wide
            imp.filterMode = round ? FilterMode.Bilinear : FilterMode.Point;
            imp.alphaIsTransparency = true;
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        static RenderTexture MakeRenderTexture()
        {
            string path = Generated + "/WebcamFeed.renderTexture";
            var rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(path);
            if (rt == null)
            {
                rt = new RenderTexture(160, 120, 16) { filterMode = FilterMode.Point, name = "WebcamFeed" };
                AssetDatabase.CreateAsset(rt, path);
            }
            return rt;
        }

        static void AddToBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!scenes.Exists(s => s.path == ScenePath)) scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        static Color H(string hex) => UIKit.Hex(hex);

        static RawImage Raw(Transform parent, string name, Texture tex, Color c)
        {
            var ri = UIKit.MakeRect(name, parent).gameObject.AddComponent<RawImage>();
            ri.texture = tex; ri.color = c; ri.raycastTarget = false;
            return ri;
        }

        static TextMeshProUGUI Label(Button b) => b.GetComponentInChildren<TextMeshProUGUI>();

        static Image FullPanel(RectTransform canvas, string name, Color c)
        {
            var p = UIKit.MakePanel(name, canvas, c);
            UIKit.Stretch(p.rectTransform);
            return p;
        }

        // ================================================================== the webcam room
        // Room art is laid out on a 160x120 "pixel" grid (like a webcam image), 10 pixels per unit.
        static Vector3 P(float px, float py) => new Vector3((px - 80f) / 10f, (60f - py) / 10f, 0);

        static GameObject Q(Transform parent, string name, float x, float y, float w, float h, string hex, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = P(x + w / 2f, y + h / 2f);
            go.transform.localScale = new Vector3(w / 10f, h / 10f, 1);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = square; sr.color = H(hex); sr.sortingOrder = order;
            return go;
        }

        static GameObject Dot(Transform parent, string name, float cx, float cy, float r, string hex, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = P(cx, cy);
            go.transform.localScale = Vector3.one * (2 * r / 10f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = circle; sr.color = H(hex); sr.sortingOrder = order;
            return go;
        }

        static Transform Group(Transform parent, string name) => Child(parent, name).transform;

        static void Clickable(GameObject go, string id)
        {
            go.AddComponent<BoxCollider2D>();
            go.AddComponent<RoomObject>().id = id;
        }

        static GameObject WorldText(Transform parent, string name, string text, float x, float y, float w, float h, string hex, int order)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var tmp = go.AddComponent<TextMeshPro>();
            tmp.text = text; tmp.color = H(hex); tmp.fontStyle = FontStyles.Bold;
            tmp.enableAutoSizing = true; tmp.fontSizeMin = .5f; tmp.fontSizeMax = 12;
            tmp.alignment = TextAlignmentOptions.Left;
            tmp.rectTransform.sizeDelta = new Vector2(w / 10f, h / 10f);
            go.transform.localPosition = P(x + w / 2f, y + h / 2f);
            tmp.sortingOrder = order;
            return go;
        }

        static WebcamRoom BuildRoom(RenderTexture feed)
        {
            var rootGO = new GameObject("WebcamRoom");
            rootGO.transform.position = new Vector3(1000, 0, 0);   // far away from the main camera
            var room = rootGO.AddComponent<WebcamRoom>();
            var t = rootGO.transform;

            var camGO = Child(t, "WebcamCamera");
            camGO.transform.localPosition = new Vector3(0, 0, -10);
            var cam = camGO.AddComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = 6;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.black;
            cam.targetTexture = feed;
            room.webcamCamera = cam;

            Q(t, "Wall", 0, 0, 160, 120, "#4a5470", 0);
            Q(t, "Floor", 0, 84, 160, 36, "#2c3244", 1);
            Q(t, "CeilingTrim", 0, 0, 160, 8, "#3b4460", 1);
            var stars = Group(t, "CeilingStars");
            foreach (var s in new[] { new Vector2(20, 3), new Vector2(48, 5), new Vector2(90, 2), new Vector2(118, 4), new Vector2(140, 3) })
                Q(stars, "Star", s.x, s.y, 2, 2, "#8d98b4", 2);

            // window, three versions
            Q(t, "WindowFrame", 10, 20, 36, 34, "#202638", 2);
            var city = Group(t, "Window_City");
            Q(city, "Sky", 12, 22, 32, 30, "#24356e", 3);
            Q(city, "Building1", 12, 40, 8, 12, "#101a3a", 4); Q(city, "Building2", 22, 34, 6, 18, "#101a3a", 4);
            Q(city, "Building3", 30, 38, 9, 14, "#101a3a", 4); Q(city, "Building4", 40, 30, 4, 22, "#101a3a", 4);
            Q(city, "Light1", 24, 38, 1, 1, "#d8e0a0", 5); Q(city, "Light2", 33, 42, 1, 1, "#d8e0a0", 5); Q(city, "Light3", 41, 34, 1, 1, "#d8e0a0", 5);
            var deskWin = Group(t, "Window_Desktop");
            Q(deskWin, "Screen", 12, 22, 32, 30, "#3d63d8", 3);
            for (int i = 0; i < 3; i++) Q(deskWin, "Icon", 14, 24 + i * 8, 4, 4, "#dfe8ff", 4);
            Q(deskWin, "Taskbar", 12, 48, 32, 4, "#1f3c9e", 4);
            var grid = Group(t, "Window_Grid");
            Q(grid, "Void", 12, 22, 32, 30, "#05070c", 3);
            for (int i = 0; i <= 32; i += 6) Q(grid, "LineV", 12 + i, 22, .6f, 30, "#7d8fb8", 4);
            for (int j = 0; j <= 30; j += 6) Q(grid, "LineH", 12, 22 + j, 32, .6f, "#7d8fb8", 4);
            Q(t, "WindowBarV", 27, 20, 2, 34, "#202638", 6);
            Q(t, "WindowBarH", 10, 36, 36, 2, "#202638", 6);

            // mirror
            var mirror = Q(t, "Mirror", 52, 24, 12, 26, "#202638", 2);
            Clickable(mirror, "mirror");
            var glass = Q(t, "MirrorGlass", 54, 26, 8, 22, "#6f7d98", 3);

            // poster (rotates around its center)
            var poster = Child(t, "Poster").transform;
            poster.localPosition = P(100, 40);
            var posterBack = Q(t, "PosterBack", 88, 25, 24, 30, "#b05a8c", 3);
            var posterHead = Dot(t, "PosterHead", 100, 34, 5, "#f0d0e8", 4);
            var posterBody = Q(t, "PosterBody", 94, 40, 12, 11, "#f0d0e8", 4);
            var posterBand = Q(t, "PosterBand", 90, 51, 20, 2, "#2a1030", 4);
            foreach (var g in new[] { posterBack, posterHead, posterBody, posterBand }) g.transform.SetParent(poster, true);
            Clickable(posterBack, "poster");

            // writing on the wall
            var w1 = WorldText(t, "Writing_SheMadeYou", "SHE MADE YOU", 8, 66, 60, 10, "#16080c", 6);
            var w2 = WorldText(t, "Writing_2026", "IT'S 2026", 66, 58, 40, 10, "#16080c", 6);

            // door
            var door = Q(t, "Door", 132, 16, 24, 70, "#2a2f42", 2);
            Clickable(door, "door");
            Q(t, "DoorKnob", 150, 52, 3, 3, "#9a9a88", 3);

            // bed
            Q(t, "Bed", 78, 78, 54, 22, "#5d6890", 4);
            Q(t, "Pillow", 80, 74, 16, 8, "#7e8ab0", 5);

            // the kitchen chair: sideways, then facing you
            var side = Group(t, "KitchenChair_Sideways");
            Q(side, "Back", 140, 62, 3, 30, "#1c2030", 6); Q(side, "Seat", 140, 78, 14, 3, "#1c2030", 6); Q(side, "Leg", 152, 78, 2, 14, "#1c2030", 6);
            var facing = Group(t, "KitchenChair_Facing");
            Q(facing, "Top", 112, 66, 16, 3, "#1c2030", 6); Q(facing, "Seat", 112, 80, 16, 3, "#1c2030", 6);
            Q(facing, "LegL", 112, 69, 2, 24, "#1c2030", 6); Q(facing, "LegR", 126, 69, 2, 24, "#1c2030", 6);

            // someone in the chair
            var figure = Group(t, "Figure");
            Dot(figure, "Head", 120, 61, 5, "#030305", 8);
            Q(figure, "Body", 114, 66, 12, 16, "#030305", 8);
            Q(figure, "LegL", 115, 82, 4, 10, "#030305", 8); Q(figure, "LegR", 121, 82, 4, 10, "#030305", 8);
            var faceBox = Group(t, "FaceDetectBox");
            Q(faceBox, "Top", 113, 55, 14, .6f, "#9fffb5", 9); Q(faceBox, "Bottom", 113, 68.4f, 14, .6f, "#9fffb5", 9);
            Q(faceBox, "Left", 113, 55, .6f, 14, "#9fffb5", 9); Q(faceBox, "Right", 126.4f, 55, .6f, 14, "#9fffb5", 9);

            // your desk chair, empty, closest to the camera
            Q(t, "DeskChair", 56, 86, 40, 34, "#14161f", 10);
            Q(t, "DeskChairCushion", 60, 90, 32, 30, "#1f2330", 11);

            room.windowCity = city.gameObject; room.windowDesktop = deskWin.gameObject; room.windowGrid = grid.gameObject;
            room.poster = poster; room.chairSideways = side.gameObject; room.chairFacing = facing.gameObject;
            room.figure = figure.gameObject; room.faceBox = faceBox.gameObject;
            room.writingSheMadeYou = w1; room.writing2026 = w2;
            room.mirrorGlass = glass.GetComponent<SpriteRenderer>();
            return room;
        }

        // ================================================================== desktop
        static Desktop BuildDesktop(RectTransform canvas, RenderTexture feed, WebcamRoom room, ChatManager chat)
        {
            var root = UIKit.MakeRect("Desktop", canvas);
            UIKit.Stretch(root);
            var desktop = root.gameObject.AddComponent<Desktop>();

            var wall = UIKit.MakePanel("Wallpaper", root, Palette.Dusk);
            UIKit.Stretch(wall.rectTransform);
            var glow = UIKit.MakePanel("WallpaperGlow", root, new Color(.44f, .56f, .91f, .5f));
            glow.sprite = circle; glow.raycastTarget = false;
            UIKit.Place(glow.rectTransform, new Vector2(1, 1), new Vector2(420, 520), new Vector2(1900, 1500));

            var wallRoom = Raw(root, "WallpaperRoom", feed, new Color(.35f, .5f, .9f, 1));
            UIKit.Stretch(wallRoom.rectTransform);
            wallRoom.gameObject.SetActive(false);
            var wallGrid = Raw(root, "WallpaperGrid", null, Color.white);
            UIKit.Stretch(wallGrid.rectTransform);
            wallGrid.uvRect = new Rect(0, 0, 60, 34);
            wallGrid.gameObject.SetActive(false);

            var icons = UIKit.MakeRect("Icons", root);
            UIKit.Stretch(icons, 0, 0, 0, 64);
            var iconList = new[]
            {
                Icon(icons, "chat", "Messenger", "M", "#ff8fcf", 1),
                Icon(icons, "web", "Orbit", "O", "#7fc6ff", 1),
                Icon(icons, "disc", "Discman", "D", "#d8c8ff", 1),
                Icon(icons, "cam", "Webcam", "W", "#8fe8a8", 1),
                Icon(icons, "files", "My Files", "F", "#ffe08a", 2),
                Icon(icons, "texts", "Texts", "T", "#ffb38a", 3),
            };

            var windows = UIKit.MakeRect("Windows", root);
            UIKit.Stretch(windows, 0, 0, 0, 64);
            var chatWin = BuildChat(windows);
            chat.window = chatWin;
            desktop.windows = new AppWindow[]
            {
                chatWin, BuildBrowser(windows), BuildDiscman(windows), BuildWebcam(windows, feed, room), BuildFiles(windows), BuildTexts(windows)
            };
            desktop.icons = iconList;
            desktop.wallpaperRoom = wallRoom;
            desktop.wallpaperGrid = wallGrid;
            desktop.taskbar = BuildTaskbar(root);
            return desktop;
        }

        static DesktopIcon Icon(RectTransform parent, string appId, string label, string letter, string hex, int minNight)
        {
            var bg = UIKit.MakePanel("Icon_" + label, parent, new Color(1, 1, 1, 0));
            var r = bg.rectTransform;
            r.anchorMin = r.anchorMax = new Vector2(0, 1); r.pivot = new Vector2(0, 1);
            r.sizeDelta = new Vector2(130, 130);
            bg.gameObject.AddComponent<Button>();

            var art = UIKit.MakePanel("Art", r, H(hex));
            UIKit.Place(art.rectTransform, new Vector2(.5f, 1), new Vector2(0, -8), new Vector2(76, 76));
            art.raycastTarget = false;
            var letterText = UIKit.MakeText("Letter", art.transform, letter, 40, Palette.Ink, TextAlignmentOptions.Center);
            UIKit.Stretch(letterText.rectTransform);
            var name = UIKit.MakeText("Label", r, label, 20, Color.white, TextAlignmentOptions.Top);
            UIKit.Place(name.rectTransform, new Vector2(.5f, 0), new Vector2(0, 4), new Vector2(140, 36));

            var icon = bg.gameObject.AddComponent<DesktopIcon>();
            icon.appId = appId; icon.minNight = minNight;
            return icon;
        }

        // A window: title bar, close button, and an empty Body for the app's content.
        static T Window<T>(RectTransform parent, string id, string taskbarName, string title, Vector2 pos, Vector2 size) where T : AppWindow
        {
            var win = UIKit.MakePanel("Window_" + taskbarName, parent, Palette.Paper);
            UIKit.Place(win.rectTransform, new Vector2(.5f, .5f), pos, size);

            var bar = UIKit.MakePanel("TitleBar", win.transform, Palette.TitleBar);
            var br = bar.rectTransform;
            br.anchorMin = new Vector2(0, 1); br.anchorMax = new Vector2(1, 1); br.pivot = new Vector2(.5f, 1);
            br.sizeDelta = new Vector2(0, 48); br.anchoredPosition = Vector2.zero;
            var titleText = UIKit.MakeText("Title", bar.transform, title, 22, Color.white, TextAlignmentOptions.MidlineLeft);
            titleText.fontStyle = FontStyles.Bold;
            UIKit.Stretch(titleText.rectTransform, 16, 0, 64, 0);
            var close = UIKit.MakeButton(bar.transform, "X", 22, Palette.Close, Color.white, null, 36, TextAlignmentOptions.Center);
            UIKit.Place((RectTransform)close.transform, new Vector2(1, .5f), new Vector2(-8, 0), new Vector2(40, 36));
            bar.gameObject.AddComponent<WindowDragger>().window = win.rectTransform;

            var body = UIKit.MakeRect("Body", win.transform);
            UIKit.Stretch(body, 0, 48, 0, 0);

            var app = win.gameObject.AddComponent<T>();
            app.appId = id; app.displayName = taskbarName;
            app.titleText = titleText; app.closeButton = close; app.body = body;
            win.gameObject.SetActive(false);
            return app;
        }

        static ChatWindow BuildChat(RectTransform parent)
        {
            var w = Window<ChatWindow>(parent, "chat", "Messenger", "wire messenger: angelfish_04", new Vector2(-560, 10), new Vector2(640, 840));
            UIKit.VList(w.body);
            var hint = UIKit.MakePanel("HintBar", w.body, Palette.Rose);
            UIKit.Layout(hint, 48);
            var hintText = UIKit.MakeText("HintText", hint.transform, "", 20, Color.white, TextAlignmentOptions.MidlineLeft);
            UIKit.Stretch(hintText.rectTransform, 16, 0, 16, 0);
            var content = UIKit.MakeScroll(w.body, Color.white, out var scroll);
            UIKit.Layout(scroll, -1, 1);
            var log = UIKit.MakeText("Log", content, "", 24, Palette.Ink);
            var typing = UIKit.MakeText("Typing", w.body, "", 18, Palette.Muted, TextAlignmentOptions.MidlineLeft);
            typing.margin = new Vector4(18, 0, 18, 0);
            UIKit.Layout(typing, 32);
            var choices = UIKit.MakePanel("Choices", w.body, Palette.ChoicesBg);
            UIKit.VList(choices, 12, 8);

            w.hintBar = hint.gameObject; w.hintText = hintText; w.logText = log; w.scroll = scroll;
            w.typingText = typing; w.choicesRoot = choices.rectTransform;
            hint.gameObject.SetActive(false);
            choices.gameObject.SetActive(false);
            return w;
        }

        static BrowserApp BuildBrowser(RectTransform parent)
        {
            var w = Window<BrowserApp>(parent, "web", "Orbit", "Orbit", new Vector2(330, 10), new Vector2(820, 800));
            UIKit.VList(w.body);
            var bar = UIKit.MakePanel("AddressBar", w.body, H("#d7e2f6"));
            UIKit.Layout(bar, 60, 0);   // flexible height 0: the bar stays 60 tall
            var hl = bar.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.padding = new RectOffset(8, 8, 8, 8); hl.spacing = 8;
            hl.childControlWidth = true; hl.childControlHeight = true; hl.childForceExpandWidth = false; hl.childForceExpandHeight = true;
            var home = UIKit.MakeButton(bar.transform, "Home", 20, Color.white, Palette.Ink, null, 44, TextAlignmentOptions.Center);
            UIKit.Layout(home, -1, -1, 100);
            var addr = UIKit.MakePanel("Address", bar.transform, Color.white);
            UIKit.Layout(addr).flexibleWidth = 1;
            var url = UIKit.MakeText("Url", addr.transform, "orbit://home", 20, Palette.Ink, TextAlignmentOptions.MidlineLeft);
            UIKit.Stretch(url.rectTransform, 12, 0, 12, 0);
            var content = UIKit.MakeScroll(w.body, Color.white, out var scroll);
            UIKit.Layout(scroll, -1, 1);

            w.addressText = url; w.homeButton = home; w.pageBackground = scroll.GetComponent<Image>();
            w.content = content; w.scroll = scroll;
            return w;
        }

        static DiscmanApp BuildDiscman(RectTransform parent)
        {
            var w = Window<DiscmanApp>(parent, "disc", "Discman", "Discman", new Vector2(420, 10), new Vector2(520, 780));
            var bg = UIKit.MakePanel("Case", w.body, H("#b9c9ea"));
            UIKit.Stretch(bg.rectTransform);

            var cd = UIKit.MakePanel("CD", bg.transform, H("#e9e2ff"));
            cd.sprite = circle;
            var cr = cd.rectTransform;
            cr.anchorMin = cr.anchorMax = new Vector2(.5f, 1); cr.pivot = new Vector2(.5f, .5f);
            cr.sizeDelta = new Vector2(260, 260); cr.anchoredPosition = new Vector2(0, -160);
            var stripe = UIKit.MakePanel("Shine", cd.transform, H("#c6f0ff"));
            UIKit.Place(stripe.rectTransform, new Vector2(.5f, .5f), Vector2.zero, new Vector2(240, 34));
            stripe.rectTransform.pivot = new Vector2(.5f, .5f);
            var hole = UIKit.MakePanel("Hole", cd.transform, H("#b9c9ea"));
            hole.sprite = circle;
            UIKit.Place(hole.rectTransform, new Vector2(.5f, .5f), Vector2.zero, new Vector2(54, 54));
            hole.rectTransform.pivot = new Vector2(.5f, .5f);

            var lcd = UIKit.MakePanel("Screen", bg.transform, H("#9fb58e"));
            UIKit.Place(lcd.rectTransform, new Vector2(.5f, 1), new Vector2(0, -310), new Vector2(420, 90));
            var lcdText = UIKit.MakeText("ScreenText", lcd.transform, "", 24, H("#1d2a16"), TextAlignmentOptions.Center);
            UIKit.Stretch(lcdText.rectTransform, 8, 4, 8, 4);

            var row = UIKit.MakeRect("Buttons", bg.transform);
            UIKit.Place(row, new Vector2(.5f, 1), new Vector2(0, -420), new Vector2(420, 60));
            var hl = row.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.spacing = 12; hl.childControlWidth = true; hl.childControlHeight = true; hl.childForceExpandWidth = true; hl.childForceExpandHeight = true;
            var swap = UIKit.MakeButton(row, "Swap CD", 22, Palette.Gloss, Palette.Ink, null, 56, TextAlignmentOptions.Center);
            var play = UIKit.MakeButton(row, "Play", 22, Palette.Gloss, Palette.Ink, null, 56, TextAlignmentOptions.Center);
            var notes = UIKit.MakeButton(bg.transform, "Liner notes", 22, Palette.Gloss, Palette.Ink, null, 56, TextAlignmentOptions.Center);
            UIKit.Place((RectTransform)notes.transform, new Vector2(.5f, 1), new Vector2(0, -492), new Vector2(420, 56));

            var liner = UIKit.MakePanel("LinerNotes", bg.transform, Palette.NotePaper);
            UIKit.Place(liner.rectTransform, new Vector2(.5f, 1), new Vector2(0, -562), new Vector2(460, 170));
            var sticky = UIKit.MakePanel("StickyNote", liner.transform, H("#fff59a"));
            UIKit.Place(sticky.rectTransform, new Vector2(0, 1), new Vector2(16, -16), new Vector2(150, 64));
            sticky.rectTransform.localRotation = Quaternion.Euler(0, 0, 4);
            var stickyText = UIKit.MakeText("Text", sticky.transform, "lantern", 30, H("#3a2a10"), TextAlignmentOptions.Center);
            UIKit.Stretch(stickyText.rectTransform);
            var linerText = UIKit.MakeText("LinerText", liner.transform, "", 20, Palette.Ink);
            UIKit.Stretch(linerText.rectTransform, 182, 14, 14, 14);
            liner.gameObject.SetActive(false);

            w.cdArt = cr; w.screenText = lcdText; w.playButton = play; w.playLabel = Label(play);
            w.swapButton = swap; w.notesButton = notes; w.linerPanel = liner.gameObject; w.linerText = linerText;
            w.stickyNote = sticky.gameObject;
            return w;
        }

        static WebcamApp BuildWebcam(RectTransform parent, RenderTexture feed, WebcamRoom room)
        {
            var w = Window<WebcamApp>(parent, "cam", "Webcam", "Webcam", new Vector2(330, 20), new Vector2(800, 700));
            var bg = UIKit.MakePanel("Black", w.body, Color.black);
            UIKit.Stretch(bg.rectTransform);
            var image = Raw(bg.transform, "Feed", feed, new Color(.55f, 1f, .7f));
            image.raycastTarget = true;   // so you can click things in the room
            UIKit.Place(image.rectTransform, new Vector2(.5f, 1), new Vector2(0, -20), new Vector2(736, 552));
            var noise = Raw(image.transform, "Static", null, Color.white);
            UIKit.Stretch(noise.rectTransform);
            var rec = UIKit.MakeText("REC", image.transform, "REC", 22, H("#ff5a5a"));
            UIKit.Stretch(rec.rectTransform, 14, 10, 14, 10);
            var label = UIKit.MakeText("Label", bg.transform, "cam01  live", 20, H("#9fffb5"), TextAlignmentOptions.Center);
            UIKit.Place(label.rectTransform, new Vector2(.5f, 0), new Vector2(0, 14), new Vector2(700, 40));

            w.feed = image; w.staticNoise = noise; w.label = label; w.room = room;
            return w;
        }

        static FilesApp BuildFiles(RectTransform parent)
        {
            var w = Window<FilesApp>(parent, "files", "My Files", "My Files", new Vector2(330, 0), new Vector2(700, 720));
            var content = UIKit.MakeScroll(w.body, Color.white, out var scroll);
            UIKit.Stretch((RectTransform)scroll.transform);
            w.content = content; w.scroll = scroll; w.background = scroll.GetComponent<Image>();
            return w;
        }

        static TextsApp BuildTexts(RectTransform parent)
        {
            var w = Window<TextsApp>(parent, "texts", "Texts", "Phone Sync", new Vector2(420, 0), new Vector2(560, 640));
            var content = UIKit.MakeScroll(w.body, Color.white, out var scroll);
            UIKit.Stretch((RectTransform)scroll.transform);
            w.content = content;
            return w;
        }

        static Taskbar BuildTaskbar(RectTransform desktop)
        {
            var bar = UIKit.MakePanel("Taskbar", desktop, Palette.Taskbar);
            var r = bar.rectTransform;
            r.anchorMin = new Vector2(0, 0); r.anchorMax = new Vector2(1, 0); r.pivot = new Vector2(.5f, 0);
            r.sizeDelta = new Vector2(0, 64); r.anchoredPosition = Vector2.zero;
            var tb = bar.gameObject.AddComponent<Taskbar>();

            var hl = bar.gameObject.AddComponent<HorizontalLayoutGroup>();
            hl.padding = new RectOffset(8, 12, 8, 8); hl.spacing = 10; hl.childAlignment = TextAnchor.MiddleLeft;
            hl.childControlWidth = true; hl.childControlHeight = true; hl.childForceExpandWidth = false; hl.childForceExpandHeight = true;

            var start = UIKit.MakeButton(bar.transform, "orbit", 24, Palette.Orb, Color.white, null, 48, TextAlignmentOptions.Center);
            UIKit.Layout(start, -1, -1, 140);
            var tabs = UIKit.MakeRect("Tabs", bar.transform);
            tabs.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1;
            var thl = tabs.gameObject.AddComponent<HorizontalLayoutGroup>();
            thl.spacing = 6; thl.childControlWidth = true; thl.childControlHeight = true; thl.childForceExpandWidth = false; thl.childForceExpandHeight = true;
            var power = UIKit.MakeButton(bar.transform, "PWR", 20, new Color(1, 1, 1, .15f), Color.white, null, 48, TextAlignmentOptions.Center);
            UIKit.Layout(power, -1, -1, 90);
            var mute = UIKit.MakeButton(bar.transform, "Sound on", 20, new Color(1, 1, 1, .15f), Color.white, null, 48, TextAlignmentOptions.Center);
            UIKit.Layout(mute, -1, -1, 140);
            var clock = UIKit.MakeText("Clock", bar.transform, "11:47 PM\n11/12/02", 20, Color.white, TextAlignmentOptions.Center);
            UIKit.Layout(clock, -1, -1, 140);

            var menu = UIKit.MakePanel("StartMenu", desktop, Palette.Paper);
            UIKit.Place(menu.rectTransform, new Vector2(0, 0), new Vector2(8, 72), new Vector2(340, 0));
            UIKit.VList(menu, 8, 4);
            menu.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            tb.startButton = start; tb.startMenu = menu.rectTransform; tb.tabsRoot = tabs;
            tb.powerButton = power; tb.muteButton = mute; tb.muteLabel = Label(mute); tb.clockText = clock;
            return tb;
        }

        // ================================================================== overlay screens
        static MirrorScreen BuildMirror(RectTransform canvas)
        {
            var root = FullPanel(canvas, "MirrorScreen", Color.black);
            var ms = root.gameObject.AddComponent<MirrorScreen>();
            var refl = UIKit.MakeRect("Reflection", root.transform);
            UIKit.Stretch(refl);
            var cg = refl.gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false;

            // someone else's room: a lit window, a desk, and her
            var win = UIKit.MakePanel("OtherWindow", refl, H("#5d6a7a"));
            UIKit.Place(win.rectTransform, new Vector2(.5f, .5f), new Vector2(520, 160), new Vector2(420, 520));
            var barV = UIKit.MakePanel("WindowBarV", win.transform, Color.black);
            UIKit.Place(barV.rectTransform, new Vector2(.5f, .5f), Vector2.zero, new Vector2(16, 520));
            barV.rectTransform.pivot = new Vector2(.5f, .5f);
            var barH = UIKit.MakePanel("WindowBarH", win.transform, Color.black);
            UIKit.Place(barH.rectTransform, new Vector2(.5f, .5f), Vector2.zero, new Vector2(420, 16));
            barH.rectTransform.pivot = new Vector2(.5f, .5f);
            var desk = UIKit.MakePanel("Desk", refl, H("#1c1e22"));
            var dr = desk.rectTransform;
            dr.anchorMin = new Vector2(0, 0); dr.anchorMax = new Vector2(1, 0); dr.pivot = new Vector2(.5f, 0); dr.sizeDelta = new Vector2(0, 240);
            var head = UIKit.MakePanel("Head", refl, H("#0b0c0e")); head.sprite = circle;
            UIKit.Place(head.rectTransform, new Vector2(.5f, .5f), new Vector2(-120, 60), new Vector2(260, 260));
            var bun = UIKit.MakePanel("HairBun", refl, H("#0b0c0e")); bun.sprite = circle;
            UIKit.Place(bun.rectTransform, new Vector2(.5f, .5f), new Vector2(-120, 230), new Vector2(110, 110));
            var shoulders = UIKit.MakePanel("Shoulders", refl, H("#0b0c0e"));
            UIKit.Place(shoulders.rectTransform, new Vector2(.5f, 0), new Vector2(-120, 0), new Vector2(560, 380));
            var mug = UIKit.MakePanel("Mug", refl, H("#202226"));
            UIKit.Place(mug.rectTransform, new Vector2(.5f, 0), new Vector2(260, 200), new Vector2(80, 100));
            foreach (var img in refl.GetComponentsInChildren<Image>()) img.raycastTarget = false;

            ms.reflection = cg;
            root.gameObject.SetActive(false);
            return ms;
        }

        static VoidScreen BuildVoid(RectTransform canvas)
        {
            var root = FullPanel(canvas, "VoidScreen", Color.black);
            var vs = root.gameObject.AddComponent<VoidScreen>();
            var lines = UIKit.MakeText("Lines", root.transform, "", 34, H("#dfe7f7"), TextAlignmentOptions.BottomLeft);
            UIKit.Stretch(lines.rectTransform, 260, 100, 260, 430);
            var typing = UIKit.MakeText("Typing", root.transform, "", 30, H("#55607a"), TextAlignmentOptions.MidlineLeft);
            UIKit.Place(typing.rectTransform, new Vector2(.5f, 0), new Vector2(0, 370), new Vector2(1400, 44));
            var choices = UIKit.MakeRect("Choices", root.transform);
            UIKit.Place(choices, new Vector2(.5f, 0), new Vector2(0, 60), new Vector2(1100, 300));
            UIKit.VList(choices, 0, 10).childAlignment = TextAnchor.LowerCenter;

            vs.linesText = lines; vs.typingText = typing; vs.choicesRoot = choices;
            root.gameObject.SetActive(false);
            return vs;
        }

        static ThoughtCaption BuildThought(RectTransform canvas)
        {
            var root = UIKit.MakePanel("ThoughtCaption", canvas, new Color(.02f, .03f, .08f, .78f));
            root.raycastTarget = false;
            UIKit.Place(root.rectTransform, new Vector2(.5f, 1), new Vector2(0, -90), new Vector2(1160, 120));
            var cg = root.gameObject.AddComponent<CanvasGroup>();
            cg.blocksRaycasts = false; cg.interactable = false; cg.alpha = 0;
            var text = UIKit.MakeText("Text", root.transform, "", 28, H("#eef2ff"), TextAlignmentOptions.Center);
            text.fontStyle = FontStyles.Italic;
            UIKit.Stretch(text.rectTransform, 24, 10, 24, 10);
            var th = root.gameObject.AddComponent<ThoughtCaption>();
            th.group = cg; th.text = text;
            return th;
        }

        static Toast BuildToast(RectTransform canvas)
        {
            var root = UIKit.MakePanel("Toast", canvas, new Color(1, 1, 1, .95f));
            UIKit.Place(root.rectTransform, new Vector2(.5f, 1), new Vector2(0, -20), new Vector2(760, 56));
            var b = root.gameObject.AddComponent<Button>();
            var cg = root.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = 0; cg.blocksRaycasts = false;
            var text = UIKit.MakeText("Text", root.transform, "", 22, Palette.Ink, TextAlignmentOptions.Center);
            UIKit.Stretch(text.rectTransform, 16, 0, 16, 0);
            var toast = root.gameObject.AddComponent<Toast>();
            toast.group = cg; toast.text = text; toast.button = b;
            return toast;
        }

        static BootScreen BuildBoot(RectTransform canvas)
        {
            var root = FullPanel(canvas, "BootScreen", Color.black);
            var boot = root.gameObject.AddComponent<BootScreen>();
            var logo = UIKit.MakeText("Logo", root.transform, "orbit", 110, H("#dcecff"), TextAlignmentOptions.Center);
            UIKit.Place(logo.rectTransform, new Vector2(.5f, .5f), Vector2.zero, new Vector2(1200, 170));
            logo.rectTransform.pivot = new Vector2(.5f, 0);
            var status = UIKit.MakeText("Status", root.transform, "", 28, Palette.Phosphor, TextAlignmentOptions.Top);
            UIKit.Place(status.rectTransform, new Vector2(.5f, .5f), new Vector2(0, -20), new Vector2(1200, 140));
            status.rectTransform.pivot = new Vector2(.5f, 1);
            boot.logoText = logo; boot.statusText = status;
            root.gameObject.SetActive(false);
            return boot;
        }

        static NightCard BuildNightCard(RectTransform canvas)
        {
            var root = FullPanel(canvas, "NightCard", Color.black);
            var card = root.gameObject.AddComponent<NightCard>();
            var title = UIKit.MakeText("Title", root.transform, "Night 1", 72, Color.white, TextAlignmentOptions.Bottom);
            UIKit.Place(title.rectTransform, new Vector2(.5f, .5f), new Vector2(0, 10), new Vector2(1200, 120));
            title.rectTransform.pivot = new Vector2(.5f, 0);
            var date = UIKit.MakeText("Date", root.transform, "", 30, Palette.Phosphor, TextAlignmentOptions.Top);
            UIKit.Place(date.rectTransform, new Vector2(.5f, .5f), new Vector2(0, -10), new Vector2(1200, 80));
            date.rectTransform.pivot = new Vector2(.5f, 1);
            card.titleText = title; card.dateText = date;
            root.gameObject.SetActive(false);
            return card;
        }

        static BlackScreen BuildBlack(RectTransform canvas)
        {
            var root = FullPanel(canvas, "BlackScreen", Color.black);
            var black = root.gameObject.AddComponent<BlackScreen>();
            black.group = root.gameObject.AddComponent<CanvasGroup>();
            var led = UIKit.MakePanel("PowerLight", root.transform, H("#3cff7a"));
            led.sprite = circle;
            UIKit.Place(led.rectTransform, new Vector2(1, 0), new Vector2(-40, 40), new Vector2(14, 14));
            var skipArea = UIKit.MakePanel("SkipArea", root.transform, new Color(0, 0, 0, 0));
            UIKit.Stretch(skipArea.rectTransform);
            var skip = skipArea.gameObject.AddComponent<Button>();
            var hint = UIKit.MakeText("SkipHint", root.transform, "click to skip", 22, H("#3a4566"), TextAlignmentOptions.Center);
            UIKit.Place(hint.rectTransform, new Vector2(.5f, 0), new Vector2(0, 40), new Vector2(600, 40));
            black.powerLight = led.gameObject; black.skipButton = skip; black.skipHint = hint.gameObject;
            root.gameObject.SetActive(false);
            return black;
        }

        static EndingScreen BuildEnding(RectTransform canvas)
        {
            var root = FullPanel(canvas, "EndingScreen", Color.black);
            var end = root.gameObject.AddComponent<EndingScreen>();
            var list = UIKit.MakeRect("Lines", root.transform);
            UIKit.Place(list, new Vector2(.5f, .5f), new Vector2(0, 60), new Vector2(1200, 760));
            list.pivot = new Vector2(.5f, .5f);
            UIKit.VList(list, 0, 28).childAlignment = TextAnchor.MiddleCenter;
            var lines = new TextMeshProUGUI[5];
            for (int i = 0; i < lines.Length; i++) lines[i] = UIKit.MakeText("Line" + (i + 1), list, "", 34, H("#dfe7f7"), TextAlignmentOptions.Center);
            var summary = UIKit.MakeText("Summary", list, "", 22, H("#7a8bb2"), TextAlignmentOptions.Center);
            var again = UIKit.MakeButton(root.transform, "Play again", 26, Palette.Gloss, Palette.Ink, null, 64, TextAlignmentOptions.Center);
            UIKit.Place((RectTransform)again.transform, new Vector2(.5f, 0), new Vector2(0, 110), new Vector2(320, 64));
            end.lines = lines; end.summary = summary; end.againButton = again;
            root.gameObject.SetActive(false);
            return end;
        }

        static TitleScreen BuildTitle(RectTransform canvas)
        {
            var root = FullPanel(canvas, "TitleScreen", Color.black);
            var title = root.gameObject.AddComponent<TitleScreen>();
            var name = UIKit.MakeText("GameTitle", root.transform, "lonely wire", 130, Color.white, TextAlignmentOptions.Center);
            UIKit.Place(name.rectTransform, new Vector2(.5f, .5f), new Vector2(0, 160), new Vector2(1400, 190));
            name.rectTransform.pivot = new Vector2(.5f, .5f);
            var tag = UIKit.MakeText("Tagline", root.transform, "One screen. One person who always writes back. November 2002.", 30, H("#8a9bc2"), TextAlignmentOptions.Center);
            UIKit.Place(tag.rectTransform, new Vector2(.5f, .5f), new Vector2(0, 40), new Vector2(1400, 60));
            tag.rectTransform.pivot = new Vector2(.5f, .5f);
            var cont = UIKit.MakeButton(root.transform, "Continue", 28, Palette.Gloss, Palette.Ink, null, 64, TextAlignmentOptions.Center);
            UIKit.Place((RectTransform)cont.transform, new Vector2(.5f, .5f), new Vector2(0, -70), new Vector2(380, 64));
            ((RectTransform)cont.transform).pivot = new Vector2(.5f, .5f);
            var begin = UIKit.MakeButton(root.transform, "Begin", 28, Palette.Gloss, Palette.Ink, null, 64, TextAlignmentOptions.Center);
            UIKit.Place((RectTransform)begin.transform, new Vector2(.5f, .5f), new Vector2(0, -150), new Vector2(380, 64));
            ((RectTransform)begin.transform).pivot = new Vector2(.5f, .5f);
            var found = UIKit.MakeText("Found", root.transform, "", 22, H("#5a6b92"), TextAlignmentOptions.Top);
            UIKit.Place(found.rectTransform, new Vector2(.5f, .5f), new Vector2(0, -210), new Vector2(1000, 80));
            found.rectTransform.pivot = new Vector2(.5f, 1);

            title.beginButton = begin; title.beginLabel = Label(begin);
            title.continueButton = cont; title.continueLabel = Label(cont);
            title.foundText = found;
            return title;
        }

        static void BuildScanlines(RectTransform canvas)
        {
            var img = Raw(canvas, "Scanlines", null, Color.white);
            UIKit.Stretch(img.rectTransform);
            img.gameObject.AddComponent<ScanlineOverlay>();
        }
    }
}
#endif
