# Groundglass Atelier Control Reference

This is the authoritative controller reference for the Quest MVP. Groundglass Atelier uses contextual controls: the same physical input may have a different, clearly stated role during placement or ground registration. The headset shows only the controls needed for the current act.

## Always available

| Input | Action |
| --- | --- |
| Y | Open or close Tools. |
| B or left grip | Clear View immediately. Placement and session state are retained. |
| Right trigger, hold | Show Study; release to return to the current Veil. |
| Right grip, press | Brief Show Study pulse outside Placement. |
| Left trigger | Restore controls and the Study from Clear View when tracking and registration permit it. |

## Threshold and Tools

| Input | Action |
| --- | --- |
| A | Enter, continue, or choose the highlighted Tool. |
| X | Return to the previous demonstration step. |
| Left stick up/down | Browse Tools. |
| Y | Close Tools. |

## Place Study

| Input | Action |
| --- | --- |
| Right stick | Move the Study across the registered surface. |
| Left stick up/down | Scale uniformly. The complete Study stops at the surface boundary rather than cropping. |
| Left stick left/right | Rotate. |
| Right grip, hold | Fine adjustment for movement, scale, and rotation. |
| A | Fix Position. |
| X | Begin Again from the fitted position. |
| Left Menu | Cancel. When revising a fixed Study, cancellation restores the fixed placement. |

## Set Ground

Capture proceeds clockwise: top-left, top-right, bottom-right, bottom-left.

| Input | Action |
| --- | --- |
| A | Sample the right-controller probe at the current mark. Hold it still during sampling. |
| X | Undo the most recent mark. |
| Left Menu | Cancel during capture; accept during boundary review. |

After the first three marks, a larger red target shows the predicted bottom-left corner. Move the probe into its capture zone and press A. The fourth point snaps to an exact rectangle. A mark that is too far from the guide is rejected with recovery instructions.

## Working View and Veil

| Input | Action |
| --- | --- |
| Right trigger, hold | Show Study temporarily. |
| Right stick click | Start, pause, or resume Veil. |
| Left stick click | Reverse a running Veil; otherwise request Return to Mark. |
| B or left grip | Clear View. |
| Y | Reopen Tools to revise placement or change instrument. |

## Optical instruments

| Instrument | Right stick |
| --- | --- |
| Camera Lucida, Camera Obscura, Claude Glass | Up/down adjusts the active layer. Left/right adjusts nominated Veil. |
| Combined Optics | Up/down adjusts the selected layer. Left/right chooses the layer. |
| Mural Mapping | Left/right chooses columns; up/down chooses rows. A portrait ground uses 2 × 3; a landscape ground uses 3 × 2. |

When **X Notes** appears beneath a focused item in Tools, press **X** for its beginner definition, period, typical setting and source. Press **A** or **X** to return. See [Instrument Notes](INSTRUMENT_NOTES.md) for the full source record and image policy.

## Grid traditions

The short note beneath the focused item in Tools is the controller equivalent of a hover explanation. Choosing the instrument opens a fuller note; the note withdraws with the rest of the interface in Clear View.

**Camera Obscura — thirds.** The 3 × 3 guide supports comparison through thirds, centre axes and horizon relationships within a framed field. It is offered as an observational and compositional aid, not as a rule that artwork must obey.

**Mural Mapping — squaring.** Artists have long divided a drawing and its destination into corresponding sections so that proportions can be compared and transferred one section at a time. Groundglass uses six sections and changes their arrangement with the registered ground: 2 × 3 in portrait and 3 × 2 in landscape. This keeps the individual sections close to square and makes directional comparison less distorted.

The left stick adjusts pulse duration vertically and Veil duration horizontally outside Placement. These advanced adjustments are secondary to the core drawing workflow.

## Interaction principles

- Essential actions never depend on a hidden gesture.
- Clear View is always recoverable and never discards placement.
- Placement changes require Fix Position before entering Working View.
- Red Ochre is reserved for capture guidance, warnings, and recovery.
- Contextual instructions withdraw when the artist clears the view.
