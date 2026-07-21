# Groundglass Atelier MVP Audit

Audit date: 21 July 2026  
Repository: `groundglass-atelier`  
Audit scope: current source plus existing local build, test, and Quest smoke evidence  

## Current-source addendum — 22 July 2026

The source tree has advanced beyond the 21 July baseline described below. Current source is `0.1.16` (Android version code `17`); the last installed Quest build is `0.1.15` (version code `16`). The current source includes EB Garamond SDF typography, the atelier palette and ruled divider, owner-provided landscape Study, Instrument Notes, adaptive mural guidance, rectangular-corner snapping, bounded placement scaling, fixed-placement state, Veil, Show Study, Clear View, placement editing, and recovery paths.

Use [RELEASE_READINESS.md](RELEASE_READINESS.md) and [JUDGING_COMMITTEE_GUIDE.md](JUDGING_COMMITTEE_GUIDE.md) for the current handoff. The feature table and implementation notes in this audit are retained as the original baseline record; they should not be read as a claim that the current source still lacks every item marked missing in that earlier snapshot.

## Evidence boundary

The current compiled and device-smoked artifact is development build `0.1.4` (version code 5). It passed 53/53 Unity EditMode tests, built from a clean player cache, installed over `0.1.3`, launched into a focused OpenXR session, and completed a limited Quest 3 smoke route covering passthrough, safety entry, Tools, upright Bailey Zindel Study display, A2 portrait Set Ground entry, visible controller probe, cancel, and explicit restore.

The APK is 98,241,520 bytes, is validly APK Signature Scheme v2 debug-signed, and has SHA-256 `D6595440F1D78365DF75AEEA89AEFF199C932F7E5D7FD7D08241E7F642C1DB28`. Unity imported the Study as an sRGB, non-readable, mipmapped texture with a 2048-pixel Android/default ceiling. This is baseline smoke evidence, not complete placement or registration acceptance.

The verified source is preserved in local Git commit `811d6f4` (`Establish verified Groundglass Atelier 0.1.4 baseline`). Generated Unity state, build products, local credentials, and APKs are excluded from the baseline.

### Post-audit implementation update — 21 July 2026

The first foundation batch now adds an engine-independent four-state session model and an editable Study-placement model. The models cover Threshold → Study Cabinet → Placement → Working View, Clear View restoration, placement edit/cancel, Begin Again, tracking-interruption state preservation, aspect-preserving move/scale/rotate, Fix Position, reopening, whole-image fit, and return-to-working-area recovery.

All 64 Unity EditMode tests now pass, including the 11 new session and placement tests, with zero C# compiler errors or warnings. Source validation and 10/10 Atelier Guide policy tests also pass. The resulting v2 debug-signed APK is 98,293,516 bytes with SHA-256 `DFEF013555CA5EBC7B4660377134C78C1051C32A43909A0B1ABC51F63BDA12A0`. These features remain **Partially working** because they have not yet been wired into presentation/input or exercised on Quest.

## 1. Current-build summary

The current working application is a code-bootstrapped Quest rehearsal, not yet the requested MVP. An intentionally empty scene creates the complete runtime hierarchy at startup. It provides compositor passthrough, a bundled Study texture, prepared or manually captured rectangular ground registration, several optical display modes, Veil, Show Study, Clear View, controller input, and tracking-safety gates.

The strongest parts are the deterministic visibility state, explicit Clear View latch, controller-tip four-corner solver, failure-first tracking policy, optical compositor, and automated domain tests. Editable placement and the four-state journey now have tested pure-C# foundations but are not wired to the runtime. There is still no visible Study Cabinet and no runtime local-image import.

## 2. Detected technology stack

