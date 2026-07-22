# Roadmap

## Roadmap principle

Groundglass Atelier advances by preserving one working artistic path, not by accumulating nominal platforms.

The critical path is:

> Physical Quest foundation → reliable ground → optical modes → Veil → persistent Study → mural → capability truth → optional guide → submission rehearsal.

Each stage ends in a runnable build, updated tests, known limitations, and a preserved Demo path.

## Current position

As verified on 2026-07-21:

- Option A, Quest-first, is accepted;
- pinned-reference Claude is accepted;
- the product and technical boundaries are documented;
- the Quest runtime, manual registration, optical layers, Veil, Demo Mode, persistence boundaries, and guide service are implemented in source;
- 27 of 27 pure C# tests, 10 of 10 guide-policy tests, and 48 of 48 Unity EditMode tests passed for accepted build `0.1.2`;
- Unity 6000.3.17f1 produced debug-signed ARM64 IL2CPP Quest APK `0.1.2` using Android SDK target 36 and minimum SDK 32;
- that APK installed and launched on the owner's Meta Quest 3; compositor passthrough, A-button safety entry, B-button Clear View, and A-button restore were directly observed;
- this is a limited smoke result, not physical acceptance of registration, lifecycle recovery, controller ergonomics, 72 Hz performance, thermals, recording, or casting;
- `0.1.3` passed 51 of 51 Unity EditMode tests and a limited Quest smoke route through guided Set Ground entry, one stable corner, undo, cancel, explicit restore, and title-fit correction; full A1 capture and accuracy gates remain pending.

This file is evidence-oriented. Update the status table only from test records.

| Stage | Initial status |
| --- | --- |
| Product and architecture | Implemented in source: approved baseline and repository documentation |
| Stage 0 toolchain/physical spike | Toolchain/build verified; limited Quest install, launch, passthrough, A/B input, Clear/restore smoke observed; lifecycle, capture, and performance gates pending |
| Functional Quest stages | Implemented in source and covered by passing `0.1.2` EditMode tests; feature-specific physical acceptance pending |
| iPhone and glasses adapters | Deferred |

## Stage 0 — Toolchain and physical spike

### Goal

Turn the current unverified workstation into a reproducible Quest development path before feature breadth.

### Deliver

- Unity Hub and exact Unity 6.3 LTS patch;
- Android Build Support, SDK, NDK, JDK, and IL2CPP prerequisites;
- locked OpenXR, Meta OpenXR, AR Foundation, Input System, and supporting packages;
- ADB and/or MQDH connection to the owner's development-mode Quest 3;
- signed ARM64 IL2CPP smoke-test APK;
- compositor passthrough;
- controller input;
- immediate Clear View;
- representative transparent overlay;
- initial 72 Hz performance measurement;
- on-device recording or casting rehearsal;
- version and permission manifest.

### Exit gate

The smoke build installs, launches, shows passthrough, receives controller input, clears overlays, survives pause/resume, sustains the representative frame budget, and can be captured through a rehearsed route.

If this gate fails, resolve or revise the primary platform before building feature systems.

## Stage 1 — Product and architecture

### Goal

Create a compilable repository foundation that preserves the accepted product intent.

### Deliver

- documentation set;
- vendor-neutral Study schema and fixtures;
- domain and application assemblies;
- View Source, reference source, persistence, capability, clock, and guide ports;
- Quest adapter boundary;
- capability and evidence model;
- decision register and known-limitations format;
- initial EditMode tests;
- no empty iPhone or glasses projects.

### Exit gate

Shared code compiles without Meta dependencies, schema fixtures validate, tests distinguish shared Study from DeviceCalibration, and the repository contains no unsupported platform claim.

## Stage 2 — Quest foundation

### Goal

Establish the safe, quiet ordinary working view.

### Deliver

- passthrough scene;
- QuestOpenXRViewSource;
- controller command mapping with left/right-handed layouts;
- minimal status and tools access;
- material-memory palette and typography;
- Clear View from every current state;
- reduced-motion baseline;
- immutable Demo template and idempotent Reset;
- source and capability labels.

### Exit gate

Physical Quest boots into a clear view, Clear View affects the next frame, Demo Reset passes repeated cycles, and representative UI remains readable at 72 Hz.

