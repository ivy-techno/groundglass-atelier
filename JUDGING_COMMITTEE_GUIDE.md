# Groundglass Atelier — judging committee guide

**Review this file first.** It is the single orientation document for the project. The linked engineering, historical and testing documents provide detail, but a judge should not need to search the repository to understand the work.

**Current review point:** 22 July 2026  
**Functional target:** Meta Quest 3  
**Last installed device build:** `0.1.15`, version code 16, ARM64 IL2CPP, debug signed  
**Latest source iteration:** `0.1.16`, version code 17; includes the educational Instrument Notes layer and adaptive grid explanations and awaits the next device build.

## The project in one minute

Groundglass Atelier is a mixed-reality optical instrument for artists. It helps an artist choose a Study, register it to a real surface, compare proportion and placement, lower its visual dominance through Veil, reveal it briefly through Show Study, and then withdraw through Clear View.

It does not generate, complete, beautify or style-transfer artwork. The artist remains the author. The project asks a simple question:

> Can technology help an artist look more carefully, then recede?

The work descends conceptually from the camera obscura, camera lucida, Claude glass, ground-glass focusing screen and workshop transfer grids. The interface uses their principles without imitating antique furniture or turning the experience into a game menu.

The [tool study graphics](docs/reference/tool-cards/README.md) provide a visual introduction to each instrument. They are labelled proof-of-concept illustrations, not runtime screenshots or historical source photographs.

The first [script stills](docs/reference/film/script-stills/README.md) batch provides the film's title cards and a simulated digital Camera Lucida frame; the opening interaction slot remains reserved for a real build capture.

## What a judge should look for

The strongest review is a short, uninterrupted drawing workflow rather than a tour of every control.

When live garden footage is unavailable, the film may use the labelled [concept frames](docs/reference/film/concept-frames/README.md) as proof-of-concept reconstructions. Rough development stills may be retained alongside them as evidence of the working process. The two categories should remain clearly labelled: reconstructions communicate intended composition and interaction, while product claims must come from the installed Quest build.

1. **Enter the Atelier.** The threshold is brief and quiet.
2. **Open Tools** with Y and choose **Place Study**.
3. **Place Study.** Move with the right stick; scale and rotate with the left stick; use right grip for fine adjustment; press A for **Fix Position**.
4. **Working View.** The placement controls withdraw after fixing.
5. **Veil.** Adjust the reference until it assists observation without dominating it.
6. **Show Study.** Hold the right trigger to reveal the reference temporarily, then release.
7. **Clear View.** Press B or left grip. The visual field becomes quiet and placement is preserved.
8. **Reopen.** Press Y, choose **Revise Study Placement**, make a small correction, and fix it again.
9. **Recover.** Test cancellation, Return to Mark, and tracking interruption if safely available.

The success criterion is not whether every button responds. It is whether the artist can complete a short observational study without repeatedly searching for or fighting the interface.

## Current evidence

| Area | Status | Evidence |
|---|---|---|
| Unity project opens and compiles | Device/build evidence through 0.1.15 | Unity 6000.3.17f1; source validation and automated tests recorded in the build logs. |
| Android Quest target | Device tested | ARM64 IL2CPP APK installed and launched on the owner’s Meta Quest 3. |
| Passthrough and safety entry | Device tested | Observed on Quest 3 during the recorded smoke route. |
| Quest controller path | Device tested, with limited coverage | Direct `UnityEngine.XR.InputDevices` polling is the primary path; A/B/X/Y and grip/trigger actions have been exercised. |
| Bundled demonstration Study | Device tested on 0.1.15; source replacement pending next build | The owner-provided national-park landscape is now the active source Study; the prior placeholder is no longer part of the judging packet. |
| Set Ground | Partially device tested; source validated | Four-corner capture, stable-pose sampling, undo/cancel and rectangular validation exist; complete accuracy and repeatability remain acceptance work. |
| Move, scale, rotate, Fix Position | Source validated and device exercised during development | Aspect ratio is preserved; enlargement is stopped before the Study is cropped by the registered ground. |
| Veil | Source validated and device exercised | Continuous visibility adjustment is reversible and separated from Clear View. |
| Show Study | Implemented; final acceptance still required | Hold-to-reveal preserves placement and Veil state. |
| Clear View and restoration | Device tested | B/left grip withdraws the interface; A/left trigger restores it without discarding placement. |
| Adaptive Mural grid | Source validated | Portrait ground uses 2 × 3; landscape ground uses 3 × 2 to keep transfer sections close to square. |
| Instrument Notes | Implemented in 0.1.16 source; device verification pending | X opens period, definition, setting and source notes for supported traditions. |
| Ten-minute drawing session | Not yet accepted | This remains the most important final human evaluation. |

