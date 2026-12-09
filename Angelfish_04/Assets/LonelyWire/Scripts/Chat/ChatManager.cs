using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Plays a night's story one step at a time: angelfish typing, your choices,
// waiting for you to do things. The ChatWindow and VoidScreen just display it.
namespace LonelyWire
{
    public class ChatMessage
    {
        public string who;   // "a" = angelfish, "me" = you, "sys" = system line
        public string text;
        public bool ghost;   // a message you didn't type
    }

    public class ChatManager : MonoBehaviour
    {
        public static ChatManager I { get; private set; }

        public ChatWindow window;
        public VoidScreen voidScreen;

        [Header("Timing")]
        public float delayBeforeTyping = .65f;
        public float secondsPerLetter = .03f;
        public float maxTypingTime = 3f;

        public readonly List<ChatMessage> log = new List<ChatMessage>();
        public bool typing;
        public Option[] choices;   // not null while you're picking a reply
        public string waiting;     // not null while waiting for you to do something
        public string task;
        public bool chatDone;      // angelfish signed off; show the Log off button
        public bool voidMode;
        public int voidStart;

        Option chosen;
        Coroutine running;

        GameState S => GameManager.I.S;

        void Awake() { I = this; }

        public bool NeedsAttention => choices != null || chatDone;

        public void ResetChat()
        {
            StopRunning();
            log.Clear();
            typing = false; choices = null; waiting = null; chatDone = false; voidMode = false;
        }

        public void RunNight(Night n) { running = StartCoroutine(Run(n)); }

        public void StopRunning()
        {
            if (running != null) StopCoroutine(running);
            running = null;
        }

        IEnumerator Run(Night n)
        {
            foreach (var s in n.steps)
            {
                if (GameManager.I.Ended) yield break;
                if (s.ifFlag != null && !S.Has(s.ifFlag)) continue;
                if (s.ifNotFlag != null && S.Has(s.ifNotFlag)) continue;

                switch (s.type)
                {
                    case StepType.Line:
                        yield return Say(s.text);
                        break;

                    case StepType.Self:
                        yield return new WaitForSeconds(1.2f);
                        Add("me", s.text, true);
                        AudioManager.I.Send();
                        AudioManager.I.Glitch();
                        yield return new WaitForSeconds(.8f);
                        break;

                    case StepType.Pause:
                        typing = true; Refresh();
                        yield return new WaitForSeconds(s.seconds);
                        typing = false; Refresh();
                        break;

                    case StepType.Choice:
                        var list = new List<Option>();
                        foreach (var o in s.options)
                            if (o.requires == null || S.Has(o.requires)) list.Add(o);
                        chosen = null;
                        choices = list.ToArray();
                        Refresh();
                        while (chosen == null) yield return null;

                        var pick = chosen;
                        choices = null;
                        Add("me", pick.text);
                        AudioManager.I.Send();
                        GameManager.I.Tick();
                        S.Add(pick.setsFlag);
                        foreach (var r in pick.replies) yield return Say(r);
                        if (pick.ending != null)
                        {
                            yield return new WaitForSeconds(1.6f);
                            GameManager.I.ShowEnding(pick.ending);
                            yield break;
                        }
                        break;

                    case StepType.Wait:
                        waiting = s.waitFor;
                        task = s.task;
                        Sys(s.task);
                        GameManager.I.toast.Show(s.task);
                        GameManager.I.OnWaitStarted(s.waitFor);
                        while (waiting != null) yield return null;
                        yield return new WaitForSeconds(1.1f);
                        if (!voidMode) GameManager.I.desktop.Open("chat");
                        break;

                    case StepType.Effect:
                        yield return GameManager.I.RunEffect(s.effect);
                        break;

                    case StepType.End:
                        chatDone = true;
                        Sys("angelfish_04 has signed off.");
                        break;
                }
            }
        }

        IEnumerator Say(string text)
        {
            text = text.Replace("{album}", GameText.AlbumNames[S.cd].ToLower());
            yield return new WaitForSeconds(delayBeforeTyping);
            typing = true; Refresh();
            yield return new WaitForSeconds(Mathf.Min(maxTypingTime, delayBeforeTyping + text.Length * secondsPerLetter));
            typing = false;
            Add("a", text);
            AudioManager.I.Chime();
            GameManager.I.Tick();

            var desk = GameManager.I.desktop;
            if (!voidMode)
            {
                if (!desk.IsOpen("chat")) desk.Open("chat");
                else if (waiting == null && desk.Top != "chat") desk.Focus("chat");
            }
            yield return new WaitForSeconds(.38f);
        }

        // ------------------------------------------------------------ called by buttons and apps
        public void Choose(Option o) { if (choices != null) chosen = o; }

        // Apps call this when you do what angelfish asked (e.g. Complete("webcam")).
        public void Complete(string id)
        {
            if (waiting != id) return;
            waiting = null;
            Refresh();
        }

        public void EnterVoid()
        {
            voidMode = true;
            voidStart = log.Count;
        }

        public void Sys(string t) => Add("sys", t);

        public void Add(string who, string text, bool ghost = false)
        {
            log.Add(new ChatMessage { who = who, text = text, ghost = ghost });
            Refresh();
        }

        public void Refresh()
        {
            if (voidMode) voidScreen.Refresh();
            else if (window != null && window.gameObject.activeInHierarchy) window.Refresh();
        }
    }
}
