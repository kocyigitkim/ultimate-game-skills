# Puzzle development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

One solvable puzzle with feedback, reset and completion. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Formal state**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **legal moves**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **solver oracle**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **generator if needed**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **input and undo**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **difficulty descriptors**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **hints**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
8. Implement and verify **progression**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate Pure C# model and tests, Tilemap/uGUI for presentation, Physics only for physical puzzles. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Enumerate or solve states, verify legal/illegal moves, reset, uniqueness only if required, compare solver to runtime.
- Negative and adversarial fixtures: Unsolvable board; false win; ambiguous clue; invalid cascade; reset changes rules.
- Build a dedicated fixture: Known solvable and unsolvable boards, near-boundary moves and restart. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-083 — Match 3

**Core loop:** Swap, match, cascade, score.

**Algorithm candidates:** flood fill, board scan, dead board detection. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, combat-interaction, level-design, specialized-gameplay, ui-ux.

**Mechanic candidates:** MEC-085 Constraint puzzle, MEC-036 Switches and triggers, MEC-100 Menus and pause, MEC-081 Match and cascade. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** gem sprites, board, effects. Candidate recipes: AST-035 HUD and menu, AST-028 Tileset, AST-031 Collectible icon, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** legal swaps, cascades terminate, solvability. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-084 — Sliding puzzle

**Core loop:** Slide tiles, reach target.

**Algorithm candidates:** parity, A*/IDA*, heuristic. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, combat-interaction, level-design, specialized-gameplay, ui-ux.

**Mechanic candidates:** MEC-085 Constraint puzzle, MEC-036 Switches and triggers, MEC-100 Menus and pause, MEC-082 Sliding tiles. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** tile sprites, board. Candidate recipes: AST-035 HUD and menu, AST-028 Tileset, AST-031 Collectible icon, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** solvable permutations, legal moves. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-085 — Sokoban

**Core loop:** Push crates to goals.

**Algorithm candidates:** reverse search, deadlock, IDA*. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, board-puzzles, combat-interaction, level-design, testing, ui-ux.

**Mechanic candidates:** MEC-085 Constraint puzzle, MEC-036 Switches and triggers, MEC-100 Menus and pause, MEC-147 Sokoban push rules. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** grid tiles, crate, player. Candidate recipes: AST-035 HUD and menu, AST-028 Tileset, AST-031 Collectible icon, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** solvability, undo, deadlock. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-086 — Logic puzzle

**Core loop:** Deduce rules, select solution.

**Algorithm candidates:** constraint propagation, SAT, backtracking. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, combat-interaction, level-design, ui-ux.

**Mechanic candidates:** MEC-085 Constraint puzzle, MEC-036 Switches and triggers, MEC-100 Menus and pause. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** symbols, UI, board. Candidate recipes: AST-035 HUD and menu, AST-028 Tileset, AST-031 Collectible icon, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** unique/allowed solutions, feedback. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-087 — Physics puzzle

**Core loop:** Manipulate objects to reach goal.

**Algorithm candidates:** rigidbody, constraint, trajectory. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, combat-interaction, level-design, ui-ux.

**Mechanic candidates:** MEC-085 Constraint puzzle, MEC-036 Switches and triggers, MEC-100 Menus and pause. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** props, mechanisms, levels. Candidate recipes: AST-035 HUD and menu, AST-028 Tileset, AST-031 Collectible icon, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** solution, reset, stable physics. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-088 — Escape room

**Core loop:** Find clues, unlock, escape.

**Algorithm candidates:** dependency graph, state search. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, combat-interaction, level-design, ui-ux.

**Mechanic candidates:** MEC-085 Constraint puzzle, MEC-036 Switches and triggers, MEC-100 Menus and pause, MEC-146 Dungeon lock and key. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** room, props, locks. Candidate recipes: AST-035 HUD and menu, AST-028 Tileset, AST-031 Collectible icon, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** clue reachability, no circular lock. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-089 — Word puzzle

**Core loop:** Form words, solve challenges.

**Algorithm candidates:** trie, graph search, lexicon filtering. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, combat-interaction, level-design, systems-and-genres, testing, ui-ux.

**Mechanic candidates:** MEC-085 Constraint puzzle, MEC-036 Switches and triggers, MEC-100 Menus and pause, MEC-151 Word matching. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** letters, typography, UI. Candidate recipes: AST-035 HUD and menu, AST-028 Tileset, AST-031 Collectible icon, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** dictionary rights, locale, valid words. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-090 — Nonogram

**Core loop:** Infer grid from clues.

**Algorithm candidates:** line propagation, backtracking. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, board-puzzles, combat-interaction, level-design, ui-ux.

**Mechanic candidates:** MEC-085 Constraint puzzle, MEC-036 Switches and triggers, MEC-100 Menus and pause, MEC-148 Nonogram line clues. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** grid, markers, UI. Candidate recipes: AST-035 HUD and menu, AST-028 Tileset, AST-031 Collectible icon, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** uniqueness, undo, clue consistency. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-091 — Sudoku

**Core loop:** Fill grid under constraints.

**Algorithm candidates:** exact cover, constraint search. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, board-puzzles, combat-interaction, level-design, ui-ux.

**Mechanic candidates:** MEC-085 Constraint puzzle, MEC-036 Switches and triggers, MEC-100 Menus and pause, MEC-149 Sudoku constraints. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** board, numbers, UI. Candidate recipes: AST-035 HUD and menu, AST-028 Tileset, AST-031 Collectible icon, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** valid unique puzzles, notes, undo. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
