# Groundglass Atelier

**An augmented optical instrument for artists**

Groundglass Atelier helps an artist preserve a chosen view, register it to a real page, canvas, sign, or wall, and then withdraw the assistance as the artist continues through direct observation.

Its central proposition is:

> Set the ground. Pin the view. Lift the veil. Change instruments when needed. Return to independent work.

Groundglass Atelier continues the practical lineage of the camera lucida, camera obscura, Claude glass, ground-glass focusing screen, proportional grid, mural cartoon, pouncing, tracing, and measured transfer. It is one product organised around a persistent **Study**. A device is an instrument used during that Study; changing devices does not create a different artwork or product.

Groundglass Atelier does not generate, complete, beautify, or style-transfer artwork. It supplies temporary optical and spatial assistance. The artist remains the author.

## Competition decision

The approved competition scope is **Option A: Quest-first**.

- Meta Quest 3 is the only functional prototype target.
- Quest controllers are the dependable baseline input.
- iPhone and supported glasses are documented future instruments, not working applications in this prototype.
- Direct work with no overlay is a first-class instrument state.
- The shared architecture is device-neutral; Meta-specific integration remains isolated.
- Claude Glass processes a deliberately Frozen, Imported, or Demo reference. It does not process the live passthrough field in the competition baseline.
- The artist's environment remains untreated compositor passthrough.
- Demo Mode is part of the production application, not a separate showcase.

This choice protects the physical-surface workflow, Veil, Show Study, Clear View, mural demonstration, recording path, and reliability on real Quest 3 hardware.

## Current status

The current source snapshot is `0.1.16` (Android version code `17`). It includes the owner-provided national-park Study, enlarged EB Garamond typography, the restrained atelier palette and ruled dividers, Tools/Instrument Notes, adaptive mural-grid guidance, rectangular-corner snapping, bounded Study scaling, fixed placement state, Veil, Show Study, Clear View, placement editing, and recovery paths. The last installed device build is `0.1.15` (version code `16`); the `0.1.16` source still requires one final Quest 3 installation and physical acceptance pass.

Use [RELEASE_READINESS.md](RELEASE_READINESS.md) for the current handoff status and claims boundary. The historical build records below remain useful evidence, but they are not the status of the current source tree.

The Quest-first runtime is implemented: device-neutral Study and calibration domains, deterministic Veil and Clear View state, persistence codecs, Quest OpenXR/passthrough/tracking adapters, guided controller-tip four-corner capture and rectangular-ground validation, registered optical rendering, a mural mapping fixture, Return-to-Mark guidance, controller and keyboard controls, deterministic Demo Mode, and a server-side GPT-5.6 observational-guide boundary with local fallback. Runtime persistence UI, local image import, real mural crop/scale, and full physical acceptance remain later work; the current source-side placement and recovery foundations are covered in the release-readiness page.

Historical baseline `0.1.4` added a landscape Frozen reference photographed by Bailey Zindel and used under the Unsplash License, non-destructive reference-orientation handling, an A2 portrait (420 × 594 mm) room-test registration preset, and clean-cache Quest builds. That build’s asset provenance is retained in `docs/DEMO.md`; the current source reference is documented below.

Unity `6000.3.17f1` produced the 98,241,520-byte debug-signed ARM64 IL2CPP `0.1.4` APK on 2026-07-21 after **53/53 Unity EditMode tests** passed. Its SHA-256 is `D6595440F1D78365DF75AEEA89AEFF199C932F7E5D7FD7D08241E7F642C1DB28`. It installed and launched on the owner's Quest 3. The owner observed passthrough, safety entry, the Tools list, the upright Bailey Zindel Study, A2 portrait Set Ground instructions, the red probe, cancellation, and explicit restore. Complete four-corner capture, placement accuracy, Veil/Show Study device behaviour, lifecycle recovery, frame timing, and a ten-minute drawing session remain unaccepted.

The first post-baseline foundation batch adds pure-C# models for the four-state MVP journey and aspect-preserving editable Study placement. Unity passed **64/64 EditMode tests** with no C# compiler errors or warnings and built a 98,293,516-byte v2 debug-signed APK with SHA-256 `DFEF013555CA5EBC7B4660377134C78C1051C32A43909A0B1ABC51F63BDA12A0`. This newer artifact has not been installed or device-smoked because the new models are not yet connected to runtime presentation or input.

The current source replaces the earlier Bailey Zindel / Unsplash demonstration with an owner-provided national-park landscape photograph. Its provenance, permission boundary and checksum are recorded in `docs/DEMO.md`; the earlier placeholder is no longer part of the active project materials.

