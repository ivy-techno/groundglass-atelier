# Product

## Product identity

**Groundglass Atelier — An augmented optical instrument for artists**

Groundglass Atelier teaches and supports seeing. It helps an artist observe a scene, preserve a view, relate that view to a physical working surface, understand visual relationships, and progressively work without assistance.

The product is successful when its guidance can disappear without the Study becoming unusable.

## Governing principles

1. **Every feature should be designed to disappear.** Direct observation is the ordinary working state.
2. **The artist authors the work.** The system may measure, compare, reveal, or ask; it may not compose, paint, complete, beautify, or imitate on the artist's behalf.
3. **The Study persists; the instrument changes.** Quest, a future iPhone companion, future supported glasses, and unaided work are modes of access to one Study.
4. **The nearest practical eye viewpoint supplies the view.** A phone camera must not stand in for a glasses or headset viewpoint when parallax would misrepresent what the artist sees.
5. **Reliability is part of the experience.** Manual registration that works is preferable to automatic detection that fails unpredictably.
6. **Capabilities are feature-specific and honest.** Planned, assisted, reference-only, unavailable, implemented, and physically verified are not interchangeable.
7. **Clear View outranks every other state.** Situational awareness, tracking loss, and the artist's direct view take priority over guides.
8. **Material memory, not costume.** Historical materials inform language, proportion, rhythm, and restraint without faux-antique decoration.
9. **One product, one repository, one demonstration narrative.**

## What the product is not

Groundglass Atelier is not:

- an image generator or automatic painter;
- an automatic tracing or brush-stroke system;
- a style-transfer or named-artist imitation product;
- an artwork-completion tool;
- a photographic effects or beautification application;
- a virtual painting game;
- a generic augmented-reality viewer;
- a chatbot placed beside a camera feed;
- an authority on what constitutes good or correct art.

Geometric accuracy can be useful. It is not presented as artistic merit.

## Core working cycle

1. Observe with assistance.
2. Understand the relationship being shown.
3. Begin working.
4. Reduce the Veil.
5. Continue through direct observation.
6. Briefly Show Study if needed.
7. Compare.
8. Return to independent work.

The application must preserve this cycle even when only the competition subset is implemented.

## Primary artist journey

### 1. Choose Instrument

The artist sees the real capability of the active instrument. In the competition build:

- **Meta Quest 3 — Functional prototype**
- **iPhone — Planned; assisted preparation and checking**
- **Supported glasses — Planned; capability dependent**
- **Display-only glasses — Reference only**
- **Direct work — No active overlay; Study preserved**

Limited options explain what is missing and whether a manual or different-instrument alternative exists.

### 2. Open a Study

The artist opens or creates a Study. A Study holds the artistic choices that should survive a session or instrument change: reference, crop, horizon, composition mapping, optical settings, surface dimensions, mural plan, landmarks, notes, and guide history.

### 3. Pin View

The artist chooses a clearly labelled source:

- **Frozen** — deliberately captured and immutable until replaced;
- **Imported** — selected from a file or bundled asset;
- **Demo reference** — rights-cleared competition asset;
- **Live** — reserved for instruments and features where a live frame is actually available and tested.

The competition workflow uses a pinned reference. Crop, horizon, orientation, mirror, and available field-of-view metadata are preserved.

### 4. Set Ground

The artist chooses a page, canvas, wall, sign, or mural surface, enters its dimensions, and touches four physical corners or register marks with a Quest controller. The application validates the rectangular plane and asks for confirmation.

### 5. Register

The artist aligns the reference to the canonical ground using crop, scale, translation, rotation, mirror, landmarks, and optional four-corner perspective correction. Registration remains logically intact when the visible opacity is zero.

### 6. Use the Glasses

The three historical modes are independent and combinable:

- **Camera Lucida** for placement, proportion, contour, and landmarks;
- **Camera Obscura** for framing, horizon, axes, grids, divisions, and user-set perspective guides;
- **Claude Glass** for tonal masses, value hierarchy, simplified colour relationships, and the relation of detail to whole.

