# angelfish_04

**A short horror story told entirely on a computer screen.**

It's November 2002. You're nightmoth, a teenager who can't sleep, and every night your online friend **angelfish_04** messages you. She always writes back. She knows what music you're playing, what's on your walls, and what your room looks like.

You've never told her any of it.

![Unity](https://img.shields.io/badge/Unity-2022.3%20%7C%206-black?logo=unity)
![Platform](https://img.shields.io/badge/platform-Windows%20%7C%20Mac-blue)
![Length](https://img.shields.io/badge/length-20--30%20min-purple)

---

## About

The whole game takes place on a fake early-2000s desktop. There's no 3D world and no walking around. Instead you have the apps on nightmoth's computer:

- **Messenger**: talk to angelfish_04 and choose your replies
- **Orbit**: browse her homepage, a guestbook, a webring, and a diary
- **Discman**: play and swap CDs, and read the liner notes
- **Webcam**: the only way to see your room, and it changes every night
- **My Files**: notes, logs, and one file that's locked
- **Texts**: messages that arrive one at a time

The story plays out over **five nights**. Each one gets a little more wrong.

## Features

- Five nights of branching dialogue that remembers your choices
- **Five endings**, a few of them hidden
- A webcam feed of a 2D room that changes as the story goes on
- Secrets in the files, the browser, and the CD cases
- Screen effects: blackouts, a CRT power-on, scanlines, static
- Every sound is generated in code, so the project has no audio files
- Saves which night you're on and which endings you've found

## How to play

| Action | How |
| --- | --- |
| Open an app | Click its desktop icon, or the **orbit** start button |
| Reply in chat | Click one of the reply buttons in Messenger |
| Move a window | Drag its blue title bar |
| Look at something in your room | Click it on the webcam feed |
| Turn off the monitor | **PWR** on the taskbar |
| End the night | **Log off for the night** after she signs off |

When angelfish asks you to do something, a pink bar at the top of Messenger tells you what. The Messenger tab flashes when she's waiting for a reply.

> Play with sound on. Headphones help.

### Screens
- **Start screen:** the title screen, with **Begin** (or **New game** and **Continue** if you have a save).
- **The game:** five nights on nightmoth's desktop.
- **Game over screen:** the ending screen. It shows which ending you got, how many of the five you've found, and a **Play again** button.

---

## Screenshots

| Start screen | The desktop |
| --- | --- |
| ![Start screen](Screenshots/start.png) | ![Desktop](Screenshots/desktop.png) |
| **Webcam** | **Game over screen** |
| ![Webcam](Screenshots/webcam.png) | ![Ending](Screenshots/ending.png) |

---

## Running the project

### What you need
- [Unity Hub](https://unity.com/download)
- **Unity 2022.3 LTS** or **Unity 6**, using the 2D template
- TextMeshPro (comes with Unity)

### Steps
1. Clone or download this repository.
2. In Unity Hub, click **Add → Add project from disk** and choose the `Angelfish_04` folder.
3. Open the project. The first time takes a few minutes while Unity rebuilds its `Library` folder.
4. If Unity asks to import **TMP Essentials**, click **Import**.
5. In the Project window, open `Assets/LonelyWire/Scenes/LonelyWire.unity`.
6. Set the Game view to **16:9**, then press **Play**.

If the scene is missing, run **Lonely Wire → Build Game Scene** from the top menu to recreate it.

---

## Project structure

```
Angelfish_04/Assets/LonelyWire/
  Scenes/          the game scene
  Scripts/
    Core/          GameManager, GameState, SaveSystem
    Story/         all dialogue (Story.cs) and in-game text (GameText.cs)
    Chat/          ChatManager runs the story, ChatWindow shows it
    OS/            Desktop, windows, icons, taskbar
    Apps/          Orbit, Discman, Webcam, My Files, Texts
    Room/          the 2D bedroom the webcam films
    Screens/       title, boot, night card, endings, and others
    Audio/         AudioManager and the sound generator
    UI/            UI helpers, captions, notifications
  Editor/          SceneBuilder (rebuilds the scene from code)
```

### How it works
- `GameManager` starts each night: the night card, then the boot screen, then the desktop.
- `ChatManager` goes through that night's script in `Story.cs` one step at a time. When angelfish asks you to do something, it waits until the app you use reports back.
- The bedroom is a real 2D scene off to the side. A second camera films it into a RenderTexture, which the Webcam app shows with a green tint.

### Editing the story
All the dialogue is in `Scripts/Story/Story.cs`:

```csharp
A("hey. you're on late again"),                         // she says this
C(O("yeah. can't sleep", "same. i never really sleep"),   // you pick a reply,
  O("i was waiting for you", "i was waiting too.")),      // she answers
AIf("rain", "it's raining where i am"),                  // only if you chose rain
W("webcam", "Open Webcam."),                             // wait for the player
```

---

## Reflection

<!--
Write this part in your own words. Some questions to answer:
- What did you plan to make at first, and how did it change? Why?
- What was the hardest bug or problem, and how did you figure it out?
- What did you learn about Unity (scenes, cameras, UI, scripts, Git)?
- What would you do differently, or add, with more time?
- What are you proudest of?
-->

---

## Credits and third-party contributions

Made by **Beau and Claude** for Game Design and Programming.

| What | Used for | License |
| --- | --- | --- |
| [Unity](https://unity.com) | Game engine | [Unity Terms of Service](https://unity.com/legal/terms-of-service) |
| [TextMeshPro](https://docs.unity3d.com/Packages/com.unity.textmeshpro@latest) | All in-game text | [Unity Companion License](https://unity.com/legal/licenses/unity-companion-license) |
| Liberation Sans (TextMeshPro's default font) | In-game font | [SIL Open Font License 1.1](https://openfontlicense.org) |
| [Unity Input System](https://docs.unity3d.com/Packages/com.unity.inputsystem@latest) (if your project uses it) | Mouse and keyboard input | [Unity Companion License](https://unity.com/legal/licenses/unity-companion-license) |
| [Claude](https://claude.ai) by Anthropic | AI help with code, story writing, and debugging | AI assistant; no license required |
| [Shields.io](https://shields.io) | Badges at the top of this README | [CC0](https://github.com/badges/shields/blob/master/LICENSE) |

All art in the game is made from simple shapes in code, and every sound is generated in code. No outside art or audio files are used.

## License

See [LICENSE](LICENSE).
