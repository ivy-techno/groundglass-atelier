# Architecture

## Architecture goal

The smallest coherent competition architecture is a Quest-first application with a device-neutral Study and application core, one Quest OpenXR adapter, local persistence, deterministic Demo Mode, and an optional network boundary for GPT-5.6.

The architecture optimises for:

- stable compositor passthrough;
- predictable manual ground registration;
- optical layers that cannot corrupt alignment;
- deterministic Veil and Clear View behaviour;
- physical Quest testing and recording;
- explicit separation of artistic state from device geometry;
- future instruments without pretending they already exist.

It does not optimise for universal device support, raw-camera experimentation, cloud sync, or automatic surface detection.

## System context

    Artist
      |
      v
    Quest presentation and input
      |
      v
    Application commands and policies
      |
      +--> Study domain
      +--> registration and mural mapping
      +--> layer and Veil state
      +--> capability resolution
      +--> guide policy
      |
      +--> Quest OpenXR adapter
      +--> local persistence adapter
      +--> reference asset adapter
      +--> optional Atelier Guide service

Compositor passthrough supplies the physical environmental view. The application overlays registered geometry and a processed pinned-reference texture. It does not acquire or transform the live passthrough field for the competition baseline.

## Dependency boundaries

The intended dependency direction is:

    Domain <- Application <- Presentation
       ^           ^
       |           |
      Ports <--- Adapters

Rules:

- **Domain** contains plain data and deterministic logic. It references no Unity, OpenXR, Meta, Android, networking, or filesystem types.
- **Application** contains use cases, commands, state coordination, and policies. It depends on Domain and abstract ports.
- **Ports** define View Source, reference source, persistence, time, capability, input, and guide contracts.
- **Adapters** translate Unity, OpenXR, Meta, Android, storage, and network behaviour to those ports.
- **Presentation** renders and maps user input to application commands. It does not own Study truth.
- **Demo** invokes the same application commands as ordinary use.

Unity assembly definitions should enforce these directions. Meta-specific calls belong only below Adapters/Quest.

## Domain model

The serialized Study is vendor-neutral and schema-versioned.

### StudyEnvelope

- schema version;
- Study identifier;
- monotonic revision;
- created and modified timestamps;
- Study document;
- optional migration provenance.

### StudyDocument

- title and notes;
- ReferenceDefinition;
- GroundDefinition;
- CompositionRegistration;
- OpticalLayerState collection;
- VeilPreferences;
- MuralPlan;
- artist landmarks and annotations;
- observational guide history;
- display and accessibility preferences that meaningfully belong to the Study.

### ReferenceDefinition

- asset identifier and content checksum;
- source kind: Frozen, Imported, or Demo;
- rights/provenance identifier for bundled assets;
- pixel dimensions and orientation;
- crop;
- horizon;
- mirror;
- available camera angle, field-of-view, compass, or location metadata;
- explicit immutable-until-replaced rule for Frozen sources.

The baseline does not serialize live camera frames.

### GroundDefinition

- type: page, board, canvas, wall, sign, mural, or other flat rectangle;
- physical width and height in a declared unit;
- canonical two-dimensional coordinates;
- optional named register marks;
- validation metadata.

GroundDefinition describes the artistic surface. It is not a Quest world pose.

### CompositionRegistration

- reference crop to canonical-ground mapping;
- translation, scale, rotation, mirror, and perspective terms;
- horizon relation;
- artist-created landmark correspondences;
- last shared edit revision.

### OpticalLayerState

For Lucida, Obscura, and Claude:

- enabled and visible preference;
- remembered visible opacity;
- effective opacity is runtime state and is not treated as registration truth;
- order;
- lock;
- mode-specific settings;
- nominated fade;
- reset defaults.

### MuralPlan

- artist-provided cartoon asset;
- full physical dimensions;
- grid or named sections;
- current section;
- neighbouring-edge preference;
- baseline, plumb line, transfer point, and register-mark definitions.

### DeviceCalibration