### 7. Lift the Veil

The artist chooses an opacity and duration, begins a fade, pauses or reverses it if needed, and works toward direct passthrough. Show Study restores the remembered guides briefly. Clear View removes all assistance immediately.

### 8. Recover or move

Return to Mark provides factual positioning cues. Re-register corrects local drift without destroying the shared reference-to-ground composition.

### 9. Continue or hand off

The Study is saved. A future instrument restores compatible artistic state, then verifies or rebuilds only its device-local ground registration. Direct work remains a legitimate endpoint.

## Historical optical modes

### Camera Lucida

Camera Lucida presents a transparent representation of the pinned reference on the registered ground.

Baseline controls:

- show, hide, lock, reset, and opacity;
- crop, scale, translation, rotation, perspective, and mirror;
- artist-created landmarks;
- restrained contour emphasis;
- temporary registration handles while editing.

Default presentation should be light enough that the hand and surface remain readable. It is temporary guidance, not a dominant tracing sheet.

### Camera Obscura

Camera Obscura provides an analytical frame rather than a processed photographic look.

Baseline controls:

- crop frame;
- horizon and eye level;
- central axis;
- proportional grid and subdivisions;
- optional vertical and horizontal relationships;
- optional user-set vanishing guides.

Every guide is independently dismissible. The product does not declare one composition correct.

### Claude Glass

Claude Glass applies restrained perceptual transformations to the **pinned reference** in the competition build:

- slight detail reduction;
- gentle tonal compression;
- three-, five-, or seven-value simplification;
- monochrome;
- restrained warm or cool moderation;
- optional mirror and frame.

It does not alter compositor passthrough, invent light, create atmosphere that was not present, produce HDR, beautify the scene, transfer a style, or generate content. The direct physical environment remains visible as untreated Quest passthrough.

This frozen-reference boundary is deliberate. Live full-field Claude processing would require a different raw-camera permission, privacy, latency, calibration, stereo-reprojection, performance, and test architecture.

## Layer behaviour

Each optical layer has independent visibility, opacity, lock, order, nominated fade, temporary reveal, reset, and relevant registration state. Multiple active layers share an alpha and visual-density budget. The interface should prevent accidental unreadable stacks by using restrained defaults and clearly explaining any cap; it must not silently change artistic settings.

Registration geometry is not destroyed when a layer is invisible. Visibility and alignment are separate state.

## Veil, Show Study, and Clear View

### Veil

Veil is the pedagogical fade, not a decorative transition. It supports:

- opacity from zero to one hundred percent per layer;
- immediate, 2-second, 10-second, 30-second, 1-minute, 2-minute, and custom durations;
- begin, pause, resume, reverse, speed change, and duration change;
- independent layer fades;
- complete disappearance without loss of registration.

Reversing a fade preserves apparent speed. No fade may jump, flash, or move the registration.

### Show Study

- Press and hold: reveal the last remembered visible layer state.
- Release: return toward the nominated Veil state.
- Double action: restore the last visible state.
- Pulse: reveal for a chosen interval, then return.

These actions affect visibility only.

### Clear View

Clear View removes all overlays and nonessential interface by the next rendered frame. It is reachable in every working state. It latches until the artist explicitly restores assistance. Tracking recovery, reconnect, or scene changes must not silently cancel it.

## Viewpoint memory

Where Quest tracking permits, a saved mark includes observation pose, view direction, horizon, approximate distance, crop, and relevant landmarks. Return to Mark may say:

- move left or right;
- step forward or back;
- raise or lower the view;
- rotate slightly;
- viewpoint restored.

The guidance is factual, brief, dismissible, and disappears when alignment is recovered. It makes no aesthetic judgement.

## Mural workflow

The competition demonstration uses a rights-cleared, artist-created cartoon on a prepared flat wall, approximately 1.8 by 1.2 metres, with four physical register marks and a 3 by 2 section grid.

The artist can:

