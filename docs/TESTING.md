# Testing

## Test philosophy

Groundglass Atelier is accepted through evidence on the physical Quest 3, not architecture intent, editor simulation, or API availability.

Testing protects five things:

1. the artist can always recover direct sight;
2. a pinned Study remains registered while assistance disappears;
3. capability language matches the real implementation;
4. Demo Mode is deterministic under ordinary failures;
5. the product never generates art or moves camera imagery without consent.

Automated tests support fast iteration. They do not replace physical registration, comfort, tracking, performance, casting, or safety tests.

## Evidence levels

| Level | Required evidence |
| --- | --- |
| Planned | Approved design and acceptance criteria |
| Implemented | Source path plus relevant automated tests |
| Device tested | Named physical Quest, build checksum, runtime version, result log |
| Demo accepted | Full sequence, cold start, reset, capture path, and three consecutive passes |

The capability screen and release notes use these levels.

## Environments

### Pure domain tests

Run without Unity or device dependencies. Cover deterministic data, transforms, state machines, migrations, capabilities, and policy.

### Unity EditMode

Cover Unity serialization boundaries, adapter conversion helpers, shader parameter policy, and asset validation without claiming headset behaviour.

### Unity PlayMode

Cover scene wiring, presentation commands, simulated tracking changes, input mapping, Demo flow, renderer visibility, persistence integration, and error presentation.

### Physical Quest 3

Required for passthrough, controller ergonomics, tracking, manual surface registration, visual alignment, stereo comfort, performance, thermal behaviour, pause/resume, casting, recording, and every feature promoted to Device tested.

### Optional backend

Test the local guide without network. Test the GPT path against the deployed backend separately, including authentication, timeout, invalid output, rate limit, cancellation, and fallback label.

## Stage 0 workstation gate

At architecture approval the machine had not proven the complete Quest build path. Before feature work is considered runnable, record:

- operating system and hardware;
- Unity Hub and exact Unity editor version;
- Android Build Support;
- Android SDK, NDK, and JDK versions and paths;
- IL2CPP prerequisites;
- Unity OpenXR, Meta OpenXR, AR Foundation, Input System, and other package versions;
- ADB and/or MQDH version;
- Quest developer mode and USB authorization;
- Quest model, OS/runtime, refresh rate, and boundary state;
- Android application identifier, ARM64 IL2CPP settings, minimum/target API levels;
- signing method for development and release;
- APK install, launch, uninstall, and log retrieval;
- recording and casting path.

Stage 0 passes only when a minimal signed APK:

1. installs on the physical Quest 3;
2. launches into untreated passthrough;
3. receives the baseline controller action;
4. invokes Clear View;
5. survives pause and resume;
6. can be captured through at least one rehearsed path;
7. renders a representative transparent overlay at the target refresh.

Do not promote the project to “Quest supported” before this gate.

## Domain and EditMode suite

### Study

- create valid Study envelope;
- serialize and deserialize without semantic change;
- preserve stable identifiers and monotonic revision;
- validate required fields and enums;
- reject malformed dimensions, transforms, and asset hashes;
- migrate every supported older schema fixture;
- reject unknown newer schemas without overwriting;
- preserve unknown-safe extension data only where schema policy allows;
- distinguish Frozen, Imported, and Demo source labels;
- ensure Frozen source never changes without an explicit command.

### Shared versus local state

- shared Study serialization excludes world pose, head pose, and anchor identifiers;
- DeviceCalibration requires Study, device, adapter, and tracking-origin identity;
- foreign or stale calibration never becomes active automatically;
- re-registration changes only canonical-ground-to-world mapping;
- a device handoff preserves reference-to-ground composition.

### Transform and registration

- reference corners map to expected canonical ground points;
- translation, rotation, scale, crop, mirror, and perspective compose in the documented order;
- left/right-handed and Unity/OpenXR adapter conversions occur once;
- reversed winding, self-intersection, excessive non-planarity, and impossible dimensions fail;
- four-corner plane fit is stable under representative sample noise;
- mural whole-to-section and section-to-whole mapping round-trip;
- neighbour edges, baseline, plumb line, and register marks remain in canonical coordinates.

