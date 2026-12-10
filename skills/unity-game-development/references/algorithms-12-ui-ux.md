# UI, input, accessibility

Domain reference IDs: S03, S16, S27, S33 in [source registry](sources.md). Read [algorithm discovery](algorithm-discovery.md) before implementation. Select only applicable methods. For each chosen method define actual Unity version, data, edge cases, complexity and performance budget, acceptance tolerances and fallback. These are original implementation summaries and candidate test strategies, not pre-tested code.

## ALG-12-01 — Responsive anchor layout
- **Select:** Multiple screen sizes.
- **Apply:** Use Canvas anchors/layout or UI Toolkit flex; constrain size and safe area.
- **Verify:** Aspect ratios, text scaling, orientation and overlap.

## ALG-12-02 — Focus graph navigation
- **Select:** Keyboard/controller UI.
- **Apply:** Define directional adjacency and default focus, restore focus after modal close.
- **Verify:** Reach every control, no focus trap, disabled elements skipped.

## ALG-12-03 — Input action mapping
- **Select:** Device-independent controls.
- **Apply:** Use action maps, control schemes, bindings and context enable/disable; persist rebinds.
- **Verify:** Keyboard/gamepad/touch, duplicate bindings, pause context.

## ALG-12-04 — Deadzone and response curve
- **Select:** Analog input.
- **Apply:** Apply radial deadzone and rescale magnitude; use tunable curve and clamp.
- **Verify:** Center drift, diagonals, max value, continuity at threshold.

## ALG-12-05 — Debounce and repeat
- **Select:** Menu inputs.
- **Apply:** Handle press edge, delay and controlled repeat; reset on focus loss.
- **Verify:** Held input, rapid click, modal transitions, no double purchase.

## ALG-12-06 — HUD state binding
- **Select:** Readable game state.
- **Apply:** Subscribe to authoritative state events, update only when needed; unsubscribe on disposal.
- **Verify:** Health/inventory changes, scene reload, stale listeners and localization.

## ALG-12-07 — Text fitting/localization
- **Select:** Multilingual UI.
- **Apply:** Use layout-driven wrapping, fallback fonts and pluralization; avoid baked text.
- **Verify:** Long strings, RTL where supported, missing glyph and overflow.

## ALG-12-08 — Contrast and redundant encoding
- **Select:** Accessibility.
- **Apply:** Use contrast measurements, readable size and text/shape plus color; provide options.
- **Verify:** Color-blind simulation and real user checks; actual background contrast.

## ALG-12-09 — Motion and flash controls
- **Select:** Accessibility.
- **Apply:** Bound camera shake, motion and high-contrast flashes; offer reduction setting where applicable.
- **Verify:** Toggle affects all relevant effects; video review and human accessibility check.

## ALG-12-10 — Onboarding progressive disclosure
- **Select:** Teach mechanics.
- **Apply:** Introduce one mechanic in safe context, require meaningful practice, then combine.
- **Verify:** Unguided novice task success and confusion observations.

