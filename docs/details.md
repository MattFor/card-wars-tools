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

Keep the signing key. Android installs an update only when it has the same signature; without the key you must remove the app, and that deletes its progress.

### What the recipe changes

- `android/edits.tsv` holds nine one-line edits. Seven switch off wrappers of Java plugins that the port does not carry: Play Games, the store and analytics.
- Two edits and `AndroidStreamingAssets.cs` make the game copy its data files out of the package at first start. The game reads them as plain files.
- `AndroidBuild.cs` sets IL2CPP, 64-bit ARM, minimal code stripping and your signing key.
- An edit that matches nothing stops the build. This happens when the port changed the line.

### What is tested

- An Android 11 emulator, with the x86-64 build of the same code: the terms dialog, the menu, the quest map and a battle with cards placed by touch. Progress stayed after a restart.
- A Galaxy S24 Ultra with Android 17, with the ARM64 build: it installs, starts, loads its data and shows the terms dialog.
- Not tested: the phone past the terms dialog, sound, a battle to its end, and the on-screen keyboard.
- The first build took 10 minutes on a 16-core laptop, a later one 7 minutes.

With a network connection the port talks to the server of its author, under a player id that it makes. The recipe does not change that.
