# Groundglass Atelier release readiness

Review date: 22 July 2026  
Target: Meta Quest 3  
Current source: `0.1.16`, Android version code `17`  
Last installed device build: `0.1.15`, Android version code `16`

This page is the short handoff for a competition build. It distinguishes what is ready in source from what still requires one final Quest session.

## Ready in source

- EB Garamond SDF typography and the restrained atelier palette are assigned to the runtime panel.
- Tools, Instrument Notes, adaptive mural-grid explanation, enlarged text targets, and the modest left panel offset are implemented.
- The owner-provided national-park landscape is the only active demonstration Study.
- The former stock placeholder is removed from the active project and has no remaining Unity runtime identifier.
- Four-corner rectangular snapping, placement bounds, aspect-preserving scale, and fixed-placement state are covered by tests.
- Veil, Show Study, Clear View, placement editing, Begin Again, cancellation, and tracking-safety state paths are preserved.
- Historical reference images are not bundled; the museum shelf contains source records and rights notes only.

## Automated checks

Run from the repository root:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools/validate-source.ps1 -NodePath 'C:\Users\61406\.cache\codex-runtimes\codex-primary-runtime\dependencies\node\bin\node.exe'
```

Current result: 17 JSON/assembly-definition checks, 11 required-document checks, and 10/10 Guide policy tests passed. `git diff --check` is clean apart from normal line-ending warnings.

Unity EditMode tests should be run through `tools/build-quest.ps1` before promoting the APK. The project requires Unity `6000.3.17f1` with Android Build Support, SDK/NDK, OpenJDK and IL2CPP.

## Final device gate

Build and install `0.1.16` only after the Quest has charged:

1. Run the external launcher or `tools/build-quest.ps1` with the exact Unity path.
2. Record the APK size, SHA-256, test XML and build log under `artifacts/`.
3. Install the resulting ARM64 debug APK on the owner's Quest 3.
4. Run the scenarios in `GROUNDGLASS_MVP_TEST_PLAN.md`, prioritising placement, Veil, Show Study, Clear View, placement editing, recovery, and the ten-minute drawing session.
5. Capture one clean progress image or short recording only if it does not interrupt the drawing test.

## Do not overclaim

The latest source is not yet device-accepted. Do not describe complete placement accuracy, tracking-loss recovery, frame timing, thermal behaviour, or a ten-minute drawing session as passed until they are observed on the installed `0.1.16` build. The competition build remains debug-signed unless a release keystore is supplied and documented.

## Review order

Start with [JUDGING_COMMITTEE_GUIDE.md](JUDGING_COMMITTEE_GUIDE.md), then use [GROUNDGLASS_MVP_TEST_PLAN.md](GROUNDGLASS_MVP_TEST_PLAN.md) for the physical route. The design rationale is in [GROUNDGLASS_DESIGN_SYSTEM.md](GROUNDGLASS_DESIGN_SYSTEM.md); provenance and rights boundaries are in [docs/DEMO.md](docs/DEMO.md) and [docs/reference/museum/README.md](docs/reference/museum/README.md).