Device calibration is stored outside the shared Study:

- Study identifier;
- device and adapter identity;
- tracking-origin identity;
- canonical-ground-to-world transform;
- measured world-space corners;
- local anchor identifiers;
- saved local viewpoint;
- projection/display offsets if required;
- confidence and verification state;
- created, last seen, and last verified timestamps;
- runtime and version fingerprint.

The application may retain stale calibration for reconnection, but never renders a precise overlay from it until verified.

## Coordinate spaces and transform ownership

The central transform chain is:

    Reference UV
      -> canonical ground coordinates
      -> tracked device world
      -> current eye projections

Ownership:

| Transform | Ownership | Transfer behaviour |
| --- | --- | --- |
| Reference UV to canonical ground | Shared Study | Transfers |
| Canonical ground to tracked world | Device calibration | Never assumed transferable |
| Tracked world to head/eye view | Runtime View Source | Never persisted as Study truth |

This separation allows Veil to hide a layer without changing composition, lets re-registration repair drift without moving the reference within the ground, and makes handoff require only local calibration.

All transform calculations use documented handedness, units, matrix order, and reference orientation. Adapter boundaries convert vendor conventions once. Tests use known corners, mirrored references, rotated grounds, and perspective cases.

## View Source port

The normalized View Source supplies the maximum trustworthy subset of:

- monotonic frame timestamp;
- tracking state and confidence;
- head pose;
- left and right eye projection data and field of view;
- optional camera frame handle;
- optional camera intrinsics;
- optional surfaces or depth;
- optional controller and hand poses;
- capture-to-display latency estimate;
- current permission and capability snapshot.

A representative contract is:

    IViewSource
      CurrentFrame
      CurrentTracking
      CurrentCapabilities
      TryGetControllerPose
      TrackingChanged

The contract allows missing optional values. Core logic must not interpret absence as zero, identity, or success.

QuestOpenXRViewSource is the only initial implementation. It normalizes Unity/OpenXR values and contains all Quest-specific capability checks.

## Reference Source port

Reference acquisition is separate from the View Source:

    IReferenceSource
      ListAvailableReferences
      LoadReference
      ImportReference
      VerifyContent

This separation is essential to the approved pinned-reference Claude architecture. The competition build can be complete without raw camera-frame access.

Each source returns an explicit label and provenance:

- Frozen;
- Imported;
- Demo reference.

Live is not shown unless a live implementation exists on the active instrument.

## Capability resolver

Capabilities are resolved per feature, not once per device. A result contains:

- feature identifier;
- functional state: Full, Assisted, Reference only, or Unavailable;
- evidence state: Planned, Implemented, Device tested, or Demo accepted;
- reason;
- missing requirements;
- fallback;
- alternative instrument;
- last evaluation time.

Resolution runs at launch and after permission, tracking, controller, service, or connection changes. Presentation consumes resolved results; it does not guess from platform names.

## Application commands

Core changes pass through explicit commands so normal use, tests, and Demo Mode share behaviour:

- CreateStudy, OpenStudy, SaveStudy;
- ChooseInstrument;
- SelectReference, PinView;
- BeginSetGround, RecordCorner, ConfirmGround, CancelSetGround;
- AdjustComposition, ConfirmRegistration, ReRegister;
- SetLayerEnabled, SetLayerOpacity, SetLayerOrder, ResetLayer;
- StartVeil, PauseVeil, ReverseVeil, ChangeVeilRate;
- BeginShowStudy, EndShowStudy, PulseStudy;
- EnterClearView, RestoreAssistance;
- SaveMark, ReturnToMark;
- SelectMuralSection, ShowWholeMural;
- AskGuide;
- ResetDemo.

Commands validate current tracking, capability, and safety state before mutating domain state.

## Set Ground and registration

### Reliable baseline

