# Demo Mode

> **Current source snapshot:** `0.1.16` (Android version code `17`) uses the
> owner-provided national-park landscape at
> `Assets/Resources/GroundglassAtelier/DemoReference.jpeg` as the labelled Frozen
> reference. The last installed device build is `0.1.15` (version code `16`), so
> the current source still requires one final Quest 3 installation and physical
> acceptance pass.

> **Historical baseline note:** earlier development builds used a known A1 geometric
> fixture and, unless an approved asset is supplied, a runtime-generated non-art
> reference. Version `0.1.2` passed a limited Quest passthrough/controller/Clear
> View smoke run, but physical registration remains unverified. Version `0.1.3`
> source adds a guided capture route and rights-cleared Resources asset slot; it
> remains unaccepted until its build and physical registration gates pass. The
> prepared fixture must not be recorded as evidence of manual Set Ground.

## Purpose

Demo Mode proves the real Groundglass workflow in a repeatable competition sequence. It is part of the production Quest application and uses the same commands, state, rendering, persistence, and safety policies as ordinary work.

It is not:

- a separate product;
- a prerecorded interaction disguised as a live feature;
- a scene with privileged fake registration;
- proof that iPhone or glasses applications exist;
- dependent on network access;
- allowed to bypass Clear View or tracking validation.

## Demo proposition

The sequence should make one idea legible:

> Set the ground. Pin the view. Lift the veil. Change instruments when needed. Return to independent work.

The visual conclusion is the artist working through untreated passthrough with the assistance gone.

## Demonstration environment

Use a controlled indoor, ground-level space with:

- a clear Quest boundary and unobstructed floor;
- stable, diffuse lighting;
- no public traffic, ladders, scaffold, sharp obstacles, or wet floor;
- a flat page or canvas with four dry corner marks;
- a prepared flat wall or safe freestanding mural panel;
- an approximately 1.8 by 1.2 metre marked mural ground, adjusted to the actual venue;
- four durable register marks and a 3 by 2 section grid;
- one clearly marked observation position;
- a nearby operator who does not enter the artist's movement path;
- a clean physical-work state that can be reset between takes.

The artist invokes Clear View before changing position. The demo does not suggest walking with a visually dense overlay.

## Demo assets

An approved Frozen reference may be supplied at
`Assets/Resources/GroundglassAtelier/DemoReference.png`. Record its creator,
permission, checksum, resolution, colour space, and orientation. If it is absent,
the application deliberately falls back to the labelled neutral calibration
reference; it must not be presented as an artist-selected reference.

The current source uses the bundled Frozen reference
`Assets/Resources/GroundglassAtelier/DemoReference.jpeg`:

- creator: **owner-provided photograph**;
- subject: national-park landscape behind the owner’s home;
- source file supplied: `C:/Users/61406/OneDrive/Desktop/0.jpg` on 22 July 2026;
- permission: owner-approved for this prototype and judging review; do not redistribute outside that scope without the owner’s permission;
- SHA-256: `94F2C49C9D4FE2FFD4F7A5D3C694F9634CFC9F181ACCF24BF64189B5E902ECA8`;
- stored dimensions: 1627 × 1220 pixels, landscape;
- runtime label: **Owner landscape / National Park — Frozen reference**;
- physical room-test preset: **A2 portrait, 420 × 594 mm**;
- no image data is sent to the Guide or any network service.

The earlier placeholder is no longer part of the active runtime Study or the judging packet.

The image is used as an optical reference inside the product, not sold as an
unmodified standalone image or compiled into a competing image service.

The immutable Demo Study contains:

- a rights-cleared, owner-approved reference;
- a rights-cleared, artist-created mural cartoon;
- source labels that visibly say **Demo reference**;
- a known crop, horizon, mirror state, and composition;
- conservative Lucida defaults;
- an optional Obscura horizon, central axis, and simple grid;
- a restrained five-value Claude preset;
- a 30-second Veil and short Show Study pulse;
- full mural dimensions, 3 by 2 sections, baseline, plumb line, and register marks;
- one saved observation mark;
- one local observational fallback prompt;
- no generated artwork.

Asset provenance, permissions, checksum, resolution, colour space, and expected orientation must be recorded before submission.

## Demo state

DemoDirector owns:

- an immutable DemoStudyTemplate;
- a disposable working copy;
- the current step and deterministic sequence version;
- transient input, UI, fade, pulse, and guide state;
- preflight results;
- a saved DemoCalibration only for the exact Quest and ground;
- last verification time and confidence;
- optional network readiness;
- recording/casting readiness.

A saved calibration is a convenience. It is not blindly trusted. Preflight asks the presenter to verify the physical corner or register marks. Failed verification opens Quick Register.

## Preflight

Run preflight before the audience or capture session.

### Required

- correct signed build and checksum;
- recorded Quest model, OS/runtime, application, Unity, and package versions;
- sufficient battery and thermal headroom;
- passthrough active;
- six-degree-of-freedom tracking valid;
- both baseline controllers connected and mapped;
- Clear View input verified;
- Demo assets present and checksums valid;
- Study template parses;
- shaders and materials warmed;
- physical ground and register marks match expected dimensions;
- local calibration either verified or rebuilt;
- reference and overlays are visible at restrained opacity;
- target 72 Hz mode active and representative frame budget acceptable;
- audio status and haptic confirmation checked;
- local fallback available;
- recording or casting path checked;
- enough storage for capture;
- Reset returns to untreated passthrough.

### Optional

- network available;
- GPT service healthy;
- casting receiver ready;
- hand tracking available for a nonessential moment.

Failure of an optional item does not block the core demonstration.

### Stop conditions

Do not continue the precise spatial sequence when:

- tracking is low confidence or invalid;
- the physical surface has moved;
- calibration marks do not agree;
- a controller needed for the rehearsed safety path is absent;
- frame rate shows sustained instability;
- the artist or operator cannot maintain a clear movement path.

Enter Clear View, preserve the Study, and run the named fallback.

## Presenter controls

Demo controls are available through a discreet operator panel and controller mapping:

- Next;
- Previous;
- Pause;
- Reset;
- Enter Clear View;
- Restore Assistance;
- Quick Register;
- skip optional GPT;
- force Local observational fallback.

Next and Previous invoke ordinary application commands. They do not set renderer properties directly. Previous restores a defined product state rather than attempting to reverse arbitrary physical actions.

## Deterministic sequence

| Step | Presenter action | What the audience sees | Verification or fallback |
| --- | --- | --- | --- |
| 0. Reset | Invoke Reset | Untreated passthrough, quiet title, Clear View available | If any overlay remains, stop; reset is invalid |
| 1. Choose Instrument | Open the instrument sheet | Quest source implementation with device test pending; iPhone and glasses honestly Planned; direct work available | Do not change this to Functional prototype until physical acceptance |
| 2. Load Study | Select the bundled asset | Source badge reads Demo reference | Missing asset blocks the scripted sequence |
| 3. Pin View | Confirm crop and horizon | Stable chosen view with explicit source state | No source updates without deliberate replacement |
| 4. Set Ground | Verify or touch four marks | Boundary follows the real page/canvas | Failed saved calibration opens Quick Register |
| 5. Register | Align and lock | Reference sits on canonical ground; restrained haptic tick | Manual correction remains available |
| 6. Lucida | Enable Lucida | Low-opacity reference supports placement and landmarks | Surface and hand remain readable |
| 7. Obscura | Enable optional guides | Frame, horizon, axis, and grid appear independently | Presenter hides one guide to show control |
| 8. Claude | Enable Claude | Pinned reference settles into restrained value groups | Passthrough visibly remains untreated |
| 9. Combine | Show selected layers | Lucida/Claude raster plus sparse guides | Density cap explanation if needed |
| 10. Nominate Veil | Choose 30 seconds | Target and duration are visible briefly | No timing starts until confirmation |
| 11. Lift Veil | Begin fade | Assistance recedes smoothly without drifting | Pause/reverse may be demonstrated only if rehearsed |
| 12. Direct work | Continue after zero opacity | Real surface and environment only | Registration remains stored |
| 13. Show Study | Hold, release, then pulse | Remembered Study returns briefly and recedes | No ground movement |
| 14. Clear View | Invoke safety control | All overlays and nonessential UI disappear by next frame | Must latch until explicit restore |
| 15. Mural overview | Move only in Clear View, verify position, restore | Whole cartoon and 3 by 2 overview on prepared wall | Quick Register if wall check fails |
| 16. Local section | Choose B2 | B2 appears at working scale with optional neighbour edges | Whole-view inset identifies location |
| 17. Return to Mark | Shift slightly, request guidance | Brief factual direction disappears when recovered | No aesthetic advice |
| 18. Guide | Ask one observation | GPT response if verified; otherwise labelled local fallback | Core sequence never waits on network |
| 19. Finish | Lift Veil or Clear View | Artist resumes independent work | Closing statement follows |

