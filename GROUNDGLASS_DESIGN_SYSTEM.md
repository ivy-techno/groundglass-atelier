# Groundglass Atelier Design System

Groundglass Atelier is a contemporary optical instrument for artists. Its interface establishes the Study, supports observation, and then withdraws. Classical character comes from proportion, restraint, language, hierarchy, and material colour—not historical ornament.

## Typography

EB Garamond is the intended primary face for titles, headings, controls, instructions, values, warnings, and captions. It is not yet bundled because no verified local font file is present. The current runtime uses Unity's built-in `TextMesh` font as a documented technical fallback; replacing it with a licensed EB Garamond asset is the next typography task.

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

Planned reusable components: `AtelierPanel`, `AtelierButton`, `AtelierTextButton`, `AtelierLabel`, `AtelierHeading`, `AtelierInstruction`, `AtelierSlider`, `AtelierDivider`, `AtelierRegistrationCorner`, `AtelierPlacementHandle`, `AtelierConfirmation`, `AtelierWarning`, `AtelierModal`, `AtelierStudyCard`, `AtelierToolbar`, and `AtelierQuietStatus`.

## Interaction states

Normal uses Warm Ivory or Soft Chalk on Transparent Smoke. Focus uses a fine Raw Umber marker and modest contrast increase. Selected uses the same marker with stable placement; no glow or scale bounce. Disabled reduces contrast without disappearing. Warning uses Red Ochre only on the relevant label or rule.

## Motion and sound

Use fade, short slide, measured unfold, and quiet withdrawal, normally 150–250 ms. Avoid bounce, overshoot, springs, spins, or celebratory motion. Silence is the MVP default.

## Working View

Working View is nearly empty. Only Veil, Show Study, Clear View, and placement re-entry may persist. Clear View leaves only the smallest restoration affordance and never destroys placement or session state.
