# PoEFlasks

A Windows desktop utility for Path of Exile 1 with automatic resolution detection and a 2560 × 1600 reference layout. It samples two small regions on the life and mana globes and sends the top-row **1** or **2** key when the corresponding color disappears for three consecutive samples. Each key has a separate two-second cooldown.

> **Account risk:** Grinding Gear Games prohibits automated software under its [Terms of Use](https://www.pathofexile.com/legal/terms-of-use-and-privacy-policy). Using this utility can result in a ban. This project is unofficial

## Setup

1. Assign life to **1** and mana to **2**. Run **PoEFlasks.exe**. Monitoring starts off.
2. Life loads at **(198, 1495)** and mana at **(2309, 1457)** relative to the game client.
3. Focus PoE with both globes full and press **F8** to toggle monitoring. **F9** exits.
4. Switching away suspends key presses. Returning to the same game window resumes monitoring automatically. Chat and menus leave monitoring active and may receive flask keys.

Edit life (50%) and mana (25%) thresholds in the app. Percentages estimate fill using a default globe height of 200 pixels at 1600p. To calibrate, hover at the selected percentage from the bottom of a filled globe. Press **F6** for life or **F7** for mana. Move the cursor away and press **F8** to restart. Settings save to PoEFlasks.ini beside the app.

## Limitations

Overlays, loading screens and visual effects can hide the selected colors. The utility cannot check flask charges or distinguish a covered globe from a depleted one. It can repeat a key every two seconds while the color remains absent.

## Build and test

From a clean checkout with the .NET Framework compiler on PATH, run `csc /target:winexe /win32icon:PoEFlasks.ico PoEFlasks.cs`. Run `PoEFlasks.exe test` without a saved INI file. Exit code 0 indicates success.