- see the whole cartoon at restrained opacity;
- identify the active section in a small overview;
- approach the wall with Clear View active;
- restore only the working section once stationary;
- request neighbouring edges;
- see baseline, plumb line, grid, and register marks;
- Return to Mark;
- Show Study and return to unaided work.

Groundglass Atelier does not create the mural composition.

## Interaction and input

Quest controllers are required for the competition baseline. Essential controls have left- and right-handed mappings and do not depend on hand tracking, voice, gaze, Bluetooth, or a phone.

Hand tracking, voice, gaze, and remote inputs may be added only as adapters to the same commands and only when they do not weaken controller reliability.

The ordinary working interface contains the real surface, active guide, minimal Study/source/tracking status, a quiet tools access point, and immediate Clear View. Deeper controls withdraw when not requested.

## Traditional-material design language

Suggested palette:

| Role | Colour |
| --- | --- |
| Warm paper | #E7DDC9 |
| Prepared linen | #D5C7AE |
| Bone black | #211F1B |
| Graphite | #4B4741 |
| Raw umber | #725B45 |
| Red chalk | #A05C47 |
| Slate | #414646 |

Use opaque, readable warm panels over unpredictable passthrough, fine graphite lines, and red-chalk registration marks. Avoid neon, electric blue, glowing gradients, glassmorphism, holographic panels, fake wood or leather, ornamental brass, torn paper, or novelty handwriting.

Motion may recall tracing paper being placed or lifted and smoked glass settling, but must remain functional:

- ordinary placement and removal: approximately 100 to 180 milliseconds;
- precise restrained haptic confirmation on registration lock;
- reduced-motion mode: alpha changes without spatial flourish;
- no delayed safety or essential action.

## Atelier Guide

GPT-5.6 is an optional, silent-unless-summoned observational tutor. It receives structured textual Study state by default. It may ask an artist to compare a horizon, identify a connected dark mass, return to a saved mark, or reveal a value study briefly.

It may not:

- generate or request generated artwork;
- prescribe a colour, composition, style, or brushstroke;
- claim to improve an image;
- speak continuously;
- imply that its observation came from a live image when no image was sent.

One online exchange may be shown in the competition demo. Network or service failure uses a deterministic local rule set labelled **Local observational fallback**. No camera image is sent without a separate deliberate consent action. API credentials never ship in the Quest application.

## Safety boundary

The competition prototype is for stationary indoor use at ground level on a prepared, flat surface.

It does not claim safe use:

- while walking;
- near traffic or unprotected edges;
- on ladders or scaffolding;
- where dense overlays could obscure people, tools, or hazards.

Clear View is mandatory before changing mural position. Invalid or low-confidence tracking hides precise guidance immediately, preserves Study state, and requires explicit verification or re-registration before overlays return.

## Prototype versus complete vision

### Competition prototype

- one polished Quest 3 application;
- one shared Study model;
- manual surface registration;
- pinned-reference optical modes;
- Veil, Show Study, Clear View, Return to Mark;
- mural section demonstration;
- capability-aware instrument screen;
- local persistence;
- optional GPT exchange plus offline fallback;
- deterministic Demo Mode.

### Complete product vision

- tested iPhone preparation and checking;
- tested camera-and-display glasses adapters;
- secure cross-device Study transfer and conflict handling;
- capability-dependent live view sources;
- shared anchors where reliable;
- broader grounds and working environments;
- accessibility input adapters.

The vision does not authorise the prototype to imply that deferred instruments work.

## Product definition of done

The competition prototype is done only when:

- it reads as one coherent artist's instrument;
- the named features work on a physical Quest 3;
- Set Ground and registration are reliable on the prepared surfaces;
- all three modes are distinct and Claude is accurately described as pinned-reference processing;
- Veil is smooth and registration survives invisibility;
- Show Study and Clear View are dependable;
- the artist's hand, surface, and environment remain readable;
- capability limitations explain themselves;
- Demo Mode resets from a cold start reliably;
- a recording path is rehearsed;
- no artwork is generated;
- three consecutive physical demo rehearsals pass.