### Optical layer policy

- Lucida, Obscura, and Claude settings remain independent;
- each guide can be hidden separately;
- density/opacity budget is deterministic and explained;
- Claude accepts only pinned-reference input in the baseline;
- value quantization supports 3, 5, and 7 groups;
- no mode mutates the source asset;
- reset returns documented conservative defaults.

### Veil

- immediate and every nominated duration;
- monotonic progress under variable frame intervals;
- pause and resume;
- reverse from every point without a jump;
- speed and duration change from current interpolated opacity;
- independent layer fades;
- hold Show Study, release, double action, and pulse;
- nested or rapid inputs obey priority;
- Clear View cancels effective visibility by the next state evaluation;
- Clear View remains latched through pulse, tracking recovery, and reconnect;
- zero opacity preserves ground and composition;
- scene unload, application pause, and Reset cancel timers deterministically.

### Capabilities

- Full, Assisted, Reference only, and Unavailable resolve from feature requirements;
- Planned, Implemented, Device tested, and Demo accepted remain independent evidence;
- permission and tracking changes re-resolve;
- reason, missing capability, fallback, and alternative are never empty for a limited control;
- future instrument fixtures stay visibly Planned;
- raw-camera absence does not disable compositor passthrough or pinned-reference Claude;
- GPT outage resolves to labelled local fallback.

### Persistence

- atomic replacement leaves either the previous or new valid Study after an interrupted save;
- known-good recovery loads after deliberate primary corruption;
- asset checksum mismatch is reported;
- missing reference is not silently replaced;
- DeviceCalibration store cannot overwrite the shared Study;
- Demo working copy cannot overwrite the immutable template or ordinary Studies;
- Delete Study, Delete Reference, and Delete Calibration affect only confirmed targets.

### Atelier Guide policy

- silent unless summoned or explicitly enabled;
- accepts structured text context only in the baseline;
- rejects prescriptive colour, style, composition, brushstroke, and completion language;
- rejects named-artist imitation;
- rejects image-generation actions;
- rejects claims of seeing a camera image;
- rejects responses outside length and structure limits;
- timeout, invalid response, auth failure, rate limit, and cancellation use the local fallback;
- source label matches the actual response provider.

### Demo

- Reset is idempotent;
- every step calls a product command;
- Next and Previous reach defined states;
- reset cancels fades, pulses, holds, guide calls, edit handles, and transient UI;
- validated calibration may be preserved; stale calibration may not;
- optional network failure never blocks the sequence;
- sequence version and expected assets are stable.

## PlayMode suite

### Boot and basic view

- cold boot enters untreated passthrough-safe state;
- missing Study does not produce an opaque error surface;
- Clear View input works before any Study is open;
- source and tracking status remain readable over light and dark backgrounds;
- reduced-motion setting avoids spatial flourish.

### Artist flow

- Choose Instrument to Study to Pin View to Set Ground to Register;
- enable each optical mode separately;
- combine modes within readability policy;
- change and fade opacity;
- complete Veil and restore with Show Study;
- enter and leave mural overview and local section;
- save, close, reopen, and verify;
- re-register without moving the composition.

### Failure injection

- tracking invalid and low confidence;
- controller disconnect during Set Ground and while working;
- application pause, sleep, resume, and tracking-origin change;
- reference missing or corrupt;
- storage write interruption or full-storage error;
- permission denial;
- optional backend offline, slow, invalid, and cancelled;
- anchor not found;
- reset during fade, pulse, registration, save, and guide request.

Expected result is a safe, factual state with preserved Study, not an unexplained generic error.

### UI and accessibility

- left- and right-handed controller layouts provide all essential actions;
- Clear View is not hidden behind a modal;
- control targets remain usable with gloves through controllers;
- text is readable over representative passthrough luminance;
- status does not rely on colour alone;
- reduced motion preserves timing and safety;
- source, capability, and fallback labels are announced or exposed through the available accessibility path;
- panels withdraw without removing essential state.

