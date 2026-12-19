# Pioneer DDJ-SX Fix and Mapping for rekordbox 7

By Daniel Airich  
Instagram: [@ravescanner](https://www.instagram.com/ravescanner/)  
Source: [github.com/AirichDE/DDJ-SX-Fix-Mapping](https://github.com/AirichDE/DDJ-SX-Fix-Mapping)

This project sets up a Pioneer DDJ-SX on Windows for rekordbox 7.

The fix restores the rekordbox mapping `PIONEER DDJ-SX.midi.csv`.
On first detection, rekordbox can create that user file with only the header.
Buttons, knobs, and faders then do nothing.

The source code is public. Anyone can read it, build it, and use it.

## Requirements

- Windows
- rekordbox 7
- Core, Creative, or Professional plan, activated on this computer
- Pioneer DDJ-SX Windows driver 1.100
- Firmware 1.07, if the unit is older

The Free plan cannot control the DDJ-SX.
The DDJ-SX is not a Hardware Unlock device.

## Install

1. Download `DDJ-SX-Rekordbox-Setup.exe` from the [latest release](https://github.com/AirichDE/DDJ-SX-Fix-Mapping/releases/latest).
2. Start the installer.
3. Click **Install mapping fix**.
4. If the driver is missing, open the driver page from the installer.
5. Restart rekordbox.

## After installation

1. Sign in with a paid plan and activate this computer.
2. Open PERFORMANCE.
3. Set audio to `Pioneer DDJ_SX ASIO`.
4. Turn on KEY LOCK on the left deck. The button must be lit.
5. Press PLAY on deck 1.

## Mapping

The mapping comes from the installed rekordbox version.
The installer copies it to:

`%APPDATA%\Pioneer\rekordbox6\MidiMappings\PIONEER DDJ-SX.midi.csv`

`docs/MAPPING.md` is the English overview.
`docs/umwandlung.csv` lists the Serato control names and the rekordbox functions.

| Control | Serato | rekordbox 7 |
| --- | --- | --- |
| HOT CUE | Hot cues | Hot Cue |
| SHIFT+HOT CUE | | Beat Jump |
| ROLL | Loop roll | Pad FX1 |
| SHIFT+ROLL | | Pad FX2 |
| SLICER | Slicer | Slicer |
| SAMPLER | Samples | Sampler |
| FX ON 1-3 | DJ-FX slot | Beat FX slot |
| FILTER | Channel FX | Color FX |
| PLAY, CUE, LOAD, mixer | as labeled | same function |

## Driver and firmware

Driver and firmware belong to Pioneer and are not included.

- Driver 1.100: https://support.alphatheta.com/en-US/articles/22976875955609?product=4416570097177
- Firmware 1.07: https://support.alphatheta.com/en-US/articles/22976696032025
- Instagram: https://www.instagram.com/ravescanner/

If the unit already has firmware 1.07, do not flash it again.

## Build

Windows with .NET Framework 4 is enough:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

The installer is written to `dist\DDJ-SX-Rekordbox-Setup.exe`.
The installer source is `src\Program.cs`.

## What this fix does not do

- It does not change the firmware.
- It does not change rekordbox.
- It does not replace a paid rekordbox plan.

## License

MIT. See `LICENSE`.
