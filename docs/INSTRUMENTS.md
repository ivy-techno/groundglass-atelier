# Instruments

## One Study, several instruments

Groundglass Atelier is one artistic system. Quest, a future iPhone companion, future supported glasses, and direct unaided work are instruments used during a Study.

The persistent unit is the **Study**, not a device session. Shared artistic decisions may move between instruments. Camera geometry and spatial registration may not.

The governing view-source rule is:

> The camera closest to the artist's actual viewpoint should supply the active Groundglass view.

A phone camera does not stand in for a worn camera when that would create parallax or viewpoint mismatch.

## Instrument claims in the competition build

| Instrument | Prototype status | Honest role |
| --- | --- | --- |
| Meta Quest 3 | Functional target; support only after physical acceptance | Primary mixed-reality instrument |
| iPhone | Planned, not implemented | Future capture, preparation, review, and assisted checking |
| Supported camera-and-display glasses | Planned, capability dependent, untested | Future wearer-eye instrument |
| Display-only glasses | Reference only | Can display a framed reference; no wearer-eye spatial registration claim |
| Unsupported device | Unavailable | Explain missing capability and alternatives |
| Direct work | Available conceptually in every Study | No overlay; Study remains saved |

“Functional target” is not the same as “device tested.” The Quest row may be promoted only when the relevant feature passes the physical checks in TESTING.md.

## Meta Quest 3

### Competition role

Quest 3 is the only implementation target for Option A. It supplies:

- compositor passthrough for the untreated environmental view;
- head pose and per-eye projections through OpenXR;
- six-degree-of-freedom tracking;
- controllers as required baseline input;
- a local spatial coordinate system;
- optional anchors, surfaces, hands, or depth only where tested and useful;
- device recording or casting where verified.

### Quest baseline workflow

1. Display untreated passthrough.
2. Load a bundled rights-cleared Frozen, Imported, or Demo reference.
3. Set a flat rectangular ground with the controller tip.
4. Register the reference to canonical ground coordinates.
5. Use Camera Lucida, Obscura, and pinned-reference Claude Glass.
6. Lift the Veil and work through direct passthrough.
7. Hold or pulse Show Study.
8. Invoke Clear View whenever moving or when situational awareness is needed.
9. Re-register or Return to Mark after drift.
10. Save the Study and local calibration separately.

### Quest constraints

- Compositor passthrough is not treated as a general raw stereo camera stream.
- Claude Glass does not process live passthrough in the baseline.
- Manual Set Ground is the dependable path; automatic plane suggestions are optional.
- Controllers are essential. Hand tracking is optional.
- Precise overlays are suspended when tracking is invalid.
- Persistent anchors are convenience, not proof of alignment after relaunch.
- The prototype is limited to stationary indoor, ground-level use.

## iPhone

### Planned role

The iPhone is a future narrow companion instrument, not a second full application in the competition build. Intended tasks include:

- capture or import a reference;
- set crop and horizon;
- inspect a composition;
- review a saved Study;
- check the complete mural and active section;
- perform assisted manual registration;
- briefly compare a nearby physical work with the pinned reference;
- return limited shared corrections to an active wearable instrument.

### Physical limitation

One iPhone camera cannot normally show a distant landscape and a nearby canvas facing another direction at the same time. The workflow therefore uses a two-stage or pinned-reference model where needed. This is a physical constraint, not an application error.

### Prototype representation

The Choose Instrument screen must say:

> iPhone — Planned. Assisted preparation and checking are not implemented in this prototype.

No fake phone screens, nonfunctional network handoff, or implied App Store build appear in the competition demonstration.

## Supported camera-and-display glasses

### Required capabilities

Full wearer-eye spatial mode requires:

- forward-facing camera access;
- a display;
- usable camera calibration and field of view;
- orientation tracking;
- preferably positional or full six-degree-of-freedom tracking;
- acceptable capture-to-display latency;
- developer access to the required data;
- practical local or companion processing;
- physical testing on the claimed model.

