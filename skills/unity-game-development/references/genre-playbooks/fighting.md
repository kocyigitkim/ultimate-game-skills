# Fighting development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

Two fighters exchange attacks, block and finish a round. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Fixed combat tick**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **input buffer**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **state priority**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **hit/hurt boxes**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **frame data**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **resource**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **rounds**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
8. Implement and verify **roster**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
9. Implement and verify **network rollback if requested**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate Physics queries or deterministic custom combat, Animator as presentation, Input System. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Record startup/active/recovery frames, trade, hitstop, block and input priority; verify same-tick rule.
- Negative and adversarial fixtures: Double hits; stuck stun; animation-driven nondeterminism; infinite combos; rollback divergence.
- Build a dedicated fixture: Frame-step arena with scripted opponents, corner and mirrored sides. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-092 — 2D fighter

**Core loop:** Space, attack, defend, win rounds.

**Algorithm candidates:** frame data, hitbox, cancel graph, rollback. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, combat-interaction, graphics, physics, specialized-gameplay, systems-and-genres, testing.

**Mechanic candidates:** MEC-021 Melee hit, MEC-024 Combo, MEC-025 Block and parry, MEC-027 Health and damage, MEC-086 Turn scheduler, MEC-108 Impact feedback, MEC-118 Knockback recovery, MEC-121 Charge attack, MEC-124 Round and rematch. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** fighters, arenas, VFX. Candidate recipes: AST-001 Humanoid player, AST-002 Humanoid NPC, AST-043 Interaction clips, AST-045 Combat particles, AST-035 HUD and menu. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** frame windows, combo legality, round reset. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-093 — 3D fighter

**Core loop:** Move in arena, attack, defend.

**Algorithm candidates:** 3D targeting, frame data, collision. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, combat-interaction, graphics, physics, specialized-gameplay, systems-and-genres, testing.

**Mechanic candidates:** MEC-021 Melee hit, MEC-024 Combo, MEC-025 Block and parry, MEC-027 Health and damage, MEC-086 Turn scheduler, MEC-108 Impact feedback, MEC-118 Knockback recovery, MEC-121 Charge attack, MEC-124 Round and rematch. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** rigs, arenas, effects. Candidate recipes: AST-001 Humanoid player, AST-002 Humanoid NPC, AST-043 Interaction clips, AST-045 Combat particles, AST-035 HUD and menu. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** orientation, sidestep, hit detection. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-094 — Arena fighter

**Core loop:** Navigate, target, use moves.

**Algorithm candidates:** lock-on, movement, cooldown. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, combat-interaction, graphics, physics, specialized-gameplay, systems-and-genres, testing.

**Mechanic candidates:** MEC-021 Melee hit, MEC-024 Combo, MEC-025 Block and parry, MEC-027 Health and damage, MEC-086 Turn scheduler, MEC-108 Impact feedback, MEC-118 Knockback recovery, MEC-121 Charge attack, MEC-124 Round and rematch. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** fighters, arenas, HUD. Candidate recipes: AST-001 Humanoid player, AST-002 Humanoid NPC, AST-043 Interaction clips, AST-045 Combat particles, AST-035 HUD and menu. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** camera, target swap, match results. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-095 — Platform fighter

**Core loop:** Jump, knockback, recover.

**Algorithm candidates:** knockback, blast zones, platform controller. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, combat-interaction, graphics, physics, specialized-gameplay, systems-and-genres, testing.

**Mechanic candidates:** MEC-021 Melee hit, MEC-024 Combo, MEC-025 Block and parry, MEC-027 Health and damage, MEC-086 Turn scheduler, MEC-108 Impact feedback, MEC-118 Knockback recovery, MEC-121 Charge attack, MEC-124 Round and rematch. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** fighters, platforms, effects. Candidate recipes: AST-001 Humanoid player, AST-002 Humanoid NPC, AST-043 Interaction clips, AST-045 Combat particles, AST-035 HUD and menu. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** stocks, recovery, stage hazards. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
