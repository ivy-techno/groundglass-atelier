# Capabilities

## Purpose

Groundglass Atelier reports what an active instrument can actually do. Capability is resolved per feature and at runtime; it is not a marketing label attached permanently to a device class.

The capability model answers four different questions:

1. Does the required hardware and SDK access exist?
2. Is an explicit assisted workaround available?
3. Has this product implementation been built?
4. Has the feature been physically verified on the claimed hardware?

Those questions must not be collapsed into one green checkmark.

## Functional states

### Full

The active instrument currently provides the sensing, display, tracking, input, calibration, and permission required for the intended function.

Full does not mean perfect or permanent. A tracking or permission change can downgrade it.

### Assisted

The function is available through an explicit workaround such as:

- manual four-corner registration;
- physical markers;
- entered dimensions;
- periodic re-registration;
- reduced tracking;
- another instrument or companion step.

The workaround is named in the interface.

### Reference only

The instrument can capture or show a reference but cannot reliably anchor it to the physical ground.

### Unavailable

Required hardware, SDK access, permission, connection, or implementation is absent.

## Evidence states

Functional state describes the current route. Evidence state describes product maturity:

| Evidence | Meaning |
| --- | --- |
| Planned | Architecture or UX exists only in documentation. |
| Implemented | Code path exists and local tests pass. |
| Device tested | Feature passed its named checks on the physical device. |
| Demo accepted | Feature passed the competition acceptance sequence and rehearsal gates. |

A planned adapter may have a hypothetical Full hardware route, but its prototype evidence remains Planned. The interface therefore says Planned rather than implying support.

## Capability result

Each resolved result contains:

- feature identifier;
- functional state;
- evidence state;
- concise reason;
- missing capabilities or permission;
- named fallback;
- alternative instrument where relevant;
- confidence where meaningful;
- last evaluation time;
- device, adapter, runtime, and application version identifiers.

Example:

    Feature: Spatial Pin
    Functional state: Assisted
    Evidence: Device tested
    Reason: Manual ground registration is available.
    Missing: Persistent alignment has not been re-verified after relaunch.
    Fallback: Touch the four register marks.

## Inputs to capability resolution

The resolver may inspect:

- camera-frame access;
- compositor environmental view;
- display access;
- orientation tracking;
- positional tracking;
- six-degree-of-freedom tracking;
- tracking confidence;
- world anchors;
- surface or plane information;
- depth and occlusion;
- controller input;
- hand tracking;
- voice, touch, gaze, and external controls;
- local or companion processing;
- reference asset availability;
- local storage;
- recording and casting;
- capture-to-display latency;
- network service state;
- runtime permissions;
- connection state;
- implementation and physical-test evidence.

Missing values stay unknown or absent. They are not inferred from a device name.

## Approved prototype matrix

This is the source-delivery claim. **Implemented** means a code path and local evidence exist. A limited `0.1.2` Quest smoke run observed passthrough, A/B controller input, Clear View, and explicit restore; it did not accept the full feature rows below. Each row still requires its named physical gate before it can be described as supported:

| Feature | Quest 3 Option A | iPhone | Supported glasses | Display-only glasses | Direct work |
| --- | --- | --- | --- | --- | --- |
| Environmental view | Compositor passthrough observed on Quest 3; lifecycle and performance acceptance pending | Planned camera view | Planned, hardware dependent | Reference only | Unaided |
| Pinned reference | Implemented Demo fixture; artist reference selection pending | Planned | Planned | Planned reference only | Saved, not displayed |
| Head/wearer pose | OpenXR 6DoF supports the observed smoke path; tracking-loss and lifecycle acceptance pending | Planned handheld pose | Capability dependent | Unavailable | Not applicable |
| Set Ground | `0.1.3` guided route entry, stable first-corner sample, marker, undo and cancel observed; four-corner A1 accuracy/recovery acceptance pending | Planned Assisted | Capability dependent | Unavailable | Not applicable |
| Spatial registration | Implemented in-session manual route; device test pending | Planned Assisted | Capability dependent | Reference only | Not applicable |
| Lucida | Implemented pinned-reference layer; device test pending | Planned future | Capability dependent | Reference only | Hidden |
| Obscura | Implemented guide layer; device test pending | Planned future | Capability dependent | Reference only | Hidden |
| Claude Glass | Implemented pinned-reference processing; device test pending | Planned future | Capability dependent | Planned framed reference | Hidden |
| Live full-field Claude | Deferred and unavailable | Deferred | Deferred, hardware dependent | Unavailable | Not applicable |
| Veil and Show Study | Implemented state/control path; device test pending | Planned future | Capability dependent | Planned reference control | No overlay |
| Clear View | B clear and A restore observed in the `0.1.2` smoke path; next-frame/state/lifecycle matrix pending | Planned camera clear view | Capability dependent | Remove reference | Already clear |
| Depth occlusion | Optional, unverified | Planned/limited | Capability dependent | Unavailable | Natural |
| Controllers | Quest A/B baseline observed; handedness, loss/reconnect, haptics, and ergonomic acceptance pending | Unavailable | Hardware dependent | Unavailable | Not applicable |
| Hand tracking | Optional, unverified | Not a baseline | Capability dependent | Unavailable | Natural |
| Study persistence | Implemented core/repositories; runtime save/load UI pending | Planned future | Future companion dependent | Future companion dependent | Study preserved elsewhere |
| Cross-device handoff | Deferred | Deferred | Deferred | Deferred | Conceptual endpoint |
| Recording/casting | Planned, must be rehearsed | Deferred | Capability dependent | External only | External camera |
| GPT observation | Implemented optional service boundary and local fallback; live call untested | Deferred | Future companion dependent | Future companion dependent | Saved response only |

