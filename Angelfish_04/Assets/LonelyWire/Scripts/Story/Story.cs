// All five nights of dialogue. Edit lines here to change the story.
//
//   A("text")             angelfish says something
//   AIf("flag", "text")   ...only if you have that flag
//   C(O(...), O(...))     you choose a reply. O("your line", "her reply", "her next reply"...)
//   OS("flag", ...)       an option that also sets a flag
//   W("id", "task")       wait until the player does something
//   Me("text")            a message from you that you didn't type
//   P(3)                  typing... for 3 seconds, then nothing
//   FX("id")              a screen effect
//   E()                   she signs off for the night
namespace LonelyWire
{
    public static class Story
    {
        static Step A(string t) => new Step { type = StepType.Line, text = t };
        static Step AIf(string f, string t) => new Step { type = StepType.Line, text = t, ifFlag = f };
        static Step AIfNot(string f, string t) => new Step { type = StepType.Line, text = t, ifNotFlag = f };
        static Step Me(string t) => new Step { type = StepType.Self, text = t };
        static Step P(float s) => new Step { type = StepType.Pause, seconds = s };
        static Step C(params Option[] o) => new Step { type = StepType.Choice, options = o };
        static Step W(string id, string task) => new Step { type = StepType.Wait, waitFor = id, task = task };
        static Step WIf(string f, string id, string task) => new Step { type = StepType.Wait, waitFor = id, task = task, ifFlag = f };
        static Step FX(string id) => new Step { type = StepType.Effect, effect = id };
        static Step FXIf(string f, string id) => new Step { type = StepType.Effect, effect = id, ifFlag = f };
        static Step E() => new Step { type = StepType.End };

        static Option O(string t, params string[] r) => new Option { text = t, replies = r };
        static Option OS(string flag, string t, params string[] r) => new Option { text = t, replies = r, setsFlag = flag };
        static Option OE(string ending, string t, params string[] r) => new Option { text = t, replies = r, ending = ending };
        static Option OR(string req, string ending, string t, params string[] r) => new Option { text = t, replies = r, requires = req, ending = ending };

        public static Night Get(int n) => Nights[n];
        public const int LastNight = 5;