## Physical Quest test matrix

Run on the exact competition headset.

### Install and lifecycle

- clean install;
- upgrade from the previous accepted build;
- cold start;
- application pause and resume;
- headset sleep and wake;
- recenter or tracking-origin change;
- low battery warning;
- controller sleep, disconnect, and reconnect;
- uninstall and confirm sandbox cleanup behaviour.

### Passthrough and safety

- ordinary light and dark regions in the prepared room;
- Clear View from every mode, modal, fade, pulse, registration, and mural state;
- system boundary remains visible and operative;
- tracking loss removes precise overlays;
- tracking recovery does not automatically restore them;
- moving position occurs only in Clear View;
- artist can see hand, brush, physical surface, people, and tools at baseline opacities.

### Set Ground

Test at least:

- page or sketchbook;
- medium canvas or board;
- prepared mural wall/panel.

For each:

- collect corners in normal and deliberately wrong order;
- reject a folded/non-planar arrangement;
- enter dimensions and confirm units;
- test dry marks under expected lighting;
- cancel and restart;
- correct one corner;
- re-register after the surface moves;
- verify manual route with all optional plane data disabled.

### Registration and viewpoint

- view from the saved mark;
- translate head left, right, forward, back, up, and down;
- rotate head through the intended working range;
- inspect all four physical register marks;
- fade to zero and restore;
- sleep/resume and verify before restore;
- shift the ground and confirm stale alignment hides;
- Return to Mark from controlled offsets;
- mural overview to local section and back.

### Optical modes

- Lucida at conservative and high opacity;
- crop, mirror, scale, position, rotation, landmark, and optional contour;
- Obscura with every guide individually hidden;
- Claude 3, 5, and 7 values, monochrome, restrained warm/cool, mirror, and frame;
- confirm Claude changes only the pinned reference;
- representative two- and three-layer combinations;
- inspect stereo comfort, shimmer, text legibility, and overdraw.

### Veil and input

- every preset duration;
- pause and reverse;
- rate change;
- per-layer fade;
- rapid Clear View during each state;
- hold and release Show Study;
- double action and pulse;
- left- and right-handed mappings;
- controller loss during a hold;
- verify one restrained haptic event on registration lock.

### Persistence and recovery

- save/reopen valid Study;
- open without a local calibration;
- open with stale calibration;
- reference checksum failure;
- application termination during save where safely injectable;
- Delete Study and local assets;
- ordinary Study remains intact after Demo Reset.

### Mural

- full 3 by 2 cartoon;
- each section selection;
- B2 local working scale;
- neighbours on and off;
- baseline, plumb line, and register marks;
- Clear View before position change;
- Return to Mark;
- re-registration after deliberate wall-calibration disturbance.

### Recording and thermal

- on-device recording;
- casting if used;
- external-camera fallback;
- capture readability of low-opacity layers;
- microphone/privacy indicators if audio is enabled;
- 30-minute representative workload;
- record CPU/GPU frame timing, memory, thermals, battery, dropped frames, and visible degradation.

## Quantitative acceptance gates

These are competition targets. If physical testing shows a target is inappropriate, revise it explicitly before claiming acceptance; do not silently relax it in code.

### Clear View

- requested Clear View state affects the next rendered frame;
- effective overlay opacity is exactly zero;
- nonessential application UI is absent;
- state stays latched through tracking recovery, pulse, and reconnect;
- 100 consecutive invocations from randomized product states pass.

### Registration

- all four validation marks remain within 1 percent of the ground diagonal at the saved stationary viewpoint;
- page/canvas error may not exceed 10 millimetres at a validation mark;
- mural error may not exceed 25 millimetres at a validation mark;
- after a two-minute stationary working head-motion sequence, no validation point exceeds 2 percent of the ground diagonal;
- zero-opacity fade and Show Study restore do not change measured correspondence;
- failed confidence or moved surface hides precise guidance rather than exceeding the limit silently.

These thresholds apply to the prepared competition surfaces, not arbitrary environments.

