# Adventure development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

Discover a clue, perform an interaction and finish a short goal. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Navigation or screen interactions**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **clue and object state**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **quest/interaction graph**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **feedback**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **branch**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **checkpoint**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **full scene transitions**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate Unity UI, Animator, collider queries, Timeline if cinematic. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Prove every mandatory interaction reachable, verify item use, readable cues and recovery from wrong choices.
- Negative and adversarial fixtures: Pixel hunting; invisible interactable; missing clue; irreversible progression block.
- Build a dedicated fixture: Three-room scene with clue, locked door and alternate dialogue. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-075 — Point and click

**Core loop:** Explore scenes, combine clues, solve.

**Algorithm candidates:** interaction graph, inventory, puzzle state. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, board-puzzles, combat-interaction, level-design, narrative-social, network-save, specialized-gameplay.

**Mechanic candidates:** MEC-032 Pickup and use, MEC-035 Doors and locks, MEC-037 Dialogue, MEC-047 Quest, MEC-096 Save and load, MEC-131 Branching narrative, MEC-132 Clue deduction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** backgrounds, props, portraits. Candidate recipes: AST-013 Interior room, AST-022 Static decoration, AST-023 Interactable door, AST-005 Portrait and dialogue, AST-041 Voice. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** all clues reachable, reset, endings. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-076 — Action adventure

**Core loop:** Explore, solve, fight, progress.

**Algorithm candidates:** quest graph, movement, combat, puzzles. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: combat-interaction, level-design, network-save, specialized-gameplay.

**Mechanic candidates:** MEC-032 Pickup and use, MEC-035 Doors and locks, MEC-037 Dialogue, MEC-047 Quest, MEC-096 Save and load. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** characters, maps, interactables. Candidate recipes: AST-013 Interior room, AST-022 Static decoration, AST-023 Interactable door, AST-005 Portrait and dialogue, AST-041 Voice. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** objective reachability, combat, save. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-077 — Exploration

**Core loop:** Discover landmarks, learn, navigate.

**Algorithm candidates:** landmark placement, route graph, discovery state. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: combat-interaction, level-design, network-save, specialized-gameplay.

**Mechanic candidates:** MEC-032 Pickup and use, MEC-035 Doors and locks, MEC-037 Dialogue, MEC-047 Quest, MEC-096 Save and load. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** environment, map, audio. Candidate recipes: AST-013 Interior room, AST-022 Static decoration, AST-023 Interactable door, AST-005 Portrait and dialogue, AST-041 Voice. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** wayfinding, exploration coverage, exits. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-078 — Interactive story

**Core loop:** Choose, observe consequences, progress.

**Algorithm candidates:** branching graph, flags, storylet. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, board-puzzles, combat-interaction, level-design, narrative-social, network-save, specialized-gameplay.

**Mechanic candidates:** MEC-032 Pickup and use, MEC-035 Doors and locks, MEC-037 Dialogue, MEC-047 Quest, MEC-096 Save and load, MEC-131 Branching narrative, MEC-132 Clue deduction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** portraits, scenes, dialogue. Candidate recipes: AST-013 Interior room, AST-022 Static decoration, AST-023 Interactable door, AST-005 Portrait and dialogue, AST-041 Voice. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** branch integrity, ending reachability. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
