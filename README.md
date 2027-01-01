# PoEFlasks

A Windows console utility for Path of Exile 1 at **2560 × 1600 borderless**. It samples two small regions on the life and mana globes and sends the top-row **1** or **2** key when the corresponding color disappears for three consecutive samples. Each key has a separate two-second cooldown.

> **Account risk:** Grinding Gear Games prohibits automated software under its [Terms of Use](https://www.pathofexile.com/legal/terms-of-use-and-privacy-policy). Using this utility can result in a ban. This project is unofficial and has not been tested in live gameplay.

## Setup

1. Assign life to **1** and mana to **2**. Run **PoEFlasks.exe**. Monitoring starts off.
2. Life loads at **(198, 1495)** and mana at **(2309, 1457)** relative to the game client.
3. Focus the game with both spots filled and press **F8**. A high beep means **ON**, a low beep means **OFF**, a medium beep confirms calibration, and two short beeps indicate an error. Check the console if activation fails.
4. Press **F8** to pause before opening menus or chat. **F9** exits.

Optional calibration pauses monitoring. Hover over solid red and tap **F6** for life or solid blue and tap **F7** for mana. Move the cursor away and press **F8** to resume. Restarting restores the defaults. Choose higher points to trigger sooner. Globe height is only an approximation of the resource percentage. Losing focus disarms monitoring. Return to the game and press F8 with both points filled to resume.

## Limitations

Overlays, loading screens and visual effects can hide the selected colors. The utility cannot check flask charges or distinguish a covered globe from a depleted one. It can repeat a key every two seconds while the color remains absent.

## Build and test

From the repository folder in Windows PowerShell with the 64-bit .NET Framework 4.x compiler installed, close the running utility and run:

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /r:System.Drawing.dll PoEFlasks.cs
.\PoEFlasks.exe test
```

Run `.\PoEFlasks.exe preview` to hear the ON, OFF, calibration and error sounds without sending keys. The test checks calibration bounds, sample colors and cooldown logic without sending game input.
