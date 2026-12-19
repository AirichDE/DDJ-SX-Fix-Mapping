# DDJ-SX Mapping fuer Rekordbox 7

Die MIDI-Adressen bleiben dieselben wie in Serato und in Rekordbox 5/6.
Umgewandelt werden die Funktionsnamen.

Quellen:

- Pioneer `List of MIDI messages` fuer die Tastenbezeichnungen
- Serato DDJ-SX Quickstart fuer HOT CUE, ROLL, SLICER, SAMPLER und die FX-Slots
- Rekordbox-6-Abbildung `PIONEER DDJ-SX.midi.csv`
- Mitgelieferte Rekordbox-7.3.0-Abbildung, Pad-Typ `Pad`

Die Rekordbox-6-Datei und die Rekordbox-7-Datei sind zeichengleich.
Die importierbare Datei ist `PIONEER DDJ-SX.midi.csv`.
Die vollstaendige Namenstabelle ist `umwandlung.csv`.

Fuer Rekordbox muss KEY LOCK am linken Deck leuchten.
Dann sendet der DDJ-SX die MIDI-Befehle, auf die diese Abbildung zeigt.

## Pad-Modi

| Taste | Serato | Rekordbox 5/6 und 7 |
| --- | --- | --- |
| HOT CUE | Hot Cues 1-8, SHIFT loescht | Hot Cue, SHIFT loescht |
| SHIFT+HOT CUE | in Serato nicht als eigener Modus | Beat Jump |
| ROLL | Loop Roll | Pad FX1 |
| SHIFT+ROLL | | Pad FX2 |
| SLICER | Slicer | Slicer |
| SHIFT+SLICER | | Slicer Loop |
| SAMPLER | Samples | Sampler, SHIFT stoppt |
| SAMPLER lang | Velocity | Velocity Sampler |

## Beat FX

| Taste | Serato | Rekordbox 7 |
| --- | --- | --- |
| FX ON 1-3 | DJ-FX Slot ein | FX1-1On, FX1-2On, FX1-3On bzw. FX2 |
| SHIFT+FX ON | Effekt waehlen | FX1-1Select und folgende |
| FX KNOB 1-3 | Slot-Parameter | FX1-1, FX1-2, FX1-3 |
| BEATS | Beats-Multiplikator | FX1Beat / FX2Beat |
| TAP | Tap-Tempo, halten fuer Auto | FX1Tap / FX2Tap |
| FX ASSIGN | FX auf Deck | FX1Assign1-4, FX2Assign1-4 |
| FILTER | Channel FX | Color FX, CFXParameterCH1-4 |

## Deck und Mixer

| Taste | Serato | Rekordbox 7 |
| --- | --- | --- |
| PLAY/PAUSE | Play/Pause, SHIFT Stutter | PlayPause |
| CUE | Temporary Cue | Cue |
| SHIFT+CUE | Trackanfang | JumpToTrackStart |
| SYNC | Sync an | Sync |
| SHIFT+SYNC | Sync aus | Master |
| KEYLOCK | Keylock | MasterTempo |
| TEMPO | Tempo | TempoSlider |
| VINYL / JOG MODE | Vinyl oder Jog | Vinyl |
| SLIP | Slip | Slip |
| CENSOR | Censor | SlipReverse |
| SHIFT+CENSOR | Reverse | Reverse |
| AUTO LOOP, 1/2X, 2X, IN, OUT | Loop | AutoLoop, LoopHalf, LoopDouble, LoopIn, LoopOut |
| TRIM, EQ, Kanal, Crossfader | Mixer | Gain, EQ, ChannelFader, CrossFader |
| LOAD | Track laden | Load |
| BROWSER | Bibliothek | Browse |
| PANEL SELECT | REC/FX/Sampler | FxPanel |

MASTER LEVEL, BOOTH, HEADPHONES MIX und HEADPHONE VOLUME bleiben in der Hardware.
Sie senden kein MIDI und stehen deshalb in keiner Software-Abbildung.

## Import

1. PERFORMANCE oeffnen.
2. MIDI oeffnen.
3. Geraet `PIONEER DDJ-SX` waehlen.
4. IMPORT und `mapping\rb7\PIONEER DDJ-SX.midi.csv` waehlen.

Die Benutzerdatei unter `%APPDATA%\Pioneer\rekordbox6\MidiMappings\` enthaelt dieselbe Abbildung.

MIDI LEARN und die volle Controller-Steuerung brauchen einen Plan ab Core.
Der Free Plan reicht dafuer nicht.