Status terms are deliberately conservative: **Implemented** means present in source; **Device tested** means observed on the named Quest; **Demo accepted** requires the recorded acceptance gate.

## Why the grids look the way they do

- **Camera Obscura uses 3 × 3** because it is a compositional guide for thirds, centre axes and horizon relationships.
- **Mural Mapping uses six near-square sections** because its purpose is proportional transfer, not compositional thirds. On the current portrait A2 ground (420 × 594 mm), 2 × 3 produces approximately 210 × 198 mm cells. A landscape ground automatically changes to 3 × 2.

The dimensions are derived from the registered surface orientation. They are not arbitrary software dimensions. The Tools menu and Instrument Notes explain this to the artist.

## Historical approach

Instrument Notes gives beginners a concise definition, period, typical setting and source. Dates are qualified where a single “first used” year would be misleading:

- Camera Lucida — Wollaston patent, 1806; named in 1807.
- Camera Obscura — optical principle known in antiquity; detailed early analysis in the eleventh century; later adopted in room-sized and portable drawing forms.
- Claude Glass — documented artists’ examples survive from the mid-eighteenth century.
- Squaring — a workshop transfer method common by the fourteenth and fifteenth centuries, with older and broader precedents.
- Ground-glass screen — established in nineteenth-century view-camera practice.

Historical images are retained as source records first. No museum image is bundled into the runtime without an explicit rights statement, attribution and local provenance record. See the [Museum reference shelf](docs/reference/museum/README.md).

## Technology at a glance

- Unity `6000.3.17f1`
- Built-in mobile/forward render pipeline
- Android ARM64 IL2CPP
- OpenXR `1.16.1`
- XR Management `4.5.4`
- Meta OpenXR `2.5.1`
- Unity Input System `1.19.0` plus direct Quest feature polling
- Meta Quest 3 as the only functional target
- Quest controllers as the dependable baseline input
- No required cloud service or runtime image-generation call

The shared Study and placement models remain engine-independent; Quest/OpenXR and Meta-specific calls are isolated in adapters.

## Evidence files

The repository includes the following useful evidence without requiring a judge to inspect the entire source tree:

- [Latest installed APK](outputs/GroundglassAtelier-Quest-0.1.15-dev-2026-07-22.apk) — SHA-256 `1682986352DA8DD2ECEB86C0B76FA23CF3A76FF0463AB630A3991461EDC395E2`.
- [Live Quest capture](artifacts/progress-captures/groundglass-0.1.15-live.png).
- [Placement capture](artifacts/progress-captures/groundglass-0.1.14-placement.png).
- [Interaction capture](artifacts/progress-captures/groundglass-0.1.14-interaction.mp4).
- [MVP audit](GROUNDGLASS_MVP_AUDIT.md) — technology stack, functional classification, blockers and preservation decisions.
- [MVP test plan](GROUNDGLASS_MVP_TEST_PLAN.md) — complete manual acceptance route.
- [Testing record](docs/TESTING.md) — automated, physical, safety and privacy evidence.
- [Controls](docs/CONTROLS.md) — Quest input reference.
- [Instrument Notes](docs/INSTRUMENT_NOTES.md) — beginner-facing historical content and sources.
- [Design system](GROUNDGLASS_DESIGN_SYSTEM.md) — typography, language, palette, layout and motion decisions.

## Known limitations

- The current APK is a development build, not a store-distributed release.
- Full four-corner physical accuracy and repeatability are not yet accepted.
- Plane detection, hand tracking, persistent world anchors, accounts, cloud libraries and collaboration are outside this MVP.
- Local image import remains deferred until a reliable, narrow Quest path is available; the supplied demonstration Study is the dependable route.
- The full ten-minute drawing-session acceptance test still needs to be completed.
- Historical source images remain outside the runtime until exact reuse rights are cleared.

These limitations are intentional scope boundaries, not hidden features.

## Human direction and model assistance

The artistic premise, product boundaries, reference choices, historical framing, acceptance criteria and final judgments were human-directed. Codex and GPT-5.6 supported implementation, architecture, debugging, interaction design, UX language, design-system development, historical research, documentation and iterative critique. They did not autonomously author the artwork or make unreviewed artistic decisions.

## Recommended judging sequence

1. Read this guide.
2. Run the short Quest workflow above.
3. Spend several minutes in Clear View with the Study faintly veiled.
4. Read [Instrument Notes](docs/INSTRUMENT_NOTES.md) and the [Museum source register](docs/reference/museum/SOURCE_REGISTER.md).
5. Consult the [MVP audit](GROUNDGLASS_MVP_AUDIT.md) and [testing record](docs/TESTING.md) only for technical evidence or unresolved limitations.

The project should be judged as an optical instrument in use: establish the Study, support looking, and then recede.
