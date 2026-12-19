# DDJ-SX mapping for rekordbox 7

The MIDI addresses stay the same as in Serato and rekordbox 5/6.
Only the function names change.

KEY LOCK on the left deck must be lit.
The DDJ-SX then sends the MIDI messages this mapping expects.

## Pad modes

| Control | Serato | rekordbox 5/6 and 7 |
| --- | --- | --- |
| HOT CUE | Hot cues 1-8, SHIFT deletes | Hot Cue, SHIFT deletes |
| SHIFT+HOT CUE | | Beat Jump |
| ROLL | Loop roll | Pad FX1 |
| SHIFT+ROLL | | Pad FX2 |
| SLICER | Slicer | Slicer |
| SHIFT+SLICER | | Slicer Loop |
| SAMPLER | Samples | Sampler, SHIFT stops |
| SAMPLER long press | Velocity | Velocity Sampler |

## Beat FX

| Control | Serato | rekordbox 7 |
| --- | --- | --- |
| FX ON 1-3 | DJ-FX slot on | FX1-1On, FX1-2On, FX1-3On or FX2 |
| SHIFT+FX ON | Select effect | FX1-1Select and following |
| FX KNOB 1-3 | Slot parameter | FX1-1, FX1-2, FX1-3 |
| BEATS | Beat multiplier | FX1Beat / FX2Beat |
| TAP | Tap tempo, hold for auto | FX1Tap / FX2Tap |
| FX ASSIGN | FX to deck | FX1Assign1-4, FX2Assign1-4 |
| FILTER | Channel FX | Color FX, CFXParameterCH1-4 |

## Deck and mixer

| Control | Serato | rekordbox 7 |
| --- | --- | --- |
| PLAY/PAUSE | Play/pause, SHIFT stutter | PlayPause |
| CUE | Temporary cue | Cue |
| SHIFT+CUE | Track start | JumpToTrackStart |
| SYNC | Sync on | Sync |
| SHIFT+SYNC | Sync off | Master |
| KEYLOCK | Keylock | MasterTempo |
| TEMPO | Tempo | TempoSlider |
| VINYL / JOG MODE | Vinyl or jog | Vinyl |
| SLIP | Slip | Slip |
| CENSOR | Censor | SlipReverse |
| SHIFT+CENSOR | Reverse | Reverse |
| AUTO LOOP, 1/2X, 2X, IN, OUT | Loop | AutoLoop, LoopHalf, LoopDouble, LoopIn, LoopOut |
| TRIM, EQ, channel, crossfader | Mixer | Gain, EQ, ChannelFader, CrossFader |
| LOAD | Load track | Load |
| BROWSER | Library | Browse |
| PANEL SELECT | REC/FX/Sampler | FxPanel |

MASTER LEVEL, BOOTH, HEADPHONES MIX, and HEADPHONE VOLUME stay in the hardware.
They send no MIDI and are not part of the software mapping.
