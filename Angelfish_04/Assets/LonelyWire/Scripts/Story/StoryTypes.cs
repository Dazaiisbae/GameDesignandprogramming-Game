// The building blocks of the story. Story.cs uses these to write each night.
namespace LonelyWire
{
    public enum StepType
    {
        Line,    // angelfish types a message
        Self,    // a message appears from you that you didn't type
        Pause,   // "angelfish is typing..." then nothing
        Choice,  // you pick a reply
        Wait,    // the chat stops until you do something (open the webcam, etc.)
        Effect,  // something happens to the screen (blackout, the void)
        End      // angelfish signs off for the night
    }

    public class Option
    {
        public string text;                       // what you say
        public string[] replies = new string[0];  // what angelfish says back
        public string setsFlag;                   // remember that you picked this
        public string requires;                   // only show this option if a flag is set
        public string ending;                     // picking this ends the game
    }

    public class Step
    {
        public StepType type;
        public string text;
        public string ifFlag;     // only play this step if the flag is set
        public string ifNotFlag;  // only play this step if the flag is NOT set
        public Option[] options;
        public string waitFor;    // disc, guestbook, notes, webcam, behind, mirror
        public string task;       // the hint shown while waiting
        public float seconds;
        public string effect;     // rain, blackout3, blackout4, enterVoid
    }

    public class Night
    {
        public int number;
        public string date;
        public int hour, minute;
        public string wake;  // the thought you have when the night starts
        public Step[] steps;
    }
}