| Area | Detected state | Classification |
| --- | --- | --- |
| Unity | `6000.3.17f1` | Working for current build |
| Render pipeline | Built-in Render Pipeline, forward/mobile forward, linear colour | Working |
| Graphics API | Vulkan only on Android | Working for current build |
| Quality | Quest profile, 2× MSAA, no v-sync, streaming mipmaps | Partially verified |
| Scripting | IL2CPP, ARM64 only, incremental GC, managed stripping level 1 | Working for current build |
| Android | min SDK 32, resolved target SDK 36, application ID `com.groundglass.atelier` | Working for current build |
| Input | Input System 1.19.0 plus direct `UnityEngine.XR.InputDevices` polling | Working, bespoke |
| XR management | XR Management 4.5.4 with Android OpenXR loader | Working for current build |
| OpenXR | OpenXR 1.16.1 | Working for current build |
| Meta XR | Meta OpenXR 2.5.1; no Oculus Integration/Meta XR SDK package | Working for selected features |
| AR | AR Foundation 6.5.0; Meta AR camera/session enabled | Partially working |
| Composition layers | Package 2.4.0 and OpenXR feature enabled, but no runtime composition-layer component usage found | Mocked/configured only |
| Tests | Unity Test Framework 1.6.0; 64/64 current EditMode tests passed | Working locally |
| Optional service | Local Node service boundary for GPT-5.6 observations; runtime client disabled by configuration | Deferred/optional |

Enabled Android OpenXR features are Meta Quest Support, Meta Session, Meta Camera, OpenXR Composition Layers, OpenXR lifecycle, Oculus Touch, and Meta Quest Touch Plus. AR planes, raycasts, anchors, meshes, occlusion, hands, eye gaze, foveation, Space Warp, runtime debugger, and mock runtime are disabled.

The generated `0.1.4` manifest requests `INTERNET`, OpenXR, Vulkan, VR head tracking, and required Quest passthrough. No raw-camera permission is present. The Internet permission exists because the optional online client is compiled even though its configuration is disabled; the MVP should determine whether it can be removed.

## 3. Scene, hierarchy, prefabs, and assets

One scene is enabled: `Assets/GroundglassAtelier/Presentation/Scenes/GroundglassAtelier.unity`. It contains only Unity scene settings and no authored GameObjects.

`GroundglassRuntimeBootstrap` creates this effective hierarchy:

```text
Groundglass Atelier Runtime (DontDestroyOnLoad)
├─ XR Origin
│  └─ Camera Offset
│     └─ XR Camera
├─ AR Session
├─ Registered Ground
│  ├─ Pinned Optical Reference
│  ├─ Obscura Guides
│  └─ Mural Sections
└─ Quiet Status View (reparented to XR Camera)
```

The host also owns the application controller, registration-safety bridge, optional Guide client, Demo director, four-corner capture controller, instrument chooser, and direct Quest controller router.

No prefabs, UXML, USS, Input Actions asset, TTF, or OTF files are present. All UI, meshes, materials, and bindings are generated in code. The only current Study raster is `Assets/Resources/GroundglassAtelier/DemoReference.jpeg`.

## 4. Functional audit

