# Groundglass Atelier MVP test plan

This is the short, judge-facing acceptance route. The full technical test record is in [docs/TESTING.md](docs/TESTING.md).

## Preconditions

- Meta Quest 3 is charged and tracking is stable.
- Quest controllers are paired and the left/right hands are correctly identified.
- The installed build, version code and SHA-256 checksum are recorded; the final source target is `0.1.16` / version code `17`.
- The supplied owner-provided national-park Study is available.
- The artist has a safe physical drawing surface.

## Test 1 — first entry

1. Launch the app.
2. Enter the Atelier.
3. Open Tools.
4. Choose the demonstration Study or Place Study.

**Pass:** the user reaches the Study/Placement route without an account, loading spectacle or terminology confusion.

## Test 2 — placement

1. Move the Study with the right stick.
2. Scale and rotate with the left stick.
3. Use right grip for fine adjustment.
4. Choose Fix Position.
5. Move the head and controllers normally.

**Pass:** the Study remains registered, preserves its aspect ratio, and cannot be moved accidentally after fixing.

## Test 3 — Veil

1. Adjust Veil from strong visibility to faint visibility.
2. Return to the earlier setting.

**Pass:** visibility changes smoothly, reversibly and without flicker, colour jump or registration drift.

## Test 4 — Show Study

1. Hold the right trigger to reveal the Study.
2. Release it.

**Pass:** the Study returns to its prior Veil state; placement is unchanged.

## Test 5 — Clear View

1. Press B or left grip.
2. Work for several minutes.
3. Press A or left trigger to restore.

**Pass:** non-essential interface withdraws, placement and session state survive, and restoration is obvious.

## Test 6 — edit placement

1. Reopen Tools with Y.
2. Choose Revise Study Placement.
3. Make a small correction.
4. Fix Position again.

**Pass:** revision does not require starting over and cancellation preserves the previous fixed position.

## Test 7 — recovery

1. Deliberately move or scale the Study poorly.
2. Use Begin Again or cancel.
3. If safe, interrupt tracking and restore it.
4. Dismiss and restore the controls.

**Pass:** the user receives a calm, recoverable path without restarting the application or losing the active Study.

## Test 8 — historical and grid orientation

1. Open Tools and focus Camera Obscura, Camera Lucida, Claude Glass and Mural Mapping.
2. Press X when X Notes is shown.
3. Read the period, definition, setting and source.
4. On a portrait ground, inspect the Mural 2 × 3 arrangement; on a landscape ground, inspect 3 × 2.

**Pass:** the notes are legible and the grid rationale is understandable without prior specialist knowledge.

## Test 9 — real drawing session

Complete a ten-minute observational or proportional drawing task.

Observe:

- whether controls interrupt attention;
- whether text is legible;
- whether placement drifts;
- whether interaction causes fatigue;
- whether the artist searches for controls;
- whether the Study dominates excessively;
- whether the interface truly recedes.

**Primary question:** can an artist complete a short drawing study without the application repeatedly interrupting the act of looking?

## Result record

Record build version, Quest model/runtime, ground orientation, study used, pass/fail for each test, notable recovery behaviour, and unresolved issues. A test is not “device accepted” from source code or editor simulation alone.
