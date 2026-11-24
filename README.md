<img width="1197" height="644" alt="image" src="https://github.com/user-attachments/assets/5ff22d25-3b56-4580-9519-e8ddf66767bc" />

# Signal

The menus of a small game, SIGNAL, made with [AbyssEngine](https://abyssengine.net) to show an
interface that moves the way a shooter's or a strategy game's does: quick and exact, a short slide and
a stop, with no overshoot. It is [Sky Hop](https://github.com/abyssengine-net/SkyHop)'s
menus in another look: the same documents and code, with style sheets of their own. Every move is in
its style sheets; its code only adds and removes classes and hears clicks.

## What is in it

- **The title screen**: a dark grid with a line sweeping down it for ever, a bracket at each corner and
  a status light blinking. The game's name slides in from the left, its amber rule is drawn out under
  it, and the menu's lines slide in after it, one after another.
- **Buttons**: each line of the menu steps right under the pointer, an amber edge lighting up at its
  left and its words turning white. Keys and a gamepad show a ring round the one they reach.
- **Panels**: Settings and Level Select slide in a short way from the left over the darkened title
  screen as the menu slides away; the quit dialog drops a short way from above. Each closes the same
  way backwards, and only then is hidden.
- **Settings**: three tabs over a line, an amber marker sliding to the one picked and its page sliding
  in as the last one slides out; square switches whose knob slides across and turns amber, sliders
  whose square handle grows as it is held, and a dropdown whose arrow turns over and whose list
  unfolds from its top, with a thin amber scrollbar when it is long. **Reduce motion** makes every
  move instant.
- **Level Select**: the level tiles slide in one after another as the panel opens. A tile steps up
  under the pointer, its edge turning amber; a locked one shakes when pressed.
- **The loading screen**: Continue fades it in over everything, a square turning a quarter at a time
  and a bar filling from its left edge, then fades it out again.
- **Notes**: a note slides in from the right edge, "Settings saved" or a level ready, and slides away
  three seconds later.

## Controls

| Action | Keyboard and mouse | Gamepad |
| --- | --- | --- |
| Point at and press | Mouse | |
| Move between controls | The arrow keys | Left stick, or the pad's arrows |
| Press | Enter | A |
| Close what is open, or ask to quit | Escape | B |

## Running it

Open the project from AbyssHub or in the editor, open `scenes/Main.scene` and press Play. It uses no
packages.

## Where each move is

| File | What it does |
| --- | --- |
| `assets/ui/theme.css` | The colors, the font, every control's look and motion, a panel's opening and closing, and Reduce Motion |
| `assets/ui/main-menu.css` | The grid, the sweep and the corners, the title and the menu sliding in, the menu sliding away behind a panel, the status light |
| `assets/ui/settings-panel.css` | The tabs' marker and the pages sliding across |
| `assets/ui/level-select.css` | The tiles sliding in one after another |
| `assets/ui/level-card.css` | A tile stepping up, sinking and shaking, and its rank bars |
| `assets/ui/quit-dialog.css` | The dialog dropping from above |
| `assets/ui/loading-screen.css` | The screen fading as one, the turning square and the bar filling from its left |
| `assets/ui/toast.css` | The note sliding in and out |

The documents (`assets/ui/*.ui`) hold the elements and their classes; the scripts (`scripts/`) give
each panel the class `open` as it opens and take it away as it closes, and add the panels to the title
screen as it is shown.

## Credits and licenses

- **Chakra Petch**, the font every menu is drawn in, by The Chakra Petch Project Authors
  (https://github.com/m4rc1e/Chakra-Petch), under the SIL Open Font License 1.1:
  `assets/fonts/ChakraPetch/OFL.txt`.
- **AbyssEngine**, and the software it carries, each under its own license.

Every build writes `THIRD-PARTY-NOTICES.txt` beside the game, with the license of everything it
carries, the font's included.