| Feature | Status | Evidence and gap |
| --- | --- | --- |
| Quest launch | Working | `0.1.3` installed and launched on Quest 3 |
| Passthrough | Partially working | Observed once; lifecycle, timeout, and performance acceptance pending |
| Threshold | Partially working | Safety/Clear View card exists, but requested title, quotation, and Enter the Atelier flow do not |
| Study Cabinet | Partially working | Session state and transitions exist in tested pure C#; no runtime cabinet, cards, or explicit demonstration-study choice |
| Bundled demonstration Study | Working, limited evidence | Licensed `0.1.4` asset imported, built, loaded upright, and was observed on Quest 3 |
| Local image import | Missing | No file picker, SAF integration, decoder workflow, validation, or import recovery |
| Image orientation | Partially working | Quarter-turn shader path and test exist in unbuilt source; no EXIF parser or user correction UI |
| Surface detection | Missing | AR plane/raycast features are disabled; view source reports no surfaces |
| Defined physical ground | Partially working | Four-corner controller-tip workflow exists; only first corner/undo/cancel were device-smoked |
| Ground solve | Working in tests | Rectangle, planarity, winding, and dimension validation are unit-tested |
| Study placement | Partially working | Aspect-preserving placement model and safe whole-image fit exist; runtime still maps the Study directly to the registered ground |
| Move Study | Partially working | Tested placement operation exists; no runtime command or interaction yet |
| Scale Study | Partially working | Tested uniform scaling with safe limits exists; no runtime command or interaction yet |
| Rotate Study | Partially working | Tested normalized rotation exists; no runtime command or interaction yet |
| Preserve aspect ratio | Working in renderer | Aspect-fill UV calculation avoids stretching, but is not an editable placement constraint |
| Fix Position | Partially working | Tested fixed/editable placement state prevents mutation; runtime integration is missing |
| Prevent accidental movement | Unknown | No placement manipulation exists to lock |
| Reopen/edit placement | Partially working | Tested Working View → Placement and cancel-to-fixed-state transitions exist; runtime integration is missing |
| Begin Again | Partially working | Ground capture and the placement model can reset; no unified runtime control yet |
| Cancel | Partially working | Four-corner capture supports cancel/undo; other incomplete actions do not exist |
| Veil engine | Working in automated tests | Deterministic fade, pause, resume, reverse, nominated value, and Clear View separation |
| Veil control UX | Partially working | Controller sticks/clicks work in code; no visible quiet slider and limited device evidence |
| Show Study | Partially working | Right-trigger hold/release and pulse paths exist; device behaviour and disconnect recovery unverified |
| Clear View | Working, limited evidence | B/left-grip clear and explicit A/left-trigger restore were observed |
| Working View | Partially working | Interface withdraws, but retains a large re-entry cue panel rather than the smallest affordance |
| Tracking-loss safety | Partially working | Precise overlays hide and latch; recovery is conservative and not fully device-tested |
| Pause/focus recovery | Partially working | Registration is invalidated on resume/focus; Study pixels remain in memory but session continuity is not persisted |
| Out-of-view placement recovery | Partially working | Model detects unusable placement and restores the fitted editable position; no runtime prompt/action yet |
| Session Study retention | Partially working | Bundled texture remains in memory; Study repository is not wired to runtime |
| Persistent anchoring | Missing | No anchors; each session requires registration |
| Study persistence | Mocked/isolated | Domain codecs and atomic repositories pass tests but are not used by the app |
| Controller input | Working, limited evidence | Direct polling is the active path; physical A/B/X/Y mapping was smoke-tested |
| Controller rays/selection | Missing | No ray interactor or spatial UI selection system |
| Hand tracking | Missing | OpenXR hand features are disabled and view source declares no hands |
| Haptics | Partially working | Accepted-corner pulse exists; ergonomic/device acceptance pending |
| Optical compositor | Partially working | Lucida/Claude raster shader and guide meshes exist; device distinctions and visual quality unaccepted |
| Design system | Missing | Palette constants exist, but no reusable atelier component system or design-system document |
| Typography | Missing | Runtime uses built-in legacy `TextMesh` default font; EB Garamond is not bundled or assigned |
| Error copy | Partially working | Tracking/registration messages are calm in places, but debug/status terminology remains visible |
| Online Guide | Mocked/disabled | Safe client/server boundary exists; not needed for MVP and should remain out of the critical path |
| Mural workflow | Mocked | Grid fixture exists but is outside the requested smallest MVP |

## 5. UI and interaction audit

The active UI is one head-locked black mesh panel using legacy `TextMesh`. It exposes Demo step text, passthrough/tracking/ground diagnostics, controller legends, and a text-only Tools list. This is legible enough for engineering smoke tests but reads as a debug/demo console rather than an atelier instrument.

The current title is all caps and the menu uses generic `TOOLS`. There are no buttons, sliders, focus states, disabled states, spatial hit targets, pointer feedback, component prefabs, or accessibility sizing rules. The requested four-state product model is absent; instead, A/X advance and reverse a 17-step demonstration sequence while Y opens an optical-tool chooser.

The current primary input path should be preserved initially: Quest Touch controllers using direct XR feature polling. The unused `ControllerActionRouter` requires InputAction references that are not authored, and the `XrControllerFallbackRouter` is not instantiated. Maintaining either as a second primary path now would increase risk.

## 6. Build, warnings, and missing-reference audit