The exact sequence version is stored with rehearsal logs so a last-minute build cannot silently change timing.

## Mode demonstration details

### Lucida

Use a sparse reference with identifiable landmarks. Start near 25 percent opacity. Adjust one landmark or scale control only if it is reliable and visually legible in the video.

### Obscura

Show a horizon, central axis, and proportional grid. Hide one independently to prove guides are optional. Avoid presenting the grid as a correct composition.

### Claude

Use the five-value setting and a restrained monochrome or warm/cool moderation. Include a clear caption:

> Claude Glass acts on the pinned Study. The direct Quest view remains untreated passthrough.

Do not frame this as a live camera filter.

## Mural demonstration

The wall demonstration must make global-to-local continuity clear:

1. show the complete cartoon lightly;
2. identify section B2 in the overview;
3. enter Clear View;
4. move safely closer;
5. confirm or recover the marked position;
6. restore B2 at working scale;
7. reveal adjacent edges briefly;
8. show baseline, plumb line, or register marks;
9. use Show Study;
10. return to direct work.

The product does not generate the cartoon. Video narration states that it was created by the artist.

## Guide demonstration

The scripted request should be observational and answerable from structured Study state, for example:

> Would you like to compare the horizon with the saved view?

or:

> Can you identify the largest connected dark mass before showing the five-value study?

If online:

- show a small **GPT-5.6** source label;
- display one concise validated response;
- do not send a camera image;
- do not let the response interrupt the fade.

If offline or invalid:

- switch immediately to deterministic rules;
- show **Local observational fallback**;
- never imply the result came from GPT.

## Reset contract

Reset is idempotent. Invoking it once or repeatedly produces the same safe start:

- cancel Veil timing, pulse, hold, guide request, and pending animation;
- set effective layer opacity to zero;
- enter untreated passthrough;
- close transient tools and explanations;
- silence guide output;
- clear active mural section and Return to Mark guidance;
- release registration edit handles;
- restore baseline controller mapping;
- replace the working Study with a fresh copy of the immutable template;
- clear unsaved demo-only notes;
- preserve only a validated DemoCalibration;
- show the Demo reference label when the Study is loaded again;
- keep Clear View available.

Reset must not delete ordinary user Studies or global application settings.

## Fallback ladder

Use the smallest honest fallback:

1. **GPT unavailable:** use labelled local observation.
2. **Saved calibration invalid:** run Quick Register.
3. **Automatic surface help unavailable:** use controller-tip marks.
4. **Depth/occlusion unavailable:** lower opacity and use sparse guides.
5. **Casting unavailable:** record on device.
6. **On-device recording unavailable:** use rehearsed external camera and display a verified captured POV separately.
7. **Optional hand tracking unavailable:** use controllers.
8. **Tracking unstable:** Clear View, stop movement, restore tracking, verify, or end the precise overlay portion.

There is no fallback that presents a prerecorded fake as live.

## Rehearsal gate

The demonstration is accepted only after:

- one clean install rehearsal;
- one sleep/resume and tracking-loss recovery rehearsal;
- one forced offline guide rehearsal;
- one Quick Register rehearsal;
- one recording/casting failure rehearsal;
- one 30-minute performance and thermal soak;
- three consecutive complete cold-start runs with no manual state repair outside the documented sequence.

Record build checksum, device/runtime, operator, surface, start/end time, pass/fail, fallback used, and observations for each run.

## Presenter language

Use:

- “manual spatial registration” during Set Ground;
- “the pinned Study” for Claude;
- “planned” for iPhone and glasses;
- “direct passthrough” for the environmental view;
- “local observational fallback” when offline.

Avoid:

- “automatic anchoring” when corners were touched manually;
- “live Claude filter”;
- “supported glasses” without a tested model;
- “AI improves the composition”;
- “the correct proportion” or “the correct painting.”