Glasses that merely mirror a phone are not automatically supported. Camera glasses without a display and display glasses without camera access cannot provide the full wearer-eye mode.

### Capability-dependent roles

- **Full** — tested camera, display, tracking, calibration, and permission path supports the feature.
- **Assisted** — manual markers, periodic re-registration, or a phone supplies an explicit workaround.
- **Reference only** — a framed or Claude-like pinned reference can be shown, but it cannot be reliably registered to the ground.
- **Unavailable** — required access or hardware is absent.

### Prototype representation

The competition build shows capability examples only. It must say **Planned**, **requires supported hardware**, and **not tested**. It must never name a model as compatible without physical validation.

## Direct work

Direct work is not a failure or disconnected state. It is the intended destination of the product:

- effective optical opacity is zero;
- nonessential interface is absent;
- the physical environment is untreated passthrough on Quest or unaided vision after removing the instrument;
- Study and registration data remain saved;
- Show Study may briefly restore assistance when the device is still active;
- changing to direct work never discards the Study.

## Shared and local state

### Shared Study state

- title, identifier, revision, and schema version;
- reference asset identity and source label;
- source dimensions, crop, horizon, orientation, and mirror;
- reference-to-canonical-ground mapping;
- ground type and physical dimensions;
- Lucida, Obscura, and Claude settings;
- layer visibility preferences and remembered opacities;
- Veil and pulse preferences;
- mural cartoon, sections, register marks, and active section;
- artist-created landmarks and annotations;
- observational guide history and notes.

### Device-local registration

- device identity and adapter version;
- tracking-origin identity;
- canonical-ground-to-world transform;
- measured world-space corners;
- local anchor identifiers;
- projection or display offsets;
- saved local observation pose;
- confidence, verification status, and last verification time;
- permissions and relevant runtime capability snapshot.

Device-local state is not copied to another instrument as if it were geometrically valid.

## Device handoff workflow

Handoff is a product workflow even though transport is deferred in Option A:

1. Atomically save shared Study state and the reference checksum.
2. Identify the receiving instrument.
3. Resolve its feature capabilities and permissions.
4. Restore settings that the receiving instrument can represent.
5. Locate calibration only for that Study and exact instrument identity.
6. If relocalisation is confident, offer **Verify Alignment**.
7. Otherwise say: **Study restored. Register the ground for this instrument.**
8. Rebuild only the receiving instrument's ground-to-world transform.
9. Resume the Study without recreating artistic decisions.

No stale or foreign calibration is used for a precise overlay.

## Check with iPhone

The intended future check flow is narrow:

1. Save the active Study from the wearable.
2. Open the same Study on iPhone.
3. Show reference, crop, whole composition, active mural section, layer preferences, and alignment warnings.
4. Allow only clearly shared corrections.
5. Save a new Study revision.
6. Return to the wearable and verify local alignment before precise overlays resume.

The phone feels like picking up a viewfinder or physical study. It does not require abandoning the wearable session, and it does not inherit headset spatial calibration.

## Input adapters

Product commands must remain input-agnostic:

- Clear View;
- Show Study hold, release, double action, and pulse;
- select and confirm;
- adjust registration;
- navigate sections;
- Return to Mark;
- pause or reverse Veil;
- open tools.

Quest controllers implement every essential command. Left- and right-handed layouts are equivalent. Hand, voice, gaze, Bluetooth remote, phone, and touch adapters are future or optional and cannot be required for safety-critical actions.

## Connection and tracking loss

When an instrument, companion, or tracking source is lost:

1. preserve the Study;
2. remove precise overlays immediately;
3. keep or enter Clear View;
4. explain the lost capability without alarmist language;
5. retain old local state only as a reconnection hint;
6. offer another available instrument or direct work;
7. require verification or re-registration before restoring alignment.

Example:

> Tracking is unavailable. The Study is safe; precise guides are hidden. Re-register this ground when tracking returns.

