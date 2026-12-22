# Details

`card-wars` starts the native Linux build of [shishkabob27/CardWars](https://github.com/shishkabob27/CardWars), the community port of Adventure Time: Card Wars.

## Get the game

1. Download the Linux build from the releases page of the project.
2. Unpack it so that `~/games/card-wars/CardWars/CardWars.x86_64` exists.
3. Run `card-wars`.

Set `CARD_WARS_DIR` to use a different folder: the one that holds `CardWars.x86_64`.

## Use

```sh
card-wars                         # start the game
card-wars -screen-fullscreen 0    # start it in a window
```

`card-wars` passes its arguments to the Unity player. The game reached a battle with no network connection.

The save is in `~/.config/unity3d/shishkabob/Card Wars`.

## Build for Android

The port has no Android build, and the original game is 32-bit, so it does not start on a phone that runs only 64-bit apps. `android/card-wars-android-build` builds the port for 64-bit ARM from its source.

You need:

- a clone of [shishkabob27/CardWars](https://github.com/shishkabob27/CardWars)
- the Unity command-line tool and the editor version that the project names, with Android Build Support, the Android SDK and NDK tools and OpenJDK
- a Unity licence; the Personal licence is enough
- `git`, `perl` and `keytool`; the OpenJDK of the editor has a `keytool`
- about 15 GB of disk space for the import cache of Unity

```sh
git clone https://github.com/shishkabob27/CardWars
android/card-wars-android-build card-wars.apk
adb install card-wars.apk
```

> [!CAUTION]
> The script resets the clone to a fixed commit. It discards your changes in `Assets`, `ProjectSettings` and `Packages`.

| Variable                | Default          | Use                                                           |
|-------------------------|------------------|---------------------------------------------------------------|
| `CARD_WARS_SRC`         | `./CardWars`     | the clone of the port                                         |
| `UNITY_CLI`             | `unity`          | the Unity command-line tool                                   |
| `CARD_WARS_COMMIT`      | the tested one   | a different commit of the port                                |
| `CARD_WARS_ABIS`        | `arm64`          | `arm64,x86_64` also builds for an x86-64 emulator             |
| `CARD_WARS_KEYSTORE`    | beside the clone | the signing key; the script makes it on first use (`KEYTOOL`) |
| `CARD_WARS_DEVELOPMENT` | not set          | `1` makes a development build with fuller logs                |
| `EDITION_VERSION`       | newest release   | the version after `MattFor Edition` in the settings           |

Keep the signing key. Android installs an update only when it has the same signature; without the key you must remove the app, and that deletes its progress.

### What the recipe changes

- `android/edits.tsv` holds one-line edits. Seven switch off wrappers of Java plugins that the port does not carry: Play Games, the store and analytics.
- Two edits and `AndroidStreamingAssets.cs` make the game copy its data files out of the package at first start. The game reads them as plain files.
- Eight edits and `PlayerNameScreen.cs` add the name screen. The start screen then shows the name that you chose, also with no connection.
- Six edits and `ScreenEdges.cs` keep buttons, counters and text away from the screen edges: 44 dp at the sides, or the camera cutout when it is wider, and 14 dp at the top and bottom. Frames and scenery still reach the edge, and so do the touch areas of the buttons there. The class also enlarges small text.
- One edit lets the quest map fill a screen that is longer than 16:9. Another keeps the hero cards in the top row.
- One edit makes the settings of the game show `MattFor Edition` and the version of this project after the version of the game.
- `save-kit.androidlib` adds the save backup.
- `AndroidBuild.cs` sets Android 8 as the oldest version, IL2CPP, 64-bit ARM, minimal code stripping, the version code and your signing key.
- An edit that matches nothing stops the build. This happens when the port changed the line.

### Change your name

1. Open the options, then **Settings**, then **Change Name**.
2. Type a name of 3 to 20 characters and tap **Save**. Closing the keyboard does not save it.

This needs a network connection, because the server refuses a name that another player has. Your deck, trophies and progress stay.

### Back up your save

1. Hold the icon of the game and tap **Back up save**. Choose a folder.
2. To put a save back, hold the icon and tap **Restore save**. Choose the file.

The backup holds your progress, settings, name and account. A restored save replaces the save on the server the next time that you play online. Your multiplayer name, deck and trophies on the server stay as they are.

> [!WARNING]
> The backup holds the key to your account. A person who has the file can play as you.

### What is tested

- An Android 11 emulator, with the x86-64 build of the same code: the terms dialog, the menu, the quest map and a battle with cards placed by touch. Progress stayed after a restart.
- A Galaxy S24 Ultra with Android 17, with the ARM64 build: an update keeps the account and progress, the menu and the settings work, the on-screen keyboard types a name, and the game runs at 120 frames per second.
- The name screen, in a Linux build of the same scripts with a local copy of the server: saving, each refusal, no connection, and a restart.
- The screen edges, in a Linux build of the same scripts at 3120x1440, 1560x720 and 1280x720: the menus, the deck pages, the quest map, a battle and its result.
- The save backup, on the same phone: after the app was cleared, a restore brought back the account and the progress, and the server accepted the account.
- Not tested: sound, and a battle played to its end by hand.
- The first build took 10 minutes on a 16-core laptop, a later one 7 minutes.

With a network connection the port talks to the server of its author, under a player id that it makes. The recipe does not change that. A name that you save goes to that server, and other players see it.
