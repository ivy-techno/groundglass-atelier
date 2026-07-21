# Groundglass Atelier Design System

Groundglass Atelier is a contemporary optical instrument for artists. Its interface establishes the Study, supports observation, and then withdraws. Classical character comes from proportion, restraint, language, hierarchy, and material colour—not historical ornament.

## Typography

EB Garamond is the primary face for titles, headings, controls, instructions, values, warnings, and captions. The repository bundles the Regular and Medium static faces under the SIL Open Font License 1.1. Runtime text uses TextMesh Pro signed-distance-field atlases generated from those source fonts for stable Quest legibility.

Hierarchy:

| Role | Treatment |
| --- | --- |
| Project title | EB Garamond Medium, title case |
| Mode title | EB Garamond Medium, title case |
| Control label | EB Garamond Regular, title case |
| Instruction | EB Garamond Regular, sentence case |
| Status | EB Garamond Regular, sentence case |
| Numerical value | EB Garamond Medium, tabular figures where supported |
| Warning | EB Garamond Medium, sentence case, Red Ochre used sparingly |
| Caption | EB Garamond Regular, sentence case, reduced contrast |

All-caps is reserved for exceptionally small technical marks. Major actions use text labels.

## Language

Preferred terms: Study, Study Cabinet, Place Study, Fix Position, Veil, Show Study, Clear View, Return, Begin Again, Enter the Atelier, and Working View.

Avoid generic implementation language such as asset, texture, image object, upload object, transform, submit, apply, commit, and reset when a clear studio term exists.

## Colour

| Token | Hex | Use |
| --- | --- | --- |
| Warm Ivory | `#F1E8D8` | Primary text and light ground |
| Charcoal | `#282520` | Primary dark structure |
| Payne's Grey | `#46515A` | Secondary structure |
| Raw Umber | `#735C45` | Rules, inactive structure, registration marks |
| Red Ochre | `#A45A42` | Warnings and destructive action only |
| Soft Chalk | `#F4EFE4` | Quiet highlights and secondary text |
| Transparent Smoke | `#242321` | Mixed-reality panel ground, normally 72–90% alpha |

No neon, cyan glow, saturated purple, success green, glossy sci-fi black, or multicolour decoration.

## Layout and components

Panels use strong left alignment, generous internal margins, a fine Raw Umber rule, limited width, and nearly square geometry. Controls should remain at least comfortably ray-selectable and should not demand fine motor precision.

The current runtime panel is the first adapted `AtelierPanel`: shallow hierarchy, one title, one divider, one contextual body, and no persistent dashboard. The Tools view shows only the choices plus one sentence about the selected choice. Detailed instructions belong to the active mode, not the cabinet.

Font source and licence files are stored in `unity/Assets/Resources/GroundglassAtelier/Fonts`. Only Regular and Medium are included in the player.

### Legibility and panel placement

The Quest runtime uses deliberately generous type sizes so the instrument remains readable through a headset and while the artist is moving. The current minimums are 176 for the title, 140 for expanded Tools text, 132 for the resting and note text, and 160 for the Clear View return cue. These are release-gate targets, not decorative values; any future reduction should be validated on the Quest 3.

The Tools panel sits at approximately x = -0.12 m, y = -0.20 m, z = 0.95 m in head-local space. This is a modest left offset from the centred resting panel: enough to keep the cabinet out of the Study's central view, while remaining close to the artist's working gaze. It must not drift into a detached far-left column.

Planned reusable components: `AtelierPanel`, `AtelierButton`, `AtelierTextButton`, `AtelierLabel`, `AtelierHeading`, `AtelierInstruction`, `AtelierSlider`, `AtelierDivider`, `AtelierRegistrationCorner`, `AtelierPlacementHandle`, `AtelierConfirmation`, `AtelierWarning`, `AtelierModal`, `AtelierStudyCard`, `AtelierToolbar`, and `AtelierQuietStatus`.

## Interaction states

Normal uses Warm Ivory or Soft Chalk on Transparent Smoke. Focus uses a fine Raw Umber marker and modest contrast increase. Selected uses the same marker with stable placement; no glow or scale bounce. Disabled reduces contrast without disappearing. Warning uses Red Ochre only on the relevant label or rule.

## Instructional disclosure

Control guidance uses three layers so clarity does not become visual clutter:

1. The written control reference records every supported input and state.
2. Tools shows only browsing and selection controls.
3. The active instrument shows one short contextual control line, which withdraws in Clear View.

Do not display a permanent controller diagram, global shortcut wall, tooltip cloud, or tutorial carousel. Essential actions must be named at the moment they become available. Use studio verbs such as Move, Scale, Turn, Fix, Mark, Undo, Show Study, and Clear View.

## Motion and sound

Use fade, short slide, measured unfold, and quiet withdrawal, normally 150–250 ms. Avoid bounce, overshoot, springs, spins, or celebratory motion. Silence is the MVP default.

## Grid rationale

Camera Obscura uses a 3 × 3 compositional grid because its purpose is comparison through thirds, horizon, and centre-axis relationships.

Mural Mapping uses six proportional-transfer sections arranged to keep cells close to square. The grid is 2 × 3 on a portrait ground and 3 × 2 on a landscape ground. This is derived from the registered surface orientation, not imposed as an arbitrary software dimension. Left/right selects columns and up/down selects rows.

Grid explanations use progressive disclosure. Focus in Tools gives one concise historical note; choosing the instrument gives a fuller explanation; Clear View withdraws both. The language presents inherited practices as aids to observation rather than compulsory compositional rules.

Instrument Notes extends this disclosure for beginners. It is opened deliberately from Tools, uses a definition / period / setting / source hierarchy, and never persists into Working View. Historical images require an explicit provenance and reuse record; reconstructions and generated imagery must not be presented as documentary evidence.

## Working View

Working View is nearly empty. Only Veil, Show Study, Clear View, and placement re-entry may persist. Clear View leaves only the smallest restoration affordance and never destroys placement or session state.
