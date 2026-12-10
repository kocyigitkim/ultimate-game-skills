# Narrative development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

A complete small branching story with a recorded consequence. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Story graph**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **conditions**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **choice UI**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **variables**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **scene/dialogue**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **localization**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **save**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
8. Implement and verify **branch coverage**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
9. Implement and verify **content edit and export**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate Pure C# state or licensed dialogue package, Unity UI, Timeline, localization package. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Traverse branches, verify conditions and variable updates, translation fit and save continuation.
- Negative and adversarial fixtures: Unreachable ending; contradiction; missing text; state lost; inaccessible choice.
- Build a dedicated fixture: Graph with conditional option, two endings and reload midway. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-125 — Visual novel

**Core loop:** Read, choose, reach ending.

**Algorithm candidates:** dialogue graph, flags, save. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, board-puzzles, level-design, narrative-social, network-save, specialized-gameplay, ui-ux.

**Mechanic candidates:** MEC-037 Dialogue, MEC-047 Quest, MEC-096 Save and load, MEC-100 Menus and pause, MEC-131 Branching narrative, MEC-132 Clue deduction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** portraits, backgrounds, music. Candidate recipes: AST-005 Portrait and dialogue, AST-041 Voice, AST-035 HUD and menu, AST-013 Interior room. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** branch and save consistency. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-126 — Interactive fiction

**Core loop:** Read, choose, explore state.

**Algorithm candidates:** parser or choice graph, state flags. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, board-puzzles, level-design, narrative-social, network-save, specialized-gameplay, ui-ux.

**Mechanic candidates:** MEC-037 Dialogue, MEC-047 Quest, MEC-096 Save and load, MEC-100 Menus and pause, MEC-131 Branching narrative, MEC-132 Clue deduction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** text, UI, audio. Candidate recipes: AST-005 Portrait and dialogue, AST-041 Voice, AST-035 HUD and menu, AST-013 Interior room. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** all valid choices, state recovery. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-127 — Detective

**Core loop:** Gather clues, infer, accuse.

**Algorithm candidates:** clue DAG, hypothesis constraints. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, board-puzzles, level-design, narrative-social, network-save, specialized-gameplay, ui-ux.

**Mechanic candidates:** MEC-037 Dialogue, MEC-047 Quest, MEC-096 Save and load, MEC-100 Menus and pause, MEC-131 Branching narrative, MEC-132 Clue deduction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** clues, scenes, portraits. Candidate recipes: AST-005 Portrait and dialogue, AST-041 Voice, AST-035 HUD and menu, AST-013 Interior room. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** evidence sufficiency, contradictory solutions. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
