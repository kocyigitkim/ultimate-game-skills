# Card-board development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

A legal game from initial state to terminal outcome. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Formal rules**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **state representation**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **legal moves**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **reversible transitions**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **scoring**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **turn and hidden info**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **bot**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
8. Implement and verify **UI**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
9. Implement and verify **network if needed**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate Pure C# rules, ScriptableObjects for card definitions, UI Toolkit/uGUI. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Known rule positions, move enumeration, information isolation, draw conservation, end and undo/replay.
- Negative and adversarial fixtures: Illegal move; leaked hidden cards; draw bias; draw/terminal edge case.
- Build a dedicated fixture: Known-answer positions, full deck cycle, terminal state and invalid action. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-108 — Trading card game

**Core loop:** Build deck, play turns, win.

**Algorithm candidates:** rules engine, legal actions, seeded shuffle. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: board-puzzles, navigation-ai, network-security, specialized-gameplay, systems-and-genres, testing.

**Mechanic candidates:** MEC-086 Turn scheduler, MEC-087 Card draw, MEC-088 Board game AI, MEC-089 Grid movement, MEC-154 Card effect resolution, MEC-153 Hidden hand information, MEC-155 Draft and deck validation. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** card art, board, UI. Candidate recipes: AST-037 Inventory and cards, AST-035 HUD and menu, AST-031 Collectible icon, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** rule oracle, deck limits, hidden info. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-109 — Deckbuilder

**Core loop:** Acquire cards, build synergies, win.

**Algorithm candidates:** draw/discard state, cost economy. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: board-puzzles, navigation-ai, network-security, specialized-gameplay, systems-and-genres, testing.

**Mechanic candidates:** MEC-086 Turn scheduler, MEC-087 Card draw, MEC-088 Board game AI, MEC-089 Grid movement, MEC-154 Card effect resolution, MEC-153 Hidden hand information, MEC-155 Draft and deck validation. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** cards, UI, opponents. Candidate recipes: AST-037 Inventory and cards, AST-035 HUD and menu, AST-031 Collectible icon, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** deck cycle, legal play, economy. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-110 — Chess

**Core loop:** Select legal moves, checkmate.

**Algorithm candidates:** minimax, alpha-beta, Zobrist. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: board-puzzles, board-search, navigation-ai, systems-and-genres.

**Mechanic candidates:** MEC-086 Turn scheduler, MEC-087 Card draw, MEC-088 Board game AI, MEC-089 Grid movement, MEC-152 Legal move generator. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** board, pieces, UI. Candidate recipes: AST-037 Inventory and cards, AST-035 HUD and menu, AST-031 Collectible icon, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** perft, castling, en passant, draw. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-111 — Checkers

**Core loop:** Move, capture, win.

**Algorithm candidates:** minimax, forced-capture rules. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: board-puzzles, board-search, navigation-ai, systems-and-genres.

**Mechanic candidates:** MEC-086 Turn scheduler, MEC-087 Card draw, MEC-088 Board game AI, MEC-089 Grid movement, MEC-152 Legal move generator. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** board, pieces. Candidate recipes: AST-037 Inventory and cards, AST-035 HUD and menu, AST-031 Collectible icon, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** legal capture, promotion, endgame. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-112 — Tactical board game

**Core loop:** Place and move pieces, score.

**Algorithm candidates:** grid graph, turn state, scoring. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: board-puzzles, board-search, navigation-ai, systems-and-genres.

**Mechanic candidates:** MEC-086 Turn scheduler, MEC-087 Card draw, MEC-088 Board game AI, MEC-089 Grid movement, MEC-152 Legal move generator. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** board, tokens, UI. Candidate recipes: AST-037 Inventory and cards, AST-035 HUD and menu, AST-031 Collectible icon, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** legal moves, scoring, victory. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
