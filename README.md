# PoEFlasks

A Windows console utility for Path of Exile 1 at **2560 × 1600 borderless**. It samples two small regions on the life and mana globes and sends the top-row **1** or **2** key when the corresponding color disappears for three consecutive samples. Each key has a separate two-second cooldown.

> **Account risk:** Grinding Gear Games prohibits automated software under its [Terms of Use](https://www.pathofexile.com/legal/terms-of-use-and-privacy-policy). Using this utility can result in a ban. This project is unofficial and has not been tested in live gameplay.

## Setup

1. Assign life to **1** and mana to **2**. Run **PoEFlasks.exe**. Monitoring starts off.
2. With the game focused and both resources full, hover over solid red halfway up the usable life globe and tap **F6**.
3. Hover over solid blue one quarter of the way up the usable mana globe and tap **F7**. Avoid reserved areas, borders and highlights.
4. Move the pointer away and press **F8** to start. Both points must still be filled. A high tone means on, a low tone means off and a double tone indicates an error. Check the console for details.
5. Press **F8** to pause before opening menus or chat. **F9** exits.

Recalibrate after every launch. Choose higher points to trigger sooner. Globe height is only an approximation of the resource percentage. Losing focus disarms monitoring. Return to the game and press F8 with both points filled to resume.

## Limitations

Overlays, loading screens and visual effects can hide the selected colors. The utility cannot check flask charges or distinguish a covered globe from a depleted one. It can repeat a key every two seconds while the color remains absent.

## Build and test

From the repository folder in Windows PowerShell with the 64-bit .NET Framework 4.x compiler installed, close the running utility and run:

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /r:System.Drawing.dll PoEFlasks.cs
.\PoEFlasks.exe test
```

The test checks calibration bounds, sample colors and cooldown logic without sending game input.