- Last successful Unity build: `0.1.4` foundation build, debug, ARM64 IL2CPP, 98,293,516 bytes.
- Last Unity test result: 64/64 passed, zero skipped or failed, with zero C# compiler errors or warnings.
- Current uninstalled APK SHA-256: `DFEF013555CA5EBC7B4660377134C78C1051C32A43909A0B1ABC51F63BDA12A0`.
- Source/Guide policy validation: 10/10 passed after the latest edits.
- No C# compiler warning or error was found in the last build log.
- OpenXR emitted three optional recommendations: migrate from `OpenXR.Input.PoseControl`, consider `StickControl`, and set latency optimisation to Prioritize Input Polling.
- Editor logs contain non-fatal Unity licensing and D3D12 diagnostic messages. These did not prevent the external desktop build.
- No scene or prefab missing-script reference can exist in the authored scene because it contains no GameObjects; no missing GUID/reference warning was found in the build log.
- The demonstration JPEG imported successfully with sRGB, mipmaps, no CPU readability, and a 2048-pixel texture ceiling.
- `BuildOptions.CleanBuildCache` is now build-verified; it removed the prior incremental native-library padding.
- The external launcher hard-codes the local Unity installation path and dated APK filename. The main build script accepts an override, but reproducibility should not depend on one user's exact machine path.
- The project is categorised as an Android game and uses Unity's default splash/icon configuration. These are placeholder product settings.
- No release keystore is configured; builds are debug signed.
- A local Git rollback baseline exists at `811d6f4`; there is still no selected software licence.

## 7. Existing systems to preserve

1. `VeilController` and its tests.
2. `GroundglassAppController` visibility and safety gates, extended rather than replaced.
3. `QuestTrackingSafetyMonitor`, tracking-origin invalidation, and explicit Clear View latch.
4. Four-corner capture sampling, undo/cancel, marker feedback, solver, and validation.
5. The optical raster shader and `RegisteredGroundVisual`, adding placement parameters without rewriting rendering.
6. The bundled owner-provided national-park Study and provenance record.
7. Direct Quest controller polling as the MVP's single primary input route.
8. Empty-scene runtime bootstrap for the first implementation batches; authored prefabs can be introduced incrementally without converting the whole scene at once.
9. Domain persistence codecs/repositories as future session-state infrastructure, after runtime placement is stable.
10. Existing source validation, Unity tests, and external build launcher.

## 8. Fragile, incomplete, and deferred systems

Fragile: runtime-only hierarchy, legacy TextMesh UI, hard-coded dimensions/positions, direct button mapping, conservative lifecycle invalidation, and a large source image whose imported 2048-pixel ceiling still needs performance acceptance.

Incomplete: threshold, cabinet, editable placement, Fix Position, placement lock, edit/re-entry, recovery to visible bounds, session persistence wiring, typography, reusable controls, and full device acceptance.

Defer for this MVP: local import unless a narrowly tested Android picker can be added after the bundled workflow passes; hands; plane detection; anchors; mural tools; online GPT; extra optical modes in the main flow; cross-device features; automatic surface understanding; broad settings; accounts; analytics.

## 9. Proposed MVP architecture

Add a small explicit product state machine above the preserved runtime:

```text
Threshold → Study Cabinet → Placement → Working View
                         ↘ cancel/return ↗
Working View → Edit Placement → Placement
Any spatial state → Tracking Safe Hold → prior state or Begin Again
```

Keep ground registration and Study placement separate:

- Ground registration defines the physical A2 plane.
- Study placement stores a 2D translation, uniform scale, and in-plane rotation within that plane.
- `RegisteredGroundVisual` consumes both without changing the ground transform.
- Fix Position locks placement input but not visibility controls.
- Begin Again restores a safe, visible default Study transform.
- Clear View affects visibility/UI only and never placement.

Introduce one session model owned by the runtime with current Study, placement draft, fixed placement, Veil value, product state, and recovery snapshot. Persist only after the in-memory flow is reliable.

Use controller-focused world-space controls with large targets and deliberate press confirmation. Avoid introducing XR Interaction Toolkit unless repository evidence demonstrates a compelling need; it is not currently installed.

## 10. Ordered implementation tasks

1. **Completed:** build `0.1.4` cleanly; import the JPEG and record the warnings, tests, APK hash, and baseline device smoke.
2. Establish the first Git baseline, then add the four-state MVP state machine and transition tests while preserving the Demo path behind a development-only entry.
3. Add an in-memory Study session using the bundled demonstration Study.
4. Add editable 2D placement parameters and renderer application.
5. Add controller coarse/fine move, uniform scale, and rotate with safe bounds.
6. Add Fix Position, lock, edit placement, Begin Again, and cancel snapshot restoration.
7. Integrate existing Veil, Show Study hold/release, Clear View, and re-entry into Working View.
8. Add recovery for tracking loss, off-screen/invalid transforms, controller loss, pause/focus, and accidental dismissal.
9. Create the minimum reusable atelier component family and EB Garamond font setup.
10. Apply Threshold, Study Cabinet, Placement, and Working View visual/language system.
11. Wire active-session persistence only if it does not destabilise placement.
12. Update README, create `GROUNDGLASS_DESIGN_SYSTEM.md`, and create `GROUNDGLASS_MVP_TEST_PLAN.md`.
13. Build, install, and run the eight required device scenarios plus a ten-minute drawing session.

