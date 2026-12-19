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
