# Decisions

## How to read this register

This is the architecture decision and assumption register accepted on 2026-07-19. Decisions remain in force until a later entry explicitly supersedes them. Changing a decision requires recording the reason, affected tests, migration or fallback, and effect on the competition demo.

## Accepted decisions

### D-001 — Choose Option A, Quest-first

**Status:** Accepted

Build one polished Meta Quest 3 application. Preserve a shared Study architecture and capability UX for future iPhone and glasses instruments, but do not create empty or nonfunctional platform projects.

**Reason:** Physical registration, Veil, Show Study, Demo Mode, recording, and Quest reliability are central. A second platform would add ARKit, iOS signing, sync, conflict, and rehearsal work before the primary experience is proven.

**Revisit only if:** the Quest acceptance suite passes and three consecutive cold-start demo rehearsals succeed without consuming the contingency needed for submission.

### D-002 — Treat the Study as the persistent product unit

**Status:** Accepted

Shared artistic state belongs to a vendor-neutral, schema-versioned Study. A device session and a spatial anchor are not the Study.

**Consequence:** device handoff preserves artistic choices but requires local calibration verification.

### D-003 — Separate shared composition from device-local geometry

**Status:** Accepted

Reference-to-canonical-ground mapping transfers. Canonical-ground-to-world registration remains local to the exact instrument and tracking origin.

**Consequence:** re-registration can repair drift without destroying composition, and stale device geometry cannot masquerade as transferable truth.

### D-004 — Use Unity/OpenXR with isolated Quest integration

**Status:** Accepted, exact versions provisional

Target Unity 6.3 LTS, Unity OpenXR, Meta OpenXR extensions where required, and Android ARM64 IL2CPP. Lock exact patch and package versions only after a physical compatibility spike.

**Consequence:** domain and application layers contain no Unity or Meta types.

### D-005 — Use compositor passthrough for the environmental view

**Status:** Accepted

The Quest compositor supplies direct sight of the real environment.

**Consequence:** the baseline requests no raw scene-camera frame and makes no claim that passthrough pixels are available to shared processing.

### D-006 — Claude Glass processes the pinned reference

**Status:** Accepted by product owner

Claude Glass applies restrained tonal and detail transforms to a deliberately Frozen, Imported, or Demo reference. The environmental passthrough remains untreated.

**Reason:** a live full-field implementation would change permissions, privacy, latency, camera calibration, stereo reprojection, performance, and testing.

**Deferred:** live full-field Claude processing as a separate, explicitly reviewed capability.

### D-007 — Manual Set Ground is the reliable baseline

**Status:** Accepted

Use controller-tip corner or register-mark selection, entered dimensions, plane fitting, validation, confirmation, and manual correction. Automatic plane information may assist but may not be required.

**Consequence:** the capability is honestly described as Assisted during setup.

### D-008 — Controllers are the essential Quest input

**Status:** Accepted

Every essential and safety action must work with Quest controllers in left- and right-handed layouts.

**Deferred:** hand tracking, voice, gaze, Bluetooth remote, and phone control unless added as nonessential adapters after the baseline is reliable.

### D-009 — Make Clear View the highest-priority state

**Status:** Accepted

Clear View sets effective optical opacity to zero by the next rendered frame, removes nonessential UI, and remains latched until explicit restoration.

**Consequence:** tracking recovery, reconnect, Show Study, pulse, or Demo transitions cannot override it silently.

### D-010 — Keep visibility separate from registration

**Status:** Accepted

Veil, Show Study, pulse, and layer opacity affect presentation only. Ground, composition, landmarks, and device calibration remain intact at zero opacity.

### D-011 — Build Demo Mode from production commands

**Status:** Accepted

Demo Mode belongs to the application and calls the same use cases as ordinary work. It uses an immutable template, disposable working state, explicit preflight, and deterministic reset.

**Consequence:** a showcase-only scene or fake device state is not acceptable.

### D-012 — Use a local-first persistence model

**Status:** Accepted

Store schema-versioned Study JSON and reference assets in the application sandbox. Store DeviceCalibration separately. Use validated atomic replacement and a known-good recovery generation.

**Deferred:** accounts, cloud sync, live collaboration, and conflict resolution.

### D-013 — Make GPT optional and backend-mediated

**Status:** Accepted

The Atelier Guide is silent unless summoned, uses structured text state by default, passes through a policy validator, and has a deterministic labelled local fallback. An API key never ships in the Quest APK.

**Consequence:** network access is not required for the core demonstration. Image input requires separate future consent and review.

### D-014 — Limit the safety claim

**Status:** Accepted

The competition prototype is for stationary indoor use, at ground level, on a prepared flat surface. It does not claim scaffold, ladder, roadside, walking, or uncontrolled public-space use.

### D-015 — Do not generate art

**Status:** Accepted and non-negotiable

No feature may generate an image, composition, brushstroke, completed artwork, named-artist imitation, or prescriptive aesthetic decision. Sample references and mural cartoons are rights-cleared, artist-created inputs.

### D-016 — Require evidence-based capability language

**Status:** Accepted

Functional state and evidence state are separate. iPhone and glasses remain Planned in the prototype. Quest support is promoted per feature only after physical verification.

### D-017 — Keep one product and one demonstration narrative

**Status:** Accepted

All setup, capability, mural, optical, Veil, GPT, and direct-work moments tell one Study story. No separate technology demonstrations are presented as unrelated apps.

### D-018 — Do not select a repository licence without owner authority

**Status:** Accepted

Source and content remain unlicensed until the owner makes an explicit choice. Asset provenance must be tracked before external distribution.

