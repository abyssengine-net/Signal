<img width="1197" height="644" alt="image" src="https://github.com/user-attachments/assets/5ff22d25-3b56-4580-9519-e8ddf66767bc" />

# Signal

The menus of a small game, SIGNAL, made with [AbyssEngine](https://abyssengine.net). Signal is
[SkyHop](https://github.com/abyssengine-net/SkyHop) with new style sheets: the same documents and C# code in a
sharp, console-like look. All the motion is in style sheets.

## Features

- A title screen on a dark grid, with a scanning line, corner brackets and a blinking status light.
- A title and menu that slide in from the left.
- Menu items that step right on hover, with an amber edge.
- Settings, Level Select and Quit panels that slide in and out.
- Animated tabs, switches, sliders, and a dropdown with a thin scrollbar.
- Level tiles that slide in, step up on hover, and shake when locked.
- A loading screen and pop-up notifications.
- A **Reduce motion** setting that turns the animation off.

## Controls

| Action | Keyboard and mouse | Gamepad |
| --- | --- | --- |
| Select | Mouse or arrow keys | Left stick or D-pad |
| Press | Click or Enter | A |
| Close, or quit | Escape | B |

## Run it

1. Open the project in AbyssHub. The Hub installs the engine version the project uses.
2. Open `assets/scenes/Main.scene` and press **Play**.

## Where the animations are

| File | Contains |
| --- | --- |
| `theme.css` | Colors, the fonts, every control, panels opening and closing, Reduce motion |
| `main-menu.css` | The grid, the scanning line, the corners, the title, the menu and the status light |
| `settings-panel.css` | The tab marker and the pages |
| `level-select.css` | The tiles sliding in |
| `level-card.css` | A tile's hover, press and shake, and its rank bars |
| `quit-dialog.css` | The quit dialog |
| `loading-screen.css` | The loading screen, its turning square and its progress bar |
| `toast.css` | Notifications |

These files are in `assets/ui/`, next to the `.ui` documents they style. The scripts in `scripts/` add the `open`
class to a panel when it opens and remove it when it closes.

## Credits

- **Chakra Petch** font by The Chakra Petch Project Authors (https://github.com/m4rc1e/Chakra-Petch), under the SIL
  Open Font License 1.1. See `assets/fonts/ChakraPetch/OFL.txt`.

Each build writes `THIRD-PARTY-NOTICES.txt` next to the game, with the licenses of everything it includes.