1. The artist chooses ground type and enters physical dimensions.
2. The artist touches four dry physical corner or register marks with the controller tip in a displayed order.
3. The adapter samples stable controller poses and rejects low-confidence samples.
4. Application logic fits a plane and canonical rectangle.
5. Validation rejects reversed winding, self-intersection, folded geometry, implausible scale, excessive non-planarity, and dimensions outside the configured demonstration bounds.
6. The boundary is rendered for confirmation.
7. The reference is aligned within canonical ground space.
8. Lock produces one restrained visual and haptic confirmation.

Automatic plane data may help select or validate a surface, but it cannot block or replace the manual path.

### Large surfaces

For a prepared mural, the baseline may use a two-point horizontal baseline, entered width and height, and a confirmed plane, followed by corner correction. The Demo ground stores known canonical dimensions but not a magically valid world pose.

### Re-registration

Re-registration replaces the device-local ground-to-world transform. It preserves:

- reference crop and composition;
- mode settings;
- mural sections;
- artist landmarks in canonical ground coordinates;
- Veil preferences.

## Rendering architecture

The visual stack is:

1. Quest compositor passthrough;
2. registered pinned-reference raster compositor for Lucida and Claude where practical;
3. sparse registered vector guides for Obscura, ground boundary, mural registers, and Return to Mark;
4. quiet head-locked or controller-adjacent UI only when requested;
5. minimal persistent source, tracking, and Clear View status.

### Lucida

Samples the pinned reference with crop, mirror, composition mapping, restrained contour option, and opacity.

### Obscura

Renders vector frame, grid, horizon, axes, divisions, and artist-set vanishing guides. Every guide is independently addressable.

### Claude

Processes the pinned reference only. A restrained shader pipeline can apply:

- small-kernel detail reduction;
- tonal compression;
- quantized 3, 5, or 7 value steps;
- monochrome or mild warm/cool moderation;
- optional mirror and frame.

No shader creates new content or touches compositor passthrough. Defaults avoid HDR, bloom, dramatic grading, and opaque fills.

### Readability budget

One raster compositor is preferred for Lucida/Claude combinations. Obscura remains sparse geometry. Layer combination policy caps aggregate opacity and guide density with a visible explanation. Registration handles appear only during editing.

## Veil state machine

Veil uses a monotonic clock. It never derives timing from wall-clock time or mutable frame counts.

Relevant states:

- Visible;
- Fading;
- Paused;
- HoldReveal;
- Pulse;
- Veiled;
- ClearViewLatched.

Priority from highest to lowest:

1. Clear View or invalid precise tracking;
2. active Show Study hold or pulse;
3. active fade;
4. nominated layer opacity.

Rules:

- Clear View sets effective opacity to zero in the same input event and remains latched.
- Tracking loss also forces zero for precise guides but does not erase remembered visibility.
- Hold Reveal uses a snapshot of the last visible layer opacities.
- Release returns smoothly to the nominated target.
- Reverse preserves apparent speed from the current interpolated value.
- Pulse cancellation cannot restore a superseded or unsafe state.
- Registration, ground, and composition data are never modified by visibility commands.
- Scene unload, reset, or application pause cancels active time operations deterministically.

## Persistence

Study files use versioned JSON validated against the repository schema. Reference binaries are stored separately and addressed by checksum.

Save sequence:

1. validate the in-memory document;
2. write a new temporary document in the application sandbox;
3. flush and verify it can be parsed;
4. atomically replace the prior Study document;
5. preserve one known-good recovery generation where storage permits.

DeviceCalibration uses a separate store keyed by Study, device, and tracking-origin identity.

On load:

- migrate known older schema versions;
- reject unsupported newer versions without overwriting them;
- verify referenced assets;
- open the Study even if local calibration is absent;
- hide precise overlays until calibration is verified.

## Demo architecture

DemoDirector is an application coordinator, not a separate scene that bypasses product logic.

It owns:

- immutable DemoStudyTemplate;
- disposable working Study copy;
- optional saved and explicitly verified DemoCalibration;
- deterministic sequence identifier and current step;
- Next, Previous, Pause, and Reset controls;
- fallback flags;
- preflight results.

