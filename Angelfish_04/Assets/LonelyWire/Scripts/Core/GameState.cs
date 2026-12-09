using System;
using System.Collections.Generic;

// Everything the game needs to remember about this playthrough.
namespace LonelyWire
{
    [Serializable]
    public class GameState
    {
        // Saved between sessions
        public int night = 1;
        public List<string> flags = new List<string>();  // choices and secrets, like "rain" or "knowsTruth"
        public int cd;                                    // which album is in the Discman

        // Reset at the start of every night
        public int minutes;      // the clock in the taskbar
        public bool playing;     // is the Discman playing
        public bool signed;      // signed the guestbook tonight
        public int ring;         // clicks on the webring
        public int texts;        // texts revealed tonight
        public int doorTaps;     // presses on the door (Night 5)
        public string page = "home";

        public bool Has(string flag) => !string.IsNullOrEmpty(flag) && flags.Contains(flag);

        public void Add(string flag)
        {
            if (!string.IsNullOrEmpty(flag) && !flags.Contains(flag)) flags.Add(flag);
        }

        public void ResetNight()
        {
            playing = false;
            signed = night > 2;
            ring = 0;
            texts = 0;
            doorTaps = 0;
            page = "home";
        }
    }
}