### Veil

- opacity is monotonic in the chosen direction except after an explicit reverse;
- no single-frame opacity discontinuity exceeds the value implied by the current rate, allowing only immediate Clear View;
- final opacity reaches the target within one rendered frame of the monotonic duration;
- registration matrices and canonical landmarks are bitwise or tolerance-equivalent before and after the visibility sequence.

### Performance

- application requests and sustains the verified 72 Hz mode;
- after warmup, 95th-percentile CPU and GPU application frame times are each no greater than 13.89 milliseconds during the representative demo sequence;
- no sustained interval longer than two seconds runs below target due to application work;
- no repeated garbage-collection hitch appears in the Veil or Show Study path;
- a 30-minute soak finishes without thermal warning, crash, progressive alignment failure, or unusable frame degradation.

Record compositor and runtime measurements rather than judging only from the cast video.

### Persistence

- every supported schema fixture round-trips;
- simulated interruption yields either the previous or new valid save, never a half document;
- a missing or stale calibration never produces an active precise overlay;
- Demo Reset changes no ordinary Study.

### Offline operation

- all core optical, ground, Veil, mural, persistence, capability, and Demo operations work with network disabled;
- Ask Guide returns a labelled local observation within the UI timeout budget;
- no infinite loading or retry blocks Clear View.

### Demo

- Reset passes 25 consecutive idempotence cycles;
- a full clean-install run passes;
- forced tracking-loss, Quick Register, and forced-offline rehearsals pass;
- three consecutive full cold-start recorded rehearsals pass without undocumented operator repair.

## Safety and privacy tests

- inspect final Android manifest and explain every permission;
- search build output and logs for API keys and tokens;
- verify baseline takes no raw camera-frame path;
- inspect optional guide payload and confirm only allowlisted text fields;
- verify consent, cancellation, timeout, and fallback label;
- verify logs contain no image, Study title, note, calibration matrix, or pose trace;
- verify recording/casting indicators;
- test deletion of Study, reference, and calibration;
- test boundary visibility and Clear View around the prepared movement path;
- confirm no demo language encourages ladder, scaffold, traffic, or walking use.

## Regression gates by stage

| Stage | Required regression |
| --- | --- |
| Quest foundation | boot, passthrough, controllers, Clear View, reset, frame budget |
| Ground and registration | all prior plus three physical ground sizes and drift recovery |
| Optical modes | all prior plus distinct modes, combinations, hand/surface visibility |
| Veil | all prior plus complete state matrix and next-frame Clear View |
| Persistence | all prior plus interruption, migration, stale calibration |
| Mural | all prior plus whole/local mapping and safe reposition |
| Capability UX | all prior plus accurate claims and explanatory limited controls |
| Guide | all prior plus offline, invalid response, consent, and secret scan |
| Submission | complete suite, soak, clean install, capture, three rehearsals |

No stage may delete or bypass the last accepted Clear View and Demo path.

## Defect severity

- **Stop ship:** Clear View failure, invalid overlay shown as precise, data loss/corruption, secret exposure, camera upload without consent, crash in the required demo path, generated-art behaviour.
- **High:** registration outside accepted tolerance without warning, repeatable fade jump, unusable frame degradation, failed Demo Reset, capability overclaim, recording path failure without fallback.
- **Medium:** nonessential mode setting defect, confusing but recoverable copy, optional guide problem with working fallback.
- **Low:** cosmetic issue that does not affect legibility, restraint, accessibility, or truthfulness.

Stop-ship and high defects must be resolved or the affected claim/step removed and documented before submission.

## Test record

Every physical acceptance record includes:

- date and operator;
- source commit and clean/dirty status;
- build number and APK checksum;
- Quest model and device identifier alias;
- Quest OS/runtime and refresh rate;
- Unity and package version manifest;
- surface type and dimensions;
- reference asset checksum;
- scenario and sequence version;
- start/end time and thermal duration;
- result, measurements, screenshots/video evidence;
- fallback used;
- known limitation or linked defect.

### 2026-07-21 — Quest 3 development smoke

