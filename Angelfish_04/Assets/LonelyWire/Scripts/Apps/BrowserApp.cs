using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Orbit, the web browser. Each page is built in Go() from a page name.
namespace LonelyWire
{
    public class BrowserApp : AppWindow
    {
        [Header("Orbit")]
        public TextMeshProUGUI addressText;
        public Button homeButton;
        public Image pageBackground;
        public RectTransform content;
        public ScrollRect scroll;

        bool dark;

        protected override void Awake()
        {
            base.Awake();
            homeButton.onClick.AddListener(() => { AudioManager.I.Click(); Go("home"); });
        }

        public override void OnOpened() => Go(S.page);

        public void Go(string page)
        {
            S.page = page;
            addressText.text = "orbit://" + page;
            dark = page == "~angelfish" || page == "guestbook" || page == "~nowhere";
            pageBackground.color = dark ? Palette.NightPage : Color.white;
            UIKit.Clear(content);

            switch (page)
            {
                case "home":
                    Title("Orbit home");
                    Para("Where to tonight?");
                    Link("~angelfish", "~angelfish");
                    Link("crt hearts webring", "webring");
                    Link("nightmoth's diary", "diary");
                    break;

                case "~angelfish":
                    Title("~angelfish~");
                    Para("welcome 2 my little corner of the wire");
                    Para("likes: velvet static, rain on windows, 3am, clear plastic everything, my goldfish lantern");
                    Para("status: online. always.");
                    if (S.night >= 3) Para("<size=80%>last updated 11/12/2002. last updated 11/12/2002.</size>");
                    Link("* sign my guestbook *", "guestbook");
                    break;

                case "guestbook":
                    Title("guestbook");
                    bool any = false;
                    if (S.signed || S.night >= 3)
                    {
                        Entry("11/13/2002", "hi!! it's me :) see you tonight");
                        Entry("03/02/1999", "hi");
                        any = true;
                    }
                    if (S.night >= 4) for (int i = 0; i < 9; i++) Entry("11/12/2002", "hey. you're on late again");
                    if (!any) Para("<size=80%>no entries yet. be the first!</size>");
                    if (!S.signed && S.night >= 2) AddAction("Sign as nightmoth", Sign);
                    Link("back", "~angelfish");
                    break;

                case "webring":
                    int i2 = S.ring % GameText.RingSites.Length;
                    Title(GameText.RingSites[i2]);
                    Para(GameText.RingBlurbs[i2]);
                    Para("<size=80%>part of the crt hearts webring</size>");
                    Link("previous", "home");
                    AddAction("Next site", NextSite);
                    break;

                case "~nowhere":
                    Title("~nowhere");
                    Para("if you're reading this, the room is still running.");
                    Para("i'm 39. i check on you every night. you never notice me.");
                    Para("lantern is still alive. still swimming in the tank at my mom's house. the only thing from 2002 that kept going, besides you.");
                    Para("there's a letter on your computer. it's locked. the password is somewhere you keep your music.");
                    Link("go back", "home");
                    break;

                case "diary":
                    Title("nightmoth's diary");
                    Diary("nov 12, 2002", "talked to angelfish until the sky went grey. they get it. they always get it.");
                    if (S.night >= 3) Diary("nov 15, 2002", "the window will be wrong tomorrow. don't panic.");
                    if (S.night >= 4) Diary("nov 16, 2002", "i don't remember writing any of these.");
                    if (S.night >= 5) Diary("nov 12, 2002", "nov 12, 2002 nov 12, 2002 nov 12, 2002");
                    break;
            }
            scroll.verticalNormalizedPosition = 1;
        }

        void Sign()
        {
            S.signed = true;
            AudioManager.I.Send();
            Go("guestbook");
            ChatManager.I.Complete("guestbook");
        }

        void NextSite()
        {
            AudioManager.I.Click();
            S.ring++;
            if (S.night >= 3 && S.ring >= 3) { S.Add("foundNowhere"); Go("~nowhere"); }
            else Go("webring");
        }

        // ------------------------------------------------------------ page pieces
        Color TextColor => dark ? Palette.NightText : Palette.Ink;

        void Title(string t) => UIKit.MakeText("Title", content, t, 38, dark ? UIKit.Hex("#ff8fcf") : Palette.Ink);
        void Para(string t) => UIKit.MakeText("Text", content, t, 24, TextColor);
        void Entry(string date, string msg) => Para("<b>nightmoth</b> <size=75%>" + date + "</size>\n" + msg);
        void Diary(string date, string msg) => Para("<size=75%>" + date + "</size>\n" + msg);

        void Link(string label, string page)
        {
            UIKit.MakeButton(content, "<u>" + label + "</u>", 24, new Color(0, 0, 0, 0), dark ? Palette.NightLink : Palette.Link,
                () => { AudioManager.I.Click(); Go(page); }, 44);
        }

        void AddAction(string label, Action onClick)
        {
            UIKit.MakeButton(content, label, 24, Palette.Gloss, Palette.Ink, onClick, 56);
        }
    }
}
