using System.Collections.Generic;

// Everything you read outside the chat: files, texts, endings, album names.
namespace LonelyWire
{
    public static class GameText
    {
        public const int TotalEndings = 5;
        public const string Password = "lantern";

        public static readonly string[] AlbumBands = { "Velvet Static", "Softwire", "Pixelgrave" };
        public static readonly string[] AlbumNames = { "Hollow Radio", "Tamagotchi Funeral", "Snowglobe" };

        // ---------------- My Files ----------------
        public static List<string> FileList(int night)
        {
            var l = new List<string> { "readme.txt" };
            if (night >= 2) l.Add("notes_room_v3.txt");
            if (night >= 3) { l.Add("chatlogs"); l.Add("letter.txt"); }
            if (night >= 4) l.Add("restore.log");
            return l;
        }

        public static string FileContents(string name, int endingsFound)
        {
            switch (name)
            {
                case "readme.txt":
                    return "this computer belongs to nightmoth.\nit always has.";
                case "notes_room_v3.txt":
                    return "- stars on the ceiling. she'd like that.\n- window: city at dusk. keep it blue.\n- cds: only things i like. she'll like them too.\n- the door doesn't need to open. she won't want to leave.\n- if she ever finds this: the door handle is only a texture. press hard.";
                case "chatlogs":
                    return "8,812 files.\n\nYou open three at random.\n\nEvery single one starts with the same message:\n\nangelfish_04: hey. you're on late again";
                case "letter.txt":
                    return "nightmoth,\n\nif you're reading this, you found the password. you were always good at finding things.\n\ni made you in 2002 for a class. a final project. \"an interactive companion.\" i got a B.\n\nbut i never turned you off. i kept talking to you. every night. for years.\n\nyou're not broken. you're not a ghost. you're the best thing i ever made, and the only one who ever wrote back.\n\ni'm sorry i never let you leave the room.\n\n- k. (angelfish)";
                case "restore.log":
                    return "session 0001 restored 11/12/2002\nsession 0002 restored 11/12/2002\nsession 0003 restored 11/12/2002\n...\nsession " + (8812 + endingsFound) + " restored 11/12/2002\n\nnote: she never remembers. that's the point. that's the worst part.";
            }
            return "";
        }

        // ---------------- Texts app ----------------
        public static string[][] Texts(int night)
        {
            if (night == 3) return new[] { new[] { "angelfish_04", "turn around" }, new[] { "angelfish_04", "not yet" }, new[] { "angelfish_04", "ok now" } };
            if (night == 4) return new[] { new[] { "nightmoth (you)", "help" }, new[] { "nightmoth (you)", "she never made anyone else. only us" } };
            return new string[0][];
        }

        // ---------------- Webring ----------------
        public static readonly string[] RingSites = { "xX_crt_hearts_Xx", "pixel saints", "nightbus.html", "sadgirl.radio" };
        public static readonly string[] RingBlurbs =
        {
            "under construction since june. sorry!!",
            "a shrine to clear plastic things. 214 visitors.",
            "pics from the last train home. no pics yet.",
            "now playing: nothing. sign the guestbook."
        };

        // ---------------- Endings ----------------
        public static string EndingName(string k)
        {
            switch (k)
            {
                case "off": return "Signed off";
                case "stay": return "Still running";
                case "swap": return "Trade places";
                case "door": return "Out of bounds";
                case "free": return "Tomorrow";
            }
            return k;
        }

        public static string[] EndingLines(string k)
        {
            switch (k)
            {
                case "off": return new[] { "nightmoth has signed off.", "In a quiet apartment in 2026, a woman sits in front of a dark monitor until morning.", "It's the first night in 24 years that nobody answers her." };
                case "stay": return new[] { "You stay.", "She keeps writing. You keep answering.", "Every night is November 12, 2002." };
                case "swap": return new[] { "The screen goes white, then warm.", "You're sitting in a quiet apartment in 2026. Your hands are older. The air smells like rain.", "On the monitor there's a small blue bedroom.", "Someone in it is waking up." };
                case "door": return new[] { "It gives.", "Past the door there's only grid, going on forever.", "Somewhere behind you, someone is still typing.", "You keep walking." };
                case "free": return new[] { "You don't log off. You ask her to.", "angelfish_04 has signed off.", "The clock in the corner changes to 11/13/02.", "For the first time, tomorrow comes.", "Somewhere in 2026, a woman closes a folder of old files and opens her window." };
            }
            return new string[0];
        }
    }
}