Every step calls ordinary application commands. Reset cancels timers, silence requests, and transient UI, restores controller input, disables overlays, clears the active mural section, copies the immutable template, and returns to untreated passthrough. A validated calibration may be preserved, but must still pass a preflight verification.

## Atelier Guide boundary

Application logic calls:

    IAtelierGuide
      Observe structured Study context
      Return structured observational response

Implementations:

- deterministic LocalAtelierGuide for offline and test use;
- optional GptAtelierGuide through a minimal backend using the Responses API.

The headset never contains an OpenAI API key. Requests contain textual, structured Study state by default. Any future image input requires a separate consent event, a visible disclosure, and a new privacy review.

Responses pass policy validation before display. The validator rejects prescriptive aesthetic claims, style imitation, artwork completion, image generation, ungrounded sensor claims, and language that disguises local fallback as GPT.

## Failure and safety behaviour

| Event | Required behaviour |
| --- | --- |
| Tracking invalid | Hide precise overlays immediately, preserve Study, enter a verification state |
| Controller lost | Keep Clear View available through the remaining mapped path; pause calibration |
| Ground partly outside view | Show factual warning; do not extrapolate as verified |
| Anchor not found | Load Study without overlay and offer Quick Register |
| Permission denied | Re-resolve capability and explain the manual or alternative path |
| Reference missing or corrupt | Do not substitute another image silently; identify the missing asset |
| GPT or network unavailable | Label and use Local observational fallback |
| Companion disconnects | Preserve Study, invalidate dependent capability, require verification |
| Application resumes | Restore safe UI; never auto-show precise guides before tracking verification |

## Quest adapter strategy

Use Unity OpenXR as the primary runtime abstraction and Meta OpenXR extensions only for features that cannot be expressed reliably through the common path. The adapter owns:

- passthrough configuration;
- head and eye projections;
- controller poses and haptics;
- runtime tracking states;
- optional spatial anchors or surface data;
- Quest permission checks;
- recording/casting support status;
- platform pause and resume events.

The shared core receives normalized data and never calls Meta APIs.

## Performance and visual budgets

The physical target is at least 72 frames per second throughout the accepted workflow. Exact render scale and asset budgets are fixed after the Stage 0 spike.

Initial policies:

- cap bundled reference resolution to the smallest value that survives mural inspection;
- reuse materials and avoid per-frame allocations;
- combine compatible raster passes;
- keep Obscura and registration geometry sparse;
- avoid transparent full-screen UI;
- profile GPU overdraw, CPU frame time, memory, garbage collection, thermals, and compositor behaviour on Quest;
- run a 30-minute physical soak before acceptance.

Clear View is a correctness and safety requirement: its requested state must affect the next rendered frame, independent of decorative animation.

## Repository structure

    unity/Assets/GroundglassAtelier/
      Core/Domain/
      Core/Application/
      Ports/
      Adapters/Quest/
      Adapters/Persistence/
      Presentation/Input/
      Presentation/Rendering/
      Presentation/UI/
      Demo/
      Tests/EditMode/
      Tests/PlayMode/
    unity/Packages/
    unity/ProjectSettings/
    services/atelier-guide/
    schemas/
    samples/
    docs/
    tools/

There are no empty iPhone or glasses projects. Future adapters are added only when an implementation stage is authorised.

## Stage 0 architecture gate

Before feature implementation proceeds, the machine must prove:

1. Unity editor and Android modules are installed at recorded versions.
2. Android SDK, NDK, JDK, IL2CPP prerequisites, ADB or MQDH, and signing are usable.
3. A development-mode Quest 3 is visible to the toolchain.
4. A minimal ARM64 IL2CPP APK installs and launches.
5. Untreated passthrough renders.
6. Controller input and an emergency Clear View command work.
7. device recording or casting has a rehearsed fallback;
8. a representative transparent overlay sustains the target frame rate.

Until this gate passes, package choices and physical support claims remain provisional.