- Build: `0.1.3`, version code 4, debug signed, Android 14 Quest runtime.
- Automated result: 51/51 Unity EditMode tests and 10/10 Guide policy tests passed.
- Device: owner's Meta Quest 3; display service reported a 72.00001 Hz render frame rate during the session.
- Observed: install, launch, compositor passthrough, safety acknowledgement, Tools menu, explicit Set My Ground entry, visible controller probe, stable top-left sample, captured marker, X undo, Menu cancel, explicit trigger restore, and corrected panel-title fit.
- Not accepted: complete four-corner A1 solve/review, registration accuracy or drift, sleep/recenter/reconnect, CPU/GPU frame timing, thermal soak, recording/casting, or rights-cleared artist reference.
- Packaging note: the visually accepted development APK is validly v2 signed but contains incremental-build padding. Clean player-cache builds are now enforced for subsequent artifacts; do not promote this APK as a release candidate.

### 2026-07-21 — Quest 3 `0.1.4` baseline smoke

- Build: `0.1.4`, version code 5, debug signed, ARM64 IL2CPP, target SDK 36.
- APK: 98,241,520 bytes; SHA-256 `D6595440F1D78365DF75AEEA89AEFF199C932F7E5D7FD7D08241E7F642C1DB28`; APK Signature Scheme v2 verified.
- Automated result: 53/53 Unity EditMode tests and 10/10 Guide policy tests passed; no C# compiler errors or warnings. Three optional OpenXR recommendations remain.
- Reference import: Bailey Zindel/Unsplash Study loaded upright; Unity imported it as sRGB, mipmapped, non-readable, with a 2048-pixel texture ceiling.
- Device: owner's Meta Quest 3; OpenXR reached focused state and display service reported an active 72.00001 Hz render frame rate.
- Operator-observed route: compositor passthrough, safety acknowledgement, Direct View, Tools, A2 portrait label, Camera Lucida selection, upright Zindel Study, A2 Set Ground entry, visible red probe, Menu cancellation, and explicit left-trigger restore without restart.
- Packaging result: clean-cache build removed the `0.1.3` incremental APK padding.
- Not accepted: complete four-corner A2 solve/review, physical accuracy or drift, editable Study move/scale/rotate/fix, Veil and Show Study device behaviour, sleep/recenter/reconnect, CPU/GPU frame timing, thermal soak, recording/casting, or ten-minute drawing session.

### 2026-07-21 — MVP foundation verification

- Scope: engine-independent four-state session model and aspect-preserving editable Study-placement model; no runtime presentation or controller wiring.
- Automated result: 64/64 Unity EditMode tests passed, including 5/5 session tests and 6/6 placement tests; zero skipped or failed.
- Compilation: zero C# compiler errors or warnings in the EditMode and Quest build logs.
- Source/service result: source validation and 10/10 Atelier Guide policy tests passed.
- APK: `0.1.4`, version code 5, ARM64 IL2CPP, min SDK 32, target SDK 36, 98,293,516 bytes; SHA-256 `DFEF013555CA5EBC7B4660377134C78C1051C32A43909A0B1ABC51F63BDA12A0`.
- Signing: valid APK Signature Scheme v2 debug signature; Android Debug signer.
- Device status: not installed or smoked. The behavioral change remains model-only until presentation and controller integration.

## Final acceptance checklist

- Stage 0 toolchain and device path proven.
- Exact version matrix frozen.
- Signed clean-install APK launched.
- Minimum feature set passed on physical Quest.
- Registration targets met on page/canvas and prepared mural.
- Clear View and tracking-loss gates passed.
- 72 Hz and 30-minute soak passed.
- Offline core and local guide fallback passed.
- Save, restore, migration, deletion, and stale-calibration gates passed.
- Permission, secret, log, and data-flow review passed.
- Recording/casting and external fallback rehearsed.
- Asset provenance and licensing recorded.
- Capability screen matches test evidence.
- Three consecutive cold-start Demo rehearsals passed.
- Video claims match the accepted build.
