# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.1.1] - 07:57 CET 22-12-2026

### Changed

- Android: buttons, counters and text keep a distance from the screen edges and the camera cutout. A tap at the very edge still hits the button there.
- Android: larger text for the player panel, the health of creatures and other small labels.

### Fixed

- Android: the quest map fills long screens, and the quest star banner leaves the screen completely.
- Android: hero cards stay in the top row when you open **Choose Hero** again.

## [1.1.0] - 01:44 CET 22-12-2026

### Added

- Android: **Change Name** in the settings of the game. The start screen shows your name in place of the account number.
- Android: hold the icon of the game for **Back up save** and **Restore save**.
- Android: the settings of the game show `MattFor Edition` and its version.

### Changed

- Android: the game needs Android 8 or newer.

## [1.0.0] - 21:48 CET 19-12-2026

### Added

- `card-wars` starts the native Linux build of the community port of Adventure Time: Card Wars, also from the application menu.
- `android/card-wars-android-build` patches a clone of the port and builds it with Unity for a 64-bit Android phone.
- POSIX `install` script.

[1.1.1]: https://github.com/MattFor/card-wars-tools/releases/tag/v1.1.1
[1.1.0]: https://github.com/MattFor/card-wars-tools/releases/tag/v1.1.0
[1.0.0]: https://github.com/MattFor/card-wars-tools/releases/tag/v1.0.0
