# Party development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

Two or more participants complete a round with clear results. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Player join/device mapping**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **shared rules**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **round scheduler**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **scoring**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **local or online transport**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **transitions**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **rematch**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate Input System PlayerInputManager, camera split if needed, Netcode when online. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Join/leave, simultaneous input, tie handling, rematch, reconnect where applicable.
- Negative and adversarial fixtures: Wrong controller owner; dead player blocks round; asymmetric fairness.
- Build a dedicated fixture: Multiple devices, join/leave and rematch fixture. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-128 — Local co-op

**Core loop:** Coordinate, finish shared goal.

**Algorithm candidates:** multi input, shared camera, team state. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: movement, network-save, systems-and-genres, ui-ux.

**Mechanic candidates:** MEC-019 Split screen, MEC-090 Lobby and matchmaking, MEC-086 Turn scheduler, MEC-099 HUD, MEC-100 Menus and pause. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** characters, arenas, UI. Candidate recipes: AST-035 HUD and menu, AST-031 Collectible icon, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** join/leave, camera, team victory. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-129 — Social deduction

**Core loop:** Gather info, vote, survive.

**Algorithm candidates:** hidden roles, voting FSM, authority. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: movement, network-save, systems-and-genres, ui-ux.

**Mechanic candidates:** MEC-019 Split screen, MEC-090 Lobby and matchmaking, MEC-086 Turn scheduler, MEC-099 HUD, MEC-100 Menus and pause. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** avatars, rooms, UI. Candidate recipes: AST-035 HUD and menu, AST-031 Collectible icon, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** role privacy, voting ties, reconnect. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-130 — Mini-game collection

**Core loop:** Rotate short games, score.

**Algorithm candidates:** mode registry, score aggregation. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: movement, network-save, systems-and-genres, ui-ux.

**Mechanic candidates:** MEC-019 Split screen, MEC-090 Lobby and matchmaking, MEC-086 Turn scheduler, MEC-099 HUD, MEC-100 Menus and pause. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** varied assets, UI. Candidate recipes: AST-035 HUD and menu, AST-031 Collectible icon, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** transition, scoring, input reset. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
