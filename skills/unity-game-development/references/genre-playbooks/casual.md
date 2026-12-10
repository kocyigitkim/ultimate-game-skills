# Casual development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

A short complete session playable without instructions. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Input clarity**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **core action**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **score/goal**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **retry**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **tutorial**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **progressive difficulty**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **asset polish**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
8. Implement and verify **device adaptation**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate Input System, Unity UI, SpriteRenderer, object pool only when needed. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Measure action-to-feedback, session restart, score integrity, accessibility and short human onboarding.
- Negative and adversarial fixtures: Repetitive loop; accidental taps; reward spam; endless stuck state.
- Build a dedicated fixture: Short session with first action, success, fail and immediate restart. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-113 — Hypercasual

**Core loop:** Learn one action, repeat, score.

**Algorithm candidates:** simple state, procedural variation. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, graphics, level-design, ui-ux.

**Mechanic candidates:** MEC-099 HUD, MEC-100 Menus and pause, MEC-101 Tutorial, MEC-108 Impact feedback. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** minimal art, feedback. Candidate recipes: AST-031 Collectible icon, AST-035 HUD and menu, AST-030 Sprite effect, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** first action, restart, score. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-114 — Hybrid casual

**Core loop:** Play short rounds, upgrade, return.

**Algorithm candidates:** core loop, progression, economy. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, graphics, level-design, ui-ux.

**Mechanic candidates:** MEC-099 HUD, MEC-100 Menus and pause, MEC-101 Tutorial, MEC-108 Impact feedback. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** levels, upgrades, UI. Candidate recipes: AST-031 Collectible icon, AST-035 HUD and menu, AST-030 Sprite effect, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** loop clarity, save, economy. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-115 — Idle

**Core loop:** Accumulate, upgrade, automate.

**Algorithm candidates:** rate integration, offline time bounds. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, graphics, level-design, ui-ux.

**Mechanic candidates:** MEC-099 HUD, MEC-100 Menus and pause, MEC-101 Tutorial, MEC-108 Impact feedback. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** icons, panels, effects. Candidate recipes: AST-031 Collectible icon, AST-035 HUD and menu, AST-030 Sprite effect, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** offline progress, overflow, clock changes. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-116 — Incremental

**Core loop:** Produce, reinvest, scale.

**Algorithm candidates:** growth curves, big number arithmetic. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, graphics, level-design, ui-ux.

**Mechanic candidates:** MEC-099 HUD, MEC-100 Menus and pause, MEC-101 Tutorial, MEC-108 Impact feedback. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** UI, upgrade icons. Candidate recipes: AST-031 Collectible icon, AST-035 HUD and menu, AST-030 Sprite effect, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** numeric stability, progression, save. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-117 — Clicker

**Core loop:** Click, gain, upgrade.

**Algorithm candidates:** event counters, rate limiting. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, graphics, level-design, ui-ux.

**Mechanic candidates:** MEC-099 HUD, MEC-100 Menus and pause, MEC-101 Tutorial, MEC-108 Impact feedback. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** icons, feedback, UI. Candidate recipes: AST-031 Collectible icon, AST-035 HUD and menu, AST-030 Sprite effect, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** click and automation, persistence. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-118 — Endless runner

**Core loop:** Move, dodge, collect, repeat.

**Algorithm candidates:** chunk generator, object pool, reachability. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, graphics, level-design, movement, physics, ui-ux.

**Mechanic candidates:** MEC-099 HUD, MEC-100 Menus and pause, MEC-101 Tutorial, MEC-108 Impact feedback, MEC-114 Air control. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** track chunks, obstacles, character. Candidate recipes: AST-031 Collectible icon, AST-035 HUD and menu, AST-030 Sprite effect, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** reachable lanes, difficulty, long run. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