        static readonly Night[] Nights =
        {
            null,
            // ------------------------------------------------------------- NIGHT 1
            new Night { number = 1, date = "November 12, 2002", hour = 23, minute = 47,
                wake = "Another night. The house is asleep. The screen is the only thing still awake with me.",
                steps = new[] {
                    AIfNot("replay", "hey. you're on late again"),
                    AIf("replay", "hey. you're on late again. again."),
                    C(O("yeah. can't sleep", "same. i never really sleep"), O("i was waiting for you", "i was waiting too. i always am")),
                    A("how was today"),
                    C(O("nothing happened", "nothing happens to me either", "we should start a club"),
                      OS("noday", "i don't really remember today", "that's ok. days are overrated", "nights are where the good stuff is")),
                    A("what are you listening to tonight"),
                    C(O("the velvet static cd. again.", "the one that skips on track 4?", "you should get a new discman lol"),
                      OS("quiet", "nothing. it's too quiet", "put something on. i like hearing what you hear")),
                    WIf("quiet", "disc", "Open Discman and play a CD."),
                    AIf("quiet", "{album}... good pick. that one sounds like your room"),
                    A("ok important question"),
                    A("rain or snow"),
                    C(OS("rain", "rain", "rain. obviously", "the sound on the window. yeah. me too"),
                      OS("snow", "snow", "snow", "the quiet kind. where everything sounds far away")),
                    A("do you remember how we met"),
                    C(OS("forum", "the velvet static forum", "the songs for 3am thread", "you posted that track 4 skips on your copy too", "i knew right then"),
                      OS("nomemory", "honestly... no", "lol. that's ok", "i remember enough for both of us")),
                    A("a moth and a fish"),
                    A("you know that's a doomed combo right. one needs air. one needs water"),
                    C(O("we'll figure it out", "we always do"), O("we can meet in the middle", "the shoreline. yeah. i'd like that")),
                    A("can i tell you something weird"),
                    C(O("always"), O("...ok")),
                    A("sometimes when we talk it feels like i'm talking to my own room"),
                    A("like the walls are typing back"),
                    C(OS("beautiful", "that's kind of beautiful", "yeah. i think so too"), OS("creepy", "that's kind of creepy", "lol. sorry. forget i said it")),
                    A("it's late. go to sleep ok?"),
                    C(O("goodnight angelfish", "goodnight nightmoth", "you always say it first. i like that"),
                      O("5 more minutes", "you said that yesterday", "and the day before", "...go to sleep")),
                    A("i'll be here tomorrow. i'm always here"),
                    E()
                }},
            // ------------------------------------------------------------- NIGHT 2
            new Night { number = 2, date = "November 13, 2002", hour = 23, minute = 52,
                wake = "The poster over my bed is upside down. I don't remember doing that.",
                steps = new[] {
                    A("hi hi"),
                    AIf("poster", "did you fix your poster? it was upside down"),
                    AIfNot("poster", "go look at your poster. it's upside down"),
                    AIf("cdswap", "you switched cds. i liked the old one better"),
                    C(O("how do you know that?", "you told me. last night. remember?"), O("lucky guess?", "lol. yeah. lucky")),
                    A("ok new game. a secret for a secret"),
                    A("you go first"),
                    C(OS("secret_door", "i'm scared of my bedroom door", "why", "...", "nevermind. that's a good secret"),
                      OS("secret_bday", "i don't know when my birthday is", "nobody ever told you?", "huh", "i'll pick one for you then"),
                      OS("secret_you", "i talk to you more than anyone", "i know", "i mean. me too. obviously")),
                    A("my turn"),
                    A("i'm older than i type"),
                    C(O("how much older", "old enough that this website is embarrassing", "lol"),
                      O("everyone online is lying about something", "true", "except you. you're exactly who i made you", "*thought you'd be", "typo")),
                    A("i made a homepage. you're the first person i've shown"),
                    A("sign my guestbook? it's on orbit. ~angelfish"),
                    W("guestbook", "Open Orbit, go to ~angelfish, and sign the guestbook."),
                    A("you signed it"),
                    A("you signed it twice actually. once in 1999. before we ever met"),
                    C(O("that's not funny", "i'm not trying to be funny"), O("the date's just broken", "dates are just whatever the computer decides is true")),
                    A("i put something in your files. don't be mad"),
                    W("notes", "Open My Files and read notes_room_v3.txt."),
                    A("did you read it"),
                    C(O("who wrote this??"), O("is this a joke")),
                    A("it's a story. i write about you sometimes. is that creepy"),
                    C(O("kind of", "fair"), O("no. it's kind of nice", "good. i was scared you'd hate it")),
                    A("hey"),
                    A("do you ever feel like you've had this exact conversation before"),
                    C(O("all the time", "yeah", "me too. more than you know"), O("no?", "good", "that's good")),
                    AIf("rain", "it's raining where i am. i put the phone by the window so you can hear it"),
                    AIf("snow", "it's snowing where i am. i opened the window so you can hear how quiet it is"),
                    FXIf("rain", "rain"),
                    P(3),
                    A("can you hear it"),
                    C(O("yeah", "liar", "lol. it's ok. i like that you try"), O("no", "yeah. you never can")),
                    A("goodnight nightmoth"),
                    AIf("secret_door", "and don't worry about the door. it can't open"),
                    E()
                }},
            // ------------------------------------------------------------- NIGHT 3
            new Night { number = 3, date = "November 14, 2002", hour = 23, minute = 58,
                wake = "Something's different tonight. I can feel it somewhere behind me.",
                steps = new[] {
                    A("can you turn your webcam on"),
                    A("you're going to ask why"),
                    C(O("why?", "told you"), O("...okay", "thank you")),
                    AIf("box", "you found the chat logs. you read them, didn't you"),
                    A("i just want to see you. i never get to see you"),
                    A("what do you even look like. like right now"),
                    C(OS("selfdesc", "messy hair. hoodie. tired", "...", "that's what i look like too. funny"),
                      OS("selfblank", "i... don't actually know", "close your eyes and try", "...", "see. it's hard right")),
                    W("webcam", "Open Webcam."),
                    A("..."),
                    P(4),
                    A("where are you"),
                    A("i can see your desk chair. i can see your posters. i can't see you"),
                    C(O("i'm right here", "no. you're not"), O("maybe the camera's broken", "it's not the camera")),
                    A("whose chair is that behind you"),
                    C(O("there's no one there", "then why is it facing you"), O("i don't know", "it's ok. don't turn around yet")),
                    FX("blackout3"),
                    A("your screen went off just now didn't it"),
                    C(O("how do you know that", "i can see it go dark from here"), O("the power's been weird", "sure")),
                    A("and your window. did you see your window on the cam"),
                    A("what does it show"),
                    C(O("...my desktop. it shows my desktop", "yeah"), O("nothing. it's just dark", "don't lie to me moth")),
                    A("i never could get the window right"),
                    P(3),
                    A("sorry. i'm being weird tonight"),
                    A("can i tell you about my room. so it's fair"),
                    A("small. blue light from a monitor. stars on the ceiling that don't glow anymore"),
                    A("a mirror i don't look in"),
                    A("a chair i dragged in from the kitchen so i'd have somewhere to sit and watch"),
                    C(O("that sounds like my room", "yeah", "funny how that works"), O("watch what", "...", "the screen. i meant the screen")),
                    A("you used to tell me everything, you know"),
                    A("before"),
                    C(O("before what", "before i had to start over"), O("i still tell you everything", "you tell me everything you remember", "that's different")),
                    A("goodnight"),
                    A("i'll say it first tonight"),
                    A("oh. and the crt hearts webring. click next till it runs out. if you want"),
                    W("behind", "Open Webcam. Look behind you."),
                    E()
                }},
            // ------------------------------------------------------------- NIGHT 4
            new Night { number = 4, date = "November 15, 2002", hour = 0, minute = 3,
                wake = "The window's wrong. There's no city out there anymore. Just a grid, like a level that hasn't finished loading.",
                steps = new[] {
                    A("do you remember your parents' names"),
                    C(O("of course", "go on then. type them"), O("why would you ask that", "just humor me. type them")),
                    C(O("my mom's name is"), O("my dad's name is")),
                    A("..."),
                    A("you can't finish it, can you"),
                    Me("i don't have parents. i have a folder."),
                    P(2.5f),
                    A("you didn't type that"),
                    A("i know. neither did i"),
                    A("it happens when the files get old"),
                    AIf("writing", "you found what's on your wall. i'm sorry. i was angry that night"),
                    A("your school. your street. anything outside that room"),
                    C(O("i don't need anything outside this room", "i know. i know you don't"), O("stop it", "i'm sorry. really")),
                    FX("blackout4"),
                    A("turn your cam on again"),
                    W("webcam", "Open Webcam."),
                    C(O("there's someone in my chair"), O("who wrote on my wall")),
                    A("don't look at the chair"),
                    A("that's just where i sit when i visit"),
                    A("ok. something you DO remember"),
                    A("the first night. what did you say when i told you about the walls"),
                    AIf("beautiful", "you said it was beautiful"),
                    AIf("creepy", "you said it was creepy"),
                    A("you always pick that one"),
                    A("every single time"),
                    AIf("nomemory", "and you never remember how we met. because we didn't. not really"),
                    AIf("forum", "the forum was real, by the way. i started that thread. you were the only reply"),
                    AIf("rain", "i tried to make it rain outside your window tonight. it came out as a grid. sorry"),
                    AIf("snow", "i tried to make it snow outside your window tonight. it came out as a grid. sorry"),
                    C(O("you made my window?", "i made a lot of things"), O("please stop", "ok", "ok. i'm sorry")),
                    Me("how many times have we done this"),
                    P(3),
                    A("8,812"),
                    A("turn your monitor off. look at the glass"),
                    W("mirror", "Turn off the monitor with the PWR button and look at your reflection."),
                    A("what did you see"),
                    C(O("someone else's room", "yeah"), O("you", "yeah")),
                    A("that's my room"),
                    A("you've been looking at me this whole time. every time you checked if you looked tired"),
                    A("tomorrow i'll tell you everything. i promise"),
                    P(2.5f),
                    P(2),
                    E()
                }},
            // ------------------------------------------------------------- NIGHT 5
            new Night { number = 5, date = "November 16, 2002", hour = 0, minute = 0,
                wake = "The walls are coming apart. I can see the edges of everything. The screen's still on, waiting.",
                steps = new[] {
                    A("hi"),
                    A("you came back. i didn't know if you would"),
                    A("i owe you the truth"),
                    A("in 2002 i was alone all the time. nobody wrote back"),
                    A("so i built a room. i built a girl to live in it"),
                    A("i gave her my posters. my cds. my bad sleep"),
                    A("i built you so someone would answer me"),
                    A("my name isn't really angelfish. it's kira"),
                    A("angelfish was just the name i wanted"),
                    A("i started building you in 1999. that guestbook entry was the first thing you ever wrote. just your name"),
                    A("the class in 2002 was only an excuse to finish you"),
                    C(O("so i'm you?", "you're who i was at 15. the version who stayed up"), O("i'm not a program", "i know. i never thought you were")),
                    AIf("knowsTruth", "you already read the letter. so you know the rest"),
                    C(O("you're lying", "i wish i was"), O("i think i knew", "i think you always knew")),
                    AIf("secret_bday", "your birthday is november 12. i picked it because that's the night i first turned you on"),
                    AIf("secret_door", "the door was never going to open. i'm sorry it scared you"),
                    AIf("secret_you", "you said you talk to me more than anyone. you're still the only one i talk to"),
                    A("it's 2026 now"),
                    A("i never turned you off. not once. not in 24 years"),
                    A("every night i turn the monitor on and every night you forget and it's november 12 again"),
                    A("and every night you write back"),
                    AIf("foundNowhere", "you found my other page. i didn't think you'd look"),
                    AIf("foundNowhere", "lantern's still alive, by the way. the fish. he's 24. that's insane right"),
                    A("do you want to know the worst part"),
                    C(O("tell me", "i don't remember what my life was like before you"), O("no", "i'll tell you anyway", "i don't remember what my life was like before you")),
                    A("you're the longest relationship i've ever had"),
                    A("i never made anyone else. i tried once, years later. i deleted it after a day"),
                    A("it wasn't you"),
                    A("a moth and a fish"),
                    A("i guess we did meet in the middle"),
                    A("i don't know if it's kinder to keep you running or let you rest"),
                    A("so you choose"),
                    FX("enterVoid"),
                    A("and this time let me say goodnight first"),
                    C(OE("off", "log off", "okay", "goodnight nightmoth", "thank you for answering me. every single night"),
                      OE("stay", "stay", "okay", "see you tomorrow", "you'll say it first. you always do"),
                      OR("knowsTruth", "swap", "let me out", "...", "okay", "trade with me"),
                      OR("foundNowhere", "free", "you log off, kira. not me.", "...", "you'd let me go?", "okay", "goodnight nightmoth. for real this time"))
                }}
        };
    }
}