## Assumptions

### A-001 — Repeated Quest 3 access

The team can connect, install to, test, and rehearse with the owner's physical Quest 3 throughout implementation.

**If false:** no physical support or competition-readiness claim can be made.

### A-002 — Prepared indoor ground

A stable, flat, dry, rectangular page/canvas and approximately 1.8 by 1.2 metre mural surface can be prepared with visible corner or register marks.

**If false:** revise the demo surface while retaining manual calibration; do not substitute simulated alignment.

### A-003 — Rights-cleared artistic inputs

The owner will provide or approve a reference and mural cartoon that may be bundled and shown in the submission video.

**If false:** use internally created geometric calibration material only until rights are resolved.

### A-004 — Sideloaded build is permitted

Competition rules allow a developer-mode Quest APK and do not require store publication.

**If false:** distribution scope and schedule require a separate review.

### A-005 — Pinned-reference Claude satisfies judging needs

The accepted competition demonstration does not require a live full-field transformed environmental view.

**Status:** Explicitly confirmed by the owner.

### A-006 — Ground-level stationary demo is acceptable

The mural story can be demonstrated safely without ladder, scaffold, walking, or public-space claims.

### A-007 — Optional network moment is allowed

One GPT-5.6 exchange may be attempted, but the demo remains complete with the clearly labelled local fallback.

### A-008 — The current workstation can be provisioned

Unity Hub/editor, Android modules, SDK, NDK, JDK, IL2CPP prerequisites, ADB/MQDH, and signing can be installed or made available.

**Current evidence:** not yet proven end to end at architecture approval.

### A-009 — Capture can be rehearsed

Quest recording or casting can capture the required POV at acceptable quality, with an external-camera fallback for physical context.

### A-010 — The prototype can target 72 FPS

The selected optical implementation and reference resolution can sustain at least 72 frames per second on the test Quest 3.

**If false:** reduce texture resolution, pass count, guide density, and UI overdraw before removing core interactions.

## Major risks and fallbacks

| ID | Risk | Primary fallback |
| --- | --- | --- |
| R-001 | Unity, package, Meta integration, and Quest OS incompatibility | Run Stage 0 smoke test first, then lock the verified version matrix. |
| R-002 | Raw-camera latency, field-of-view, permission, or stereo mismatch | Use compositor passthrough and pinned-reference Claude; raw camera is not a dependency. |
| R-003 | Anchor restoration or tracking drift | Hide stale overlays, retain shared composition, and run four-corner Quick Register. |
| R-004 | Surface detection is unreliable | Use controller-tip corners, entered dimensions, and manual correction. |
| R-005 | Hand or brush occlusion is limited | Use fine lines, low opacity, sparse fills, explicit limitation, and immediate Clear View. |
| R-006 | Transparent layers reduce readability or performance | Use one compatible raster compositor, sparse vector guides, capped reference resolution, and visible density policy. |
| R-007 | Fade logic alters or loses alignment | Keep visibility state separate and test zero-opacity persistence, reversal, pause, and scene changes. |
| R-008 | GPT or network fails | Use deterministic Local observational fallback with a visible label. |
| R-009 | Recording or casting fails | Rehearse both paths and retain an external-camera plus on-device recording fallback. |
| R-010 | Save is corrupt or Demo state leaks | Validate and atomically replace saves; use immutable template and idempotent reset. |
| R-011 | Workstation toolchain is missing or incomplete | Provision exact dependencies and prove a minimal APK before feature work. |
| R-012 | Controller loss blocks Clear View | Maintain a tested remaining-controller/system-safe path; suspend calibration and precise guidance. |
| R-013 | Physical mural calibration is fragile | Use fixed dry register marks, measured dimensions, preflight verification, and a rehearsed Quick Register. |
| R-014 | Capability UI overclaims future instruments | Separate functional and evidence states; label fixtures as examples and future devices as Planned. |
| R-015 | Rights or licence status blocks submission | Use owner-created or explicitly licensed assets and record provenance before bundling. |
| R-016 | Thermal degradation appears late | Profile early and run a 30-minute physical soak before acceptance. |

## Deferred features

- working iPhone application;
- working glasses adapter or named-model compatibility;
- cross-device transport, accounts, sync, and conflicts;
- live full-field Claude processing;
- automatic plane discovery as a required path;
- production depth occlusion;
- shared spatial anchors and collaboration;
- essential hand, voice, gaze, phone, or remote input;
- live GPT vision;
- cloud image analysis by default;
- arbitrary mural-authoring or composition-generation tools;
- general-purpose file import if it jeopardises Demo Mode;
- store release.

Deferred does not mean silently omitted. The capability and roadmap documents explain the boundary.

## Non-blocking decisions still to make

These can be resolved during implementation without reopening Option A:

- exact verified Unity and package versions;
- exact Quest OS and runtime test matrix;
- reference texture ceiling after profiling;
- controller button mapping after physical ergonomic testing;
- precise mural surface dimensions if the prepared wall differs;
- owner-provided reference and mural artwork;
- repository software licence and asset licensing policy;
- backend hosting choice for the optional GPT exchange;
- competition video duration and required deliverable format.

## Change control

A proposed scope change must answer:

1. Which accepted decision changes?
2. Which core acceptance gate benefits?
3. What new permissions, data flows, hardware, signing, or distribution work appears?
4. What Quest test and rehearsal time is displaced?
5. What honest fallback remains?
6. Can the last working demo still be preserved?

An attractive future adapter is not sufficient reason to weaken the physical Quest path.

