# Pioneer DDJ-SX Fix und Mapping fuer Rekordbox 7

By Daniel Airich
Instagram: [@ravescanner](https://www.instagram.com/ravescanner/)

Dieses Paket richtet den Pioneer DDJ-SX unter Windows fuer Rekordbox 7 ein.

Der Fix stellt die Rekordbox-Abbildung `PIONEER DDJ-SX.midi.csv` wieder her.
Beim ersten Erkennen kann Rekordbox diese Benutzerdatei nur mit dem Kopf anlegen.
Dann kommen Tasten, Drehregler und Fader nicht an.

## Voraussetzungen

- Windows
- Rekordbox 7
- Plan Core, Creative oder Professional, auf diesem Computer aktiviert
- Pioneer DDJ-SX Windows-Treiber 1.100
- Firmware 1.07, falls das Geraet aelter ist

Der Free Plan steuert den DDJ-SX nicht.
Der DDJ-SX ist kein Hardware-Unlock-Geraet.

## Installation

1. `DDJ-SX-Rekordbox-Setup.exe` aus dem Release starten
   oder `DDJ-SX-Setup.bat` im entpackten Ordner.
2. Administratorrechte bestaetigen.
3. Falls der Treiber fehlt, die geoeffnete Pioneer-Seite nutzen.
4. Rekordbox neu starten.

## Danach in Rekordbox

1. Mit dem bezahlten Plan anmelden und diesen Computer aktivieren.
2. PERFORMANCE oeffnen.
3. Audio auf `Pioneer DDJ_SX ASIO` stellen.
4. KEY LOCK am linken Deck einschalten. Die Taste muss leuchten.
5. PLAY auf Deck 1 druecken.

## Mapping

Die Abbildung kommt aus der installierten Rekordbox-Version.
Das Setup kopiert sie nach:

`%APPDATA%\Pioneer\rekordbox6\MidiMappings\PIONEER DDJ-SX.midi.csv`

Die Namenstabelle `docs/umwandlung.csv` setzt die Serato-Tasten auf die Rekordbox-Funktionen.
Die kurze Uebersicht steht in `docs/UMWANDLUNG.md`.

Wichtige Umwandlungen:

| Taste | Serato | Rekordbox 7 |
| --- | --- | --- |
| HOT CUE | Hot Cues | Hot Cue |
| SHIFT+HOT CUE | | Beat Jump |
| ROLL | Loop Roll | Pad FX1 |
| SHIFT+ROLL | | Pad FX2 |
| SLICER | Slicer | Slicer |
| SAMPLER | Samples | Sampler |
| FX ON 1-3 | DJ-FX Slot | Beat FX Slot |
| FILTER | Channel FX | Color FX |
| PLAY, CUE, LOAD, Mixer | wie beschriftet | dieselbe Funktion |

## Treiber und Firmware

Treiber und Firmware gehoeren zu Pioneer und sind in diesem Paket nicht enthalten.

- Treiber 1.100: https://support.alphatheta.com/en-US/articles/22976875955609?product=4416570097177
- Firmware 1.07: https://support.alphatheta.com/en-US/articles/22976696032025
- Instagram: https://www.instagram.com/ravescanner/

Wenn das Geraet schon Firmware 1.07 hat, nicht erneut flashen.

## Was der Fix nicht macht

- Er aendert die Firmware nicht.
- Er aendert Rekordbox nicht.
- Er ersetzt keinen bezahlten Rekordbox-Plan.