After implementation, each row must be updated with evidence. “Quest 3: Full spatial registration” may appear in the demonstration only for the tested in-session feature and must still explain that ground setup is manual and relaunch requires verification.

## Quest feature profiles

### Untreated passthrough

- Functional state: Full only while compositor passthrough is available and physically verified.
- Loss behaviour: enter Clear View-compatible safe state and show runtime guidance.
- Not equivalent to: raw camera-frame access.

### Set Ground

- Functional state: Assisted.
- Reason: artist touches physical corners and confirms entered dimensions.
- Upgrade path: optional detected plane may help but does not change the honest manual route.

### In-session spatial registration

- Functional state: Full after a valid manual ground has been confirmed and tracking remains confident.
- Before calibration: Unavailable for precise overlay.
- After tracking-origin change or uncertain relocalisation: Assisted until Verify Alignment or Re-register succeeds.

### Persistent registration

- Functional state: Assisted unless the exact Study, device, anchor, runtime, and physical surface are relocalised and verified.
- A stored anchor identifier alone is not proof.

### Depth occlusion

- Functional state: Optional and unverified until tested with the actual overlay, hand, brush, and surface.
- Fallback: fine lines, low opacity, limited fills, immediate Clear View.

### Claude Glass

- Functional state: Full for the tested pinned-reference transformations.
- Live environmental transformation: Unavailable in the baseline.
- Explanation: direct passthrough remains untreated; Claude clarifies the pinned Study.

### GPT-5.6

- Functional state: Full only when the optional backend, network, model response, and policy validation succeed.
- Offline: Assisted through **Local observational fallback**.
- Never required for the core demo.

## Dynamic transitions

Capabilities re-resolve when:

- permission changes;
- tracking quality changes;
- controller or hand source changes;
- the application pauses or resumes;
- an anchor or surface is lost;
- a companion connection changes;
- network or guide service state changes;
- a different instrument is chosen;
- the active reference is missing or invalid.

Downgrades are safety-significant:

- precise overlays hide immediately on invalid tracking;
- old calibration remains data, not active truth;
- automatic recovery never restores assistance while Clear View is latched;
- the artist receives a clear next action.

## Choose Instrument presentation

Each option shows:

- product status: functional prototype, planned, reference only, or unavailable;
- available tasks;
- limitations;
- required calibration;
- unimplemented functions;
- an alternative where one exists.

Approved prototype copy:

### Meta Quest 3

> Functional prototype target. Passthrough, 6DoF tracking, controllers, and manual spatial registration. Physical verification is reported per feature.

### iPhone

> Planned. Assisted preparation and checking are not implemented in this prototype.

### Supported glasses

> Planned and capability dependent. Full mode requires camera, display, calibration, tracking, acceptable latency, developer access, and physical testing.

### Display-only glasses

> Reference only. This instrument cannot register a wearer-eye view to the ground.

### Direct work

> No active overlay. Your Study remains available when you return.

## Limited-control explanations

Disabled controls remain visible only when their explanation teaches the instrument model. Focus or selection opens a concise reason and alternative.

Examples:

> Spatial Pin is unavailable because this instrument does not provide positional tracking. You can still use a framed Claude Glass reference.

> Depth occlusion is unavailable. Use a lower Veil while working close to the surface.

> One iPhone camera cannot view the distant scene and nearby canvas in different directions at once. The pinned reference will be used.

> Study restored. Register the ground for this instrument.

> Live Claude Glass is not part of this prototype. Claude Glass is applied to the pinned reference while passthrough remains untreated.

Do not use an unexplained grey button, generic “unsupported” toast, or error tone for an ordinary hardware limitation.

## Demo capability fixtures

Demo Mode may show deterministic profiles to explain the product, provided each is labelled as an example rather than a connected device:

- Quest 3 — functional prototype profile;
- iPhone — planned assisted profile;
- supported glasses — planned capability-dependent profile;
- display-only glasses — reference-only profile;
- unsupported device — unavailable profile.

Fixtures never unlock platform code, generate fake telemetry, or imply a live connection.

## Claim promotion checklist

A feature can move to Device tested only when:

1. its exact scope is named;
2. the physical device, runtime, and build versions are recorded;
3. success, failure, and recovery paths are exercised;
4. safety behaviour is verified where relevant;
5. known limitations are documented;
6. evidence such as test log or rehearsal record exists.

Demo accepted additionally requires the complete scripted path, cold start, reset, recording path, and three consecutive successful rehearsals.