Unity `6000.3.17f1` produced the debug-signed ARM64 IL2CPP Quest build `0.1.2` on 2026-07-21 after **48/48 Unity EditMode tests** passed. Its SHA-256 is `91A5C814405AEB6E794AEF7C60CDC79103BE7756EA5DCFB99B8A7005F367EAE2`. That exact APK installed and launched on the owner's Meta Quest 3. The owner observed compositor passthrough, accepted the startup safety gate with A, entered Clear View with B, and restored the Direct View panel with A. This is limited device-smoke evidence only: physical Set Ground accuracy, pause/sleep/recenter, controller reconnect, 72 Hz frame timing, thermals, recording, and casting remain unaccepted.

Version `0.1.3` introduces an explicit **Set My Ground — A1 landscape** workflow, a visible controller contact probe, stable-pose sampling with outlier rejection, captured-corner markers, undo/retake, cancel, boundary review, and a Resources slot for a rights-cleared Frozen Demo reference. The corrected development build passed **51/51 Unity EditMode tests**, installed and launched on the Quest 3, and passed an operator-observed smoke route through Set Ground entry, first-corner sampling, marker placement, undo, cancel, explicit restore, and corrected panel-title fit. Full four-corner A1 registration, boundary acceptance, accuracy, repeatability, and recovery remain physically unverified.

Status language used by this project:

| Status | Meaning |
| --- | --- |
| Planned | Designed but not implemented. |
| Implemented | Present in source and exercised locally. |
| Device tested | Run on the named physical device. |
| Demo accepted | Passed the recorded acceptance gates on the named hardware. |

No feature is described as supported solely because an SDK exposes a related API.

## Competition baseline

The first accepted Quest build must demonstrate:

1. untreated passthrough and immediate Clear View;
2. selection of a rights-cleared bundled reference;
3. manual four-corner Set Ground on a real rectangular surface;
4. registration of the pinned reference to that ground;
5. distinct Camera Lucida, Camera Obscura, and Claude Glass layers;
6. readable combinations of those layers;
7. per-layer opacity and a nominated timed Veil;
8. complete disappearance of assistance without losing registration;
9. Show Study hold, release, and pulse;
10. manual drift correction and Return to Mark;
11. mural overview and local-section navigation;
12. one restrained GPT-5.6 observational exchange, with an explicitly labelled local fallback;
13. local Study save and restore;
14. honest Choose Instrument capability states;
15. deterministic Demo Mode reset;
16. a rehearsed Quest recording or casting path.

## Documentation

- [Judging committee guide](JUDGING_COMMITTEE_GUIDE.md) — start here for the complete project summary, workflow, evidence, historical rationale, limitations, and review sequence.
- [Release readiness](RELEASE_READINESS.md) — current source/build status, final Quest gate, evidence requirements, and claims boundary.
- [Final three-hour run sheet](FINAL_THREE_HOURS.md) — freeze, app decision, video export and upload order.
- [Product](docs/PRODUCT.md) — product intent, artist journey, optical modes, language, and experience boundaries.
- [Architecture](docs/ARCHITECTURE.md) — system boundaries, transforms, state, adapters, rendering, and failure behaviour.
- [Instruments](docs/INSTRUMENTS.md) — Quest, iPhone, glasses, direct work, and handoff.
- [Capabilities](docs/CAPABILITIES.md) — feature-level capability model and honest prototype matrix.
- [Decisions](docs/DECISIONS.md) — accepted decisions, assumptions, risks, and fallbacks.
- [Demo](docs/DEMO.md) — deterministic Demo Mode, staging, preflight, reset, and rehearsal.
- [Controls](docs/CONTROLS.md) — complete Quest controller reference and contextual interaction rules.
- [Instrument Notes](docs/INSTRUMENT_NOTES.md) — beginner definitions, historical periods, working settings, sources, and image policy.
- [Tool study graphics](docs/reference/tool-cards/README.md) — proof-of-concept visual cards for each instrument and workflow stage.
- [Museum reference shelf](docs/reference/museum/README.md) — source register and rights-aware image intake archive.
- [Video script](docs/VIDEO_SCRIPT.md) — two-minute submission narrative and capture plan.
- [Film concept frames](docs/reference/film/concept-frames/README.md) — labelled AI visualisations for garden passthrough and overlay sequences.
- [Script stills](docs/reference/film/script-stills/README.md) — first batch of exact title cards and simulated instrument frames for the film.
- [Testing](docs/TESTING.md) — automated, physical, safety, privacy, and competition acceptance gates.
- [Privacy](docs/PRIVACY.md) — local-first data handling, permissions, recording, and GPT consent.
- [Roadmap](docs/ROADMAP.md) — staged delivery and the gates for any later platform breadth.