## 11. Files likely to change

- `unity/Assets/GroundglassAtelier/Presentation/Runtime/GroundglassRuntimeBootstrap.cs`
- `unity/Assets/GroundglassAtelier/Presentation/Runtime/GroundglassAppController.cs`
- `unity/Assets/GroundglassAtelier/Presentation/Runtime/MinimalStatusView.cs` (incrementally replaced or reduced)
- `unity/Assets/GroundglassAtelier/Demo/QuestDemoControls.cs`
- `unity/Assets/GroundglassAtelier/Presentation/Rendering/RegisteredGroundVisual.cs`
- `unity/Assets/GroundglassAtelier/Resources/Shaders/OpticalComposite.shader`
- `unity/Assets/GroundglassAtelier/Ports/Input/AtelierCommands.cs`
- runtime and domain test files
- Android/build validation and launcher scripts
- `README.md`, `docs/DEMO.md`, `docs/TESTING.md`, and capability/status documentation

## 12. New files likely to be created

- `GROUNDGLASS_DESIGN_SYSTEM.md`
- `GROUNDGLASS_MVP_TEST_PLAN.md`
- product-state/session controller and tests
- Study placement model/controller and tests
- recovery policy/controller and tests
- atelier theme, typography, component, and spatial-control scripts
- EB Garamond font asset(s), licence/provenance record, and Unity metadata
- a small set of shallow reusable prefabs only after their runtime behaviour is proven

## 13. Risks and assumptions

Risks:

- A portrait A2 physical ground and landscape Study require an explicit fit/crop decision; current aspect-fill crops the Study's sides.
- Large world-space text/panels can dominate the visual field and defeat the product's purpose.
- Direct controller polling is reliable but can become difficult to maintain if too many mode-dependent bindings are added.
- Registration has not passed a complete four-corner physical test; placement polish cannot compensate for spatial inaccuracy.
- The current 7360 × 4912 JPEG may import too large for Quest memory/performance without Android texture settings.
- No Git history means broad edits are unusually risky until a baseline commit exists.
- Lifecycle safety currently favours recapture over continuity; relaxing it without evidence could show stale guidance.

Assumptions:

- Quest Touch controllers remain the sole required input for the MVP.
- The framed A2 portrait work is the temporary physical registration surface; the owner-provided national-park landscape is the separate Study.
- The bundled Study is sufficient for the first accepted workflow; import may be deferred.
- The physical surface is flat, stationary, accessible at all four Study-area corners, and safe to touch with the controller probe.
- Clear View safety behaviour must never be weakened for visual polish.

## 14. Human decisions required

Only two decisions materially affect the first implementation batch:

1. **Landscape Study on portrait A2:** preserve the whole Study with quiet letterboxing, or fill the A2 ground by cropping the left and right edges? Recommendation: preserve the whole Study by default; cropping should be an explicit later adjustment.
2. **Repository baseline:** completed at local commit `811d6f4` before implementation.

The software/content repository licence and final competition rules remain required before external distribution, but they do not block the first local implementation batch.

## 15. Estimated scope and first batch

| Task | Relative scope |
| --- | --- |
| Clean `0.1.4` import/build/evidence and Git baseline | Small |
| Product state machine and bundled Study session | Medium |
| Move/scale/rotate/fix/edit placement | Large |
| Veil/Show Study/Clear View integration | Medium, because core logic exists |
| Recovery and lifecycle behaviour | Medium to large |
| Reusable atelier UI and EB Garamond | Medium |
| Local image import | Medium to large and deferrable |
| Documentation and manual test plan | Small to medium |
| Device acceptance and ten-minute drawing session | Large in elapsed test effort |

First foundation batch completed in source:

1. Created the first Git baseline from the verified `0.1.4` source and evidence.
2. Added the product-state/session skeleton and placement data model with automated tests; no new visual framework was introduced.

The next smallest batch is to connect these models to the existing runtime with the bundled Study and controller input, retaining the current XR, rendering, Veil, and safety systems.
