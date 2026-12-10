# Above & Below

## Project Overview

Above & Below is a 2D mobile platformer developed for the CMP5402 Mobile Game Development module at Birmingham City University.

The game is based around a gravity flipping mechanic that allows the player to travel between the surface and an underground world. Players must navigate obstacles and strategically switch between both environments to reach the end of each level before their underground time runs out.

## Project Information

- **Developer:** Sawdah Hassan
- **Module:** CMP5402 Mobile Game Development
- **Game Engine:** Unity 6.3 (6000.3.27f2)
- **Programming Language:** C#
- **Target Platform:** iOS
- **Gameplay Orientation:** Landscape
- **Test Device:** iPhone 17
- **Operating System:** iOS 26.6.2
- **Release Candidate:** Build #136
- **Build Date:** 9 December 2026

## Gameplay Features

- Character selection
- Interactive tutorial
- Touch-based movement, jumping and gravity flipping
- Surface and underground environments
- Underground countdown timer
- Level completion and progression
- Game over and restart functionality
- Pause and settings menus
- Mobile vibration feedback with an adjustable preference
- Automatic pausing when the application loses focus
- Persistent level progression using PlayerPrefs
- Reset progress functionality
- Screen orientation guidance

## Controls

| Control | Function |
| --- | --- |
| Left Arrow | Move left |
| Right Arrow | Move right |
| Jump Button | Jump over obstacles |
| Flip Button | Switch between the surface and underground |
| Pause Button | Pause gameplay and access settings |

The game was designed to be played using on-screen touch controls without requiring an external controller or keyboard.

## Project Setup

1. Clone or download this GitHub repository.
2. Install Unity version 6000.3.27f2 through Unity Hub.
3. Add the iOS Build Support module if required.
4. Open the `AboveAndBelow` project folder through Unity Hub.
5. Allow Unity to import the project assets and package dependencies.
6. Open the MainMenu scene.
7. Enter Play Mode to test the game within the Unity Editor.

The `AboveAndBelow` folder contains the current Unity project. The older project folder is not required to run the release candidate.

## Unity Package Dependencies

| Package | Version |
| --- | --- |
| 2D Animation | 13.0.6 |
| 2D Aseprite Importer | 3.0.2 |
| 2D PSD Importer | 12.0.2 |
| 2D Sprite | 1.0.0 |
| 2D SpriteShape | 13.0.0 |
| 2D Tilemap Editor | 1.0.0 |
| 2D Tilemap Extras | 6.0.3 |
| 2D Tooling | 1.0.4 |
| Input System | 1.20.1 |
| Universal Render Pipeline | 17.3.0 |
| Unity UI | 2.0.0 |

The complete package dependency list is available in the project's [manifest.json](AboveAndBelow/Packages/manifest.json) file.

## iOS Build and Installation Instructions

The iOS release candidate was generated using the university's mobile build server.

1. Visit https://builds.rdsoftware.uk.
2. Sign in using an authorised account.
3. Submit the following GitHub repository URL:

   https://github.com/sawdah22/Mobile-Game-Development.git

4. Select the main branch and the AboveAndBelow Unity project using the appropriate build configuration.
5. Submit the build and wait for it to complete.
6. Open the build server on the target iOS device.
7. Locate the completed build and select Install.
8. Follow the installation prompts.
9. Launch Above & Below and rotate the device to landscape when entering gameplay.

The release candidate tested for Milestone 3 was Build #136, generated on 9 December 2026.

## Development and Assessment Evidence

Further development documentation and assessment evidence can be accessed through the following links:

- [Project Wiki](https://github.com/sawdah22/Mobile-Game-Development/wiki)
- [Milestone Feedback and Improvements](https://github.com/sawdah22/Mobile-Game-Development/wiki/Milestone-Feedback-and-Improvements)
- [GitHub Issues](https://github.com/sawdah22/Mobile-Game-Development/issues)
- [Project Board](https://github.com/sawdah22/Mobile-Game-Development/projects)
- [Pull Requests](https://github.com/sawdah22/Mobile-Game-Development/pulls?q=is%3Apr+is%3Aclosed)
- [Commit History](https://github.com/sawdah22/Mobile-Game-Development/commits/main/)
- [Releases](https://github.com/sawdah22/Mobile-Game-Development/releases)

The Wiki contains the device testing record, milestone feedback, development improvements and known faults.

## Device Testing

Physical device testing was conducted throughout development using an iPhone 17.

Testing identified issues relating to player visibility, ground collisions and user interface scaling. These issues were investigated, corrected and retested through subsequent iOS builds.

The release candidate was tested for touch controls, level progression, game over and restart functionality, vibration feedback, application pause and resume behaviour, and persistent progress.

A detailed testing record, including successful tests and identified faults, is available in the project Wiki.

## Known Faults

| Known Fault | Priority | Planned Action |
| --- | --- | --- |
| Pause and settings interfaces do not display correctly when the device is rotated to portrait during gameplay. | Medium | Improve orientation handling so gameplay menus remain appropriate for landscape orientation. |

This issue remains open and will be addressed before the final submission.

## Asset Acknowledgements

The player character designs and associated animations were created during development. Third-party environmental and decorative assets were also incorporated into the game.

| Asset | Creator | Source |
| --- | --- | --- |
| Woods Tileset and Background | Karsiori | https://karsiori.itch.io/woods-tileset-and-background |
| Waving Triangular Flag | TwiceUponATime | itch.io |

Third-party assets remain subject to their respective original licences. Their ownership is retained by their original creators. Full source links and licence details will be verified before the final submission.

## Licence

The original source code authored for this project is licensed under the GNU General Public License v3.0 (GPL-3.0).

See the [LICENSE](LICENSE) file for further information.

This licence does not grant additional rights over third-party assets, Unity software or other externally licensed materials.

## Development Status

Milestone 3 - Polished Beta / Release Candidate

Development remains ongoing in preparation for the final submission in January 2027.