## Intended repository shape

    groundglass-atelier/
      README.md
      docs/
      schemas/
      samples/
      unity/
      services/
      tools/

## Open, test, and build

Use Unity `6000.3.17f1` with Android Build Support, SDK, NDK, OpenJDK, and IL2CPP installed.

1. Open the `unity/` directory as a Unity project and allow package resolution.
2. Run **Groundglass Atelier > Configure Quest Project** if automatic first-import configuration reports a missing Android/OpenXR setting.
3. Open `Assets/GroundglassAtelier/Presentation/Scenes/GroundglassAtelier.unity` and press Play. The empty scene creates the source rehearsal runtime through `GroundglassRuntimeBootstrap`.
4. In desktop Play Mode use Space/Backspace for Demo next/previous, C for Clear View, O to explicitly restore, hold S for Show Study, I for Choose Tool, arrows and Enter to select, P to pulse, V to start Veil, K/L to start-pause-resume/reverse, M for Return to Mark, brackets for active-layer opacity, minus/equals for nominated Veil, comma/period for fade duration, semicolon/quote for pulse duration, and R to verify/cancel Set Ground while Clear View is active or reset otherwise.
5. On Quest use A for next/select, X for previous, B or left grip for redundant Clear View, left trigger to explicitly restore, hold right trigger for Show Study, right grip for pulse, Y for Choose Tool, and left Menu to verify recovered tracking, accept/cancel Set Ground, or reset. While holding left grip in Clear View, touch the right-controller tip to top-left, top-right, bottom-right, and bottom-left and press A at each mark. Outside the tool menu, the right stick adjusts active-layer opacity vertically; horizontally it adjusts nominated Veil, moves the mural section, or cycles the adjustable layer in Combined Optics. The left stick adjusts pulse duration vertically and fade duration horizontally. The right stick click starts, pauses, or resumes Veil; the left click reverses a running fade or requests Return to Mark.

Run source checks with:

    powershell -NoProfile -ExecutionPolicy Bypass -File tools/validate-source.ps1

Run Unity tests and build an APK with:

    powershell -NoProfile -ExecutionPolicy Bypass -File tools/build-quest.ps1 -UnityPath "C:\path\to\6000.3.17f1\Editor\Unity.exe" -DevelopmentBuild

The build script writes logs, NUnit XML, APK, size, and SHA-256 under `artifacts/` by default. It fails before building if Android ARM64/IL2CPP, the OpenXR loader, Meta Quest Support, Meta Session, Meta Camera passthrough, or a Quest controller profile is missing.

Shared domain and application code must not depend on Unity, OpenXR, or Meta types. Vendor calls belong in adapters. Shared Study state and device-local registration are persisted separately.

## Pinned technology baseline

- Unity 6.3 LTS `6000.3.17f1`;
- Input System `1.19.0`;
- OpenXR `1.16.1`, Meta OpenXR `2.5.1`, and XR Management `4.5.4`;
- AR Foundation `6.5.0`, XR Core Utilities `2.5.1`, and XR Composition Layers `2.4.0`;
- Unity Test Framework `1.6.0` (the built-in version resolved by Unity 6000.3.17f1);
- Android ARM64 IL2CPP Quest build;
- compositor passthrough for the environmental view;
- a small optional server boundary for GPT-5.6 so no API key ships in the headset application.

The editor, resolved package lock, Android SDK 36, NDK r27c, OpenJDK 17.0.18, debug signing certificate, APK manifest, and checksum are captured by the desktop build evidence. Quest OS and all physical-device evidence must still be captured by the first accepted device run. “Latest” is not a reproducible version.

## Development rule

## How Codex and GPT-5.6 were used

Codex and GPT-5.6 supported software implementation, architecture, debugging, interaction design, UX language, design-system development, historical framing, documentation, and iterative critique. They did not make artistic decisions autonomously. The artist directed the concept, evaluated the build, selected the Study, and made the final product and presentation decisions.

Work in small, runnable increments. At every stage:

- preserve the last working demo path;
- test on physical Quest hardware in proportion to the change;
- update known limitations and decisions;
- keep Clear View available;
- never substitute simulated or manual alignment claims for tested spatial behaviour;
- do not add art generation.

## Distribution target

The competition deliverable is a signed Quest APK, checksum, source tree, version matrix, permission manifest, clean-install instructions, Demo Mode instructions, test report, and known-limitations record. Store distribution, iPhone distribution, and glasses distribution are deferred.

## Licensing

No software or content licence has been selected. A licence must not be inferred from public visibility. The owner must choose one before external distribution. Every bundled reference, mural cartoon, font, shader, audio asset, and third-party package also requires recorded provenance and compatible terms.