## Stage 3 — Set Ground and registration

### Goal

Reliably relate a pinned reference to a real rectangular surface.

### Deliver

- ground type and dimensions;
- controller-tip four-corner collection;
- sample confidence, plane fit, validation, and correction;
- visible confirmed boundary;
- canonical ground coordinates;
- reference crop, translation, scale, rotation, mirror, landmarks, and optional perspective correction;
- separate DeviceCalibration;
- Quick Register and Re-register;
- physical page, canvas, and prepared-wall tests.

### Exit gate

The manual route works with optional surface data disabled, invalid corners are rejected, physical registration meets the provisional tolerance, and re-registration preserves shared composition.

## Stage 4 — Historical optical modes

### Goal

Make Lucida, Obscura, and Claude recognisably distinct, independent, combinable, and restrained.

### Deliver

- Lucida pinned reference and optional contour emphasis;
- Obscura frame, horizon, axis, divisions, grid, and optional user-set guides;
- pinned-reference Claude detail, tone, value, monochrome, warm/cool, mirror, and frame controls;
- independent state, order, lock, reset, and opacity;
- shared raster path where practical;
- sparse vector guide path;
- readability and alpha budget;
- explicit source label.

### Exit gate

All three modes work separately on physical Quest, combinations remain readable and performant, Claude never affects passthrough or invents content, and hand/surface visibility is acceptable.

## Stage 5 — Veil

### Goal

Make disappearance the central, dependable interaction.

### Deliver

- per-layer opacity;
- preset and custom duration;
- begin, pause, resume, reverse, and rate change;
- Show Study hold, release, double action, and pulse;
- Clear View priority and latch;
- registration persistence at zero opacity;
- monotonic-clock state machine;
- controller ergonomics and restrained haptic confirmation.

### Exit gate

The complete state matrix passes automated and physical tests, Clear View meets next-frame acceptance, no fade moves the registration, and Show Study restores exactly the remembered visible state.

## Stage 6 — Study persistence

### Goal

Make the Study survive sessions without presenting stale geometry as truth.

### Deliver

- schema-versioned local JSON;
- checksum-addressed references;
- atomic save and recovery generation;
- migration fixtures;
- separate DeviceCalibration store;
- save, open, delete, and stale-calibration UX;
- **Study restored. Register the ground for this instrument.**

### Exit gate

Interruption and corruption tests pass, unsupported schemas are preserved, a Study opens without calibration, precise overlays remain hidden until verification, and Demo Reset cannot alter ordinary Studies.

## Stage 7 — Mural workflow

### Goal

Prove that one composition can remain legible from whole wall to local working section.

### Deliver

- owner-created mural cartoon;
- physical dimensions and prepared register marks;
- 3 by 2 sections;
- whole overview and local section;
- optional neighbouring edges;
- baseline, plumb line, transfer points, and register marks;
- saved observation mark and Return to Mark;
- safe Clear View reposition flow.

### Exit gate

Whole/local mapping round-trips, B2 and neighbours register on the prepared wall, Return to Mark guidance is factual and self-removing, and the artist can reposition only through the rehearsed Clear View flow.

## Stage 8 — Capability UX

### Goal

Show one continuous product without implying that future instruments are implemented.

### Deliver

- Choose Instrument;
- feature-level Full, Assisted, Reference only, and Unavailable states;
- separate Planned, Implemented, Device tested, and Demo accepted evidence;
- explanatory limited controls;
- deterministic demonstration profiles;
- connection, permission, and tracking re-resolution;
- Direct work option.

### Exit gate

Every limited control gives a reason and next action, Quest claims match physical evidence, iPhone and glasses remain clearly Planned, and fixtures cannot be mistaken for connected hardware.

## Stage 9 — Atelier Guide

### Goal

Add one meaningful, optional observational exchange without making AI central.

### Deliver

- deterministic LocalAtelierGuide;
- silent-by-default invocation;
- structured textual context;
- policy validator;
- minimal backend for GPT-5.6 with no client secret;
- consent and source label;
- timeout, cancellation, invalid-output, and offline fallback;
- one rehearsed question.

### Exit gate

The local fallback works without network, online output passes policy and privacy review, the APK contains no API key, no camera image is sent, and failure never blocks the demo.

