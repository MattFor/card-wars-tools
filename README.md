# Card Wars Tools

[![CI](https://github.com/MattFor/card-wars-tools/actions/workflows/ci.yml/badge.svg)](https://github.com/MattFor/card-wars-tools/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

Launcher for the community port of Adventure Time: Card Wars on Linux.

![The Card Wars window at the start of a battle: four landscape cards to place on the board](docs/images/card-wars-tools.png)

## Features

- Start Card Wars with one command or from the application menu. `card-wars` runs the native Linux build of the community port.
- The game works with no network connection.
- Arguments go to the Unity player, for example to open a window in place of fullscreen.
- The repository holds no game files. The guide links to the build to download.

## Requirements

- Linux with `bash`
- The Linux build of [shishkabob27/CardWars](https://github.com/shishkabob27/CardWars)

## Install

```sh
git clone https://github.com/MattFor/card-wars-tools
cd card-wars-tools
./install
```

`./install` links `card-wars` into `~/.local/bin` and writes a menu entry. Keep the clone: the link points into it. Then put the game in place as [docs/details.md](docs/details.md) says.

## Usage

```sh
card-wars                              # start the game
card-wars -screen-fullscreen 0         # start it in a window
CARD_WARS_DIR=~/somewhere card-wars    # use a game folder in a different place
```

[docs/details.md](docs/details.md) says where the game folder and the save are.

## Removal

```sh
./install --remove
```

This removes the link and the menu entry. The game and its save stay.

## License

MIT, see [LICENSE](LICENSE). By [MattFor](https://github.com/MattFor).
