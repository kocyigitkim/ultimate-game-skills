# XR development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

One comfortable tracked interaction with a clear target. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Hardware preflight**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **tracking/anchors**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **input mapping**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **locomotion and interaction**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **safety/comfort**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **environment**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **device performance**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate XR Interaction Toolkit, OpenXR or AR Foundation per target. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Actual device tracking loss, reachability, comfort, hand/controller mapping, frame timing and safe exit.
- Negative and adversarial fixtures: Motion sickness; drift; anchor loss; unreachable object; unsafe forced movement.
- Build a dedicated fixture: Tracked origin, grab, placement, recenter and tracking loss. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-134 — VR interaction

**Core loop:** Navigate and interact comfortably.

**Algorithm candidates:** tracked poses, grab, teleport, spatial UI. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: combat-interaction, movement, physics, specialized-gameplay, ui-ux, world-simulation.

**Mechanic candidates:** MEC-110 Grab interaction, MEC-111 Teleport locomotion, MEC-112 AR placement, MEC-103 Accessibility settings, MEC-166 Comfort locomotion, MEC-167 Hand and controller interaction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** VR objects, world, hands. Candidate recipes: AST-024 Pickup item, AST-026 Tools and equipment, AST-013 Interior room, AST-035 HUD and menu. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** actual headset, comfort, frame timing. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-135 — AR experience

**Core loop:** Scan, anchor, interact.

**Algorithm candidates:** plane detection, tracking, anchor state. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: combat-interaction, movement, physics, specialized-gameplay, ui-ux, world-simulation.

**Mechanic candidates:** MEC-110 Grab interaction, MEC-111 Teleport locomotion, MEC-112 AR placement, MEC-103 Accessibility settings, MEC-167 Hand and controller interaction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** AR models, UI. Candidate recipes: AST-024 Pickup item, AST-026 Tools and equipment, AST-013 Interior room, AST-035 HUD and menu. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** actual device, tracking loss, scale. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-136 — Mixed reality

**Core loop:** Interact with virtual and physical context.

**Algorithm candidates:** spatial mapping, occlusion, anchors. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: combat-interaction, movement, physics, specialized-gameplay, ui-ux, world-simulation.

**Mechanic candidates:** MEC-110 Grab interaction, MEC-111 Teleport locomotion, MEC-112 AR placement, MEC-103 Accessibility settings, MEC-166 Comfort locomotion, MEC-167 Hand and controller interaction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** 3D assets, spatial controls. Candidate recipes: AST-024 Pickup item, AST-026 Tools and equipment, AST-013 Interior room, AST-035 HUD and menu. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** boundary, tracking, comfort. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