The submission may ship with only the local fallback enabled if backend readiness or policy verification is incomplete; the video and capability copy must then be updated honestly.

## Stage 10 — Submission polish

### Goal

Freeze a reliable, truthful physical build and record it.

### Deliver

- complete physical acceptance suite;
- 30-minute thermal and performance soak;
- accessibility and reduced-motion review;
- final privacy, permission, secret, and deletion review;
- clean-install instructions;
- signed APK and checksum;
- exact build and runtime matrix;
- Demo preflight and fallback card;
- recording/casting and external-camera fallback;
- three consecutive cold-start rehearsals;
- final video, captions, credits, and asset provenance;
- source, test report, and known limitations.

### Exit gate

Every Definition of Done item is supported by evidence, all stop-ship/high defects are resolved or the affected claim is removed, and the recorded video matches the accepted build.

## Competition critical gates

Work does not advance past these gates by documentation alone:

1. **Physical foundation:** minimal APK, passthrough, controllers, Clear View, capture, 72 Hz.
2. **Spatial truth:** prepared grounds meet registration tolerance and stale tracking hides overlays.
3. **Pedagogical core:** Veil reaches zero smoothly and Show Study restores without drift.
4. **Mural legibility:** whole-to-section relationship works on the real prepared wall.
5. **Failure readiness:** offline guide, Quick Register, reset, and recording fallbacks work.
6. **Submission readiness:** clean install, soak, privacy review, three rehearsals, truthful video.

If schedule or reliability deteriorates, remove nonessential polish in reverse priority:

- optional hand tracking;
- automatic surface suggestions;
- live network GPT moment;
- extra Claude presets;
- advanced contour controls;
- general import breadth.

Do not cut Clear View, manual Set Ground, core modes, Veil, Show Study, saved Study, Demo Reset, honest capability copy, or physical testing.

## Option B reconsideration gate

A limited iPhone companion may be authorised only after:

- the Quest Definition of Done is already satisfied;
- three consecutive complete Quest rehearsals pass;
- the video path is locked;
- unresolved stop-ship and high defects are zero;
- the owner accepts new iOS signing, ARKit, storage, transport, privacy, and rehearsal scope;
- a narrow companion use case and conflict policy are agreed;
- enough contingency remains to avoid changing the Quest build.

The first companion scope should be preparation and review:

- import/capture reference;
- crop and horizon;
- review whole mural/current section;
- save shared Study revision;
- require Quest re-verification of local calibration.

It should not reproduce the Quest experience.

## Future instrument adapter gate

A glasses or other adapter begins with evidence, not a device-name promise:

1. obtain the exact hardware and developer access;
2. inspect camera, display, tracking, calibration, latency, permissions, input, and companion requirements;
3. classify each feature;
4. build a View Source adapter;
5. run wearer-eye parallax and latency tests;
6. establish a safe manual registration route;
7. physically test every claimed feature;
8. publish limitations by model and runtime.

Display mirroring alone never qualifies as full wearer-eye support.

## Complete product horizon

After the competition baseline, possible coherent extensions are:

- iPhone preparation, checking, and secure Study transfer;
- physically tested glasses instruments;
- cross-device revisions and conflict handling;
- capability-dependent live view sources;
- stronger anchor verification;
- broader prepared grounds;
- optional, consented visual observations;
- accessibility input adapters;
- user-controlled export and backup.

The complete vision still excludes image generation, automatic painting, style imitation, and artwork completion.

## Release package

The primary distribution target is:

- signed Android ARM64 IL2CPP APK;
- cryptographic checksum;
- source commit identifier;
- Unity, package, Android, and Quest runtime matrix;
- permission manifest;
- clean-install, update, uninstall, and Demo reset instructions;
- test report and known limitations;
- privacy and data-flow summary;
- asset provenance and credits;
- submission video and captions.

Store publication, iPhone distribution, glasses packages, and cloud accounts are outside the competition baseline.

## Success condition

The roadmap is complete for the competition when the artist can set a real ground, pin a chosen view, use three restrained historical optical aids, lift the Veil completely, briefly Show Study without losing alignment, recover a mural section, and return to independent work—reliably, truthfully, and on the physical Quest 3.
