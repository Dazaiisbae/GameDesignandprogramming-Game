using System;
using System.Collections;
using UnityEngine;

// The director. Starts each night, runs screen effects, handles the room
// on the webcam, the monitor's power button, logging off, and endings.
namespace LonelyWire
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager I { get; private set; }

        [Header("Systems")]
        public Desktop desktop;
        public ChatManager chat;
        public WebcamRoom room;

        [Header("Screens")]
        public TitleScreen title;
        public BootScreen boot;
        public NightCard nightCard;
        public BlackScreen black;
        public VoidScreen voidScreen;
        public MirrorScreen mirror;
        public EndingScreen ending;

        [Header("Feedback")]
        public ThoughtCaption thought;
        public Toast toast;

        public GameState S { get; private set; } = new GameState();
        public bool Ended { get; private set; }

        bool knocked, monitorBusy, loggingOff;

        void Awake() { I = this; }

        void Start()
        {
            desktop.gameObject.SetActive(false);
            title.Show();
        }

        // ------------------------------------------------------------ starting
        public void NewGame()
        {
            SaveSystem.ClearGame();
            S = new GameState();
            if (SaveSystem.EndingCount() > 0) S.Add("replay");
            title.Hide();
            StartCoroutine(NewGameRoutine());
        }

        IEnumerator NewGameRoutine()
        {
            yield return black.Intro();
            yield return StartNightRoutine(1);
        }

        public void ContinueGame()
        {
            var saved = SaveSystem.LoadGame();
            if (saved == null) { NewGame(); return; }
            S = saved;
            title.Hide();
            StartCoroutine(StartNightRoutine(S.night));
        }

        public void PlayAgain()
        {
            ending.Hide();
            S = new GameState();
            S.Add("replay");
            StartCoroutine(StartNightRoutine(1));
        }

        IEnumerator StartNightRoutine(int n)
        {
            Ended = false; knocked = false;
            desktop.CloseAll();
            chat.ResetChat();
            voidScreen.Hide();

            var night = Story.Get(n);
            S.night = n;
            S.ResetNight();
            S.minutes = night.hour * 60 + night.minute;
            if (n == 5) S.Add("wallRoom");
            SaveSystem.SaveGame(S);

            desktop.gameObject.SetActive(false);
            yield return nightCard.Show(night);
            yield return boot.Play(n);

            desktop.gameObject.SetActive(true);
            desktop.ApplyNight(S);
            room.ApplyNight(S);
            desktop.taskbar.SetClock(S);
            yield return CRTOn();

            yield return new WaitForSeconds(.9f);
            thought.Show(night.wake, 6.5f);
            if (n == 5) StartCoroutine(DoorHint());

            yield return new WaitForSeconds(2.6f);
            chat.Sys("angelfish_04 is online.");
            AudioManager.I.Chime();
            toast.Show("angelfish_04 is online.");
            yield return new WaitForSeconds(.9f);
            chat.RunNight(night);
        }

        // The old-TV "turn on" squash: the desktop grows from a thin line.
        IEnumerator CRTOn()
        {
            var t = desktop.transform;
            for (float k = 0; k < 1f; k += Time.deltaTime / .45f)
            {
                t.localScale = new Vector3(1f, Mathf.Lerp(.004f, 1f, k * k), 1f);
                yield return null;
            }
            t.localScale = Vector3.one;
        }

        public void Tick()
        {
            S.minutes++;
            desktop.taskbar.SetClock(S);
        }

        // ------------------------------------------------------------ effects
        public IEnumerator RunEffect(string id)
        {
            switch (id)
            {
                case "rain":
                    AudioManager.I.Rain();
                    break;
                case "blackout3":
                    yield return Blackout(() => { S.Add("wallRoom"); desktop.ApplyNight(S); });
                    break;
                case "blackout4":
                    yield return Blackout(() => { S.Add("iconsShuffled"); desktop.ApplyNight(S); });
                    break;
                case "enterVoid":
                    yield return new WaitForSeconds(1.4f);
                    AudioManager.I.Hum(false);
                    AudioManager.I.StopMusic();
                    AudioManager.I.Glitch();
                    chat.EnterVoid();
                    desktop.CloseAll();
                    voidScreen.Show();
                    yield return new WaitForSeconds(3f);
                    break;
            }
        }

        IEnumerator Blackout(Action change)
        {
            AudioManager.I.Hum(false);
            AudioManager.I.PauseMusic();
            black.ShowInstant();
            yield return new WaitForSeconds(.9f);
            AudioManager.I.Creak();
            yield return new WaitForSeconds(1.8f);
            change();
            black.Hide();
            AudioManager.I.Hum(true);
            AudioManager.I.ResumeMusic();
            yield return CRTOn();
            yield return new WaitForSeconds(.5f);
        }

        // Called by ChatManager when angelfish asks you to do something.
        public void OnWaitStarted(string id)
        {
            if ((S.night == 3 || S.night == 4) && !knocked) { knocked = true; StartCoroutine(KnockLater()); }
            if ((id == "webcam" || id == "behind") && desktop.IsOpen("cam")) desktop.Get<WebcamApp>("cam").ArmWait();
            if (id == "disc" && S.playing) chat.Complete("disc");
        }

        IEnumerator KnockLater()
        {
            yield return new WaitForSeconds(9f);
            if (Ended || chat.voidMode) yield break;
            AudioManager.I.Knock();
            yield return new WaitForSeconds(1.5f);
            thought.Show("Someone knocked. Nobody else lives here.");
        }

        IEnumerator DoorHint()
        {
            yield return new WaitForSeconds(22f);
            if (Ended || chat.voidMode || S.night != 5) yield break;
            thought.Show(S.Has("notes")
                ? "I keep thinking about the room notes. The door handle is only a texture."
                : "The door looks thinner tonight. Like a picture of a door.", 6f);
        }

        // ------------------------------------------------------------ the room (seen through the webcam)
        public void OnRoomTapped(string id)
        {
            int n = S.night;
            switch (id)
            {
                case "door":
                    if (n >= 5 && S.Has("notes") && !Ended)
                    {
                        S.doorTaps++;
                        AudioManager.I.Thump();
                        if (S.doorTaps == 1) thought.Show("The notes said the handle is only a texture. I press hard.");
                        if (S.doorTaps >= 3) ShowEnding("door");
                        return;
                    }
                    thought.Show(n < 4 ? "I don't go out there much. It's quieter in here."
                        : n >= 5 ? "It won't give. Maybe there's a trick to it."
                        : "The door. It isn't attached to anything.");
                    break;
                case "poster":
                    if (n == 2 && !S.Has("poster"))
                    {
                        S.Add("poster");
                        room.ApplyNight(S);
                        thought.Show("I can't reach it from here. But when I look again, it's fixed.");
                    }
                    else thought.Show("My poster. I've looked at it so long I can't really see it anymore.");
                    break;
                case "mirror":
                    thought.Show(n < 4 ? "The mirror. I don't really look in it." : "The mirror shows a lit room. It isn't this one.");
                    break;
            }
        }

        // ------------------------------------------------------------ the monitor's power button
        public void ToggleMonitor()
        {
            if (monitorBusy || Ended || chat.voidMode) return;
            StartCoroutine(MonitorRoutine());
        }

        IEnumerator MonitorRoutine()
        {
            monitorBusy = true;
            AudioManager.I.Click();
            AudioManager.I.Hum(false);
            mirror.Open(S.night);
            yield return new WaitForSeconds(1.3f);
            yield return mirror.Reveal();
            thought.Show(S.night >= 4 ? "That's not my face. That's not my room." : "Just my reflection. Probably.", 3.8f);
            yield return new WaitForSeconds(3.4f);
            mirror.Close();
            AudioManager.I.Hum(true);
            yield return CRTOn();
            monitorBusy = false;
            chat.Complete("mirror");
        }

        public void TryShutDown()
        {
            AudioManager.I.Glitch();
            toast.Show(S.night < 5 ? "angelfish_04: don't go yet" : "You can't.");
        }

        // ------------------------------------------------------------ end of the night
        public void LogOff()
        {
            if (!chat.chatDone || loggingOff) return;
            StartCoroutine(LogOffRoutine());
        }

        IEnumerator LogOffRoutine()
        {
            loggingOff = true;
            chat.chatDone = false;
            chat.Refresh();
            AudioManager.I.Click();
            AudioManager.I.Hum(false);
            AudioManager.I.StopMusic();
            S.playing = false;
            yield return black.FadeIn(1.2f);
            desktop.gameObject.SetActive(false);
            black.Hide();
            yield return new WaitForSeconds(1f);
            loggingOff = false;
            yield return StartNightRoutine(S.night + 1);
        }

        // ------------------------------------------------------------ endings
        public void ShowEnding(string kind)
        {
            if (Ended) return;
            Ended = true;
            chat.StopRunning();
            AudioManager.I.StopMusic();
            AudioManager.I.Hum(false);
            SaveSystem.AddEnding(kind);
            SaveSystem.ClearGame();
            desktop.CloseAll();
            desktop.gameObject.SetActive(false);
            voidScreen.Hide();
            StartCoroutine(ending.Show(kind));
        }
    }
}
