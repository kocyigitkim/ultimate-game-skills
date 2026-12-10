# Sports development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

One rule-compliant scoring opportunity and restart. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Object physics**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **field/court rules**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **control and team/agent tactics**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **clock**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **scoring**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **match restart**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **season if requested**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate Rigidbody/Physics2D, Animator, AI Navigation or steering, Cinemachine. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Use rule fixtures, boundary calls, simultaneous contacts, scoring and restart; compare ball physics to design target.
- Negative and adversarial fixtures: Double scoring; missed boundary; impossible AI speed; timer errors.
- Build a dedicated fixture: Training field with boundary, scoring target, player and opponent. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-096 — Football

**Core loop:** Pass, dribble, shoot, defend.

**Algorithm candidates:** formation, interception, ball physics. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, combat-interaction, physics, specialized-gameplay, testing, ui-ux.

**Mechanic candidates:** MEC-027 Health and damage, MEC-072 Group tactics, MEC-099 HUD, MEC-158 Ball possession, MEC-160 Formation and passing, MEC-159 Match rules and clock. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** players, pitch, ball, HUD. Candidate recipes: AST-001 Humanoid player, AST-002 Humanoid NPC, AST-035 HUD and menu, AST-038 One shot SFX, AST-015 Natural terrain. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** scoring, rule state, possession. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-097 — Basketball

**Core loop:** Pass, shoot, defend, score.

**Algorithm candidates:** ballistic trajectory, team AI, possession FSM. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, combat-interaction, physics, specialized-gameplay, testing, ui-ux.

**Mechanic candidates:** MEC-027 Health and damage, MEC-072 Group tactics, MEC-099 HUD, MEC-158 Ball possession, MEC-160 Formation and passing, MEC-159 Match rules and clock. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** players, court, ball. Candidate recipes: AST-001 Humanoid player, AST-002 Humanoid NPC, AST-035 HUD and menu, AST-038 One shot SFX, AST-015 Natural terrain. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** shot clock, scoring, out of bounds. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-098 — Tennis

**Core loop:** Serve, rally, win points.

**Algorithm candidates:** ball bounce, interception, scoring FSM. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, combat-interaction, specialized-gameplay, testing, ui-ux.

**Mechanic candidates:** MEC-027 Health and damage, MEC-072 Group tactics, MEC-099 HUD, MEC-159 Match rules and clock. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** players, court, rackets. Candidate recipes: AST-001 Humanoid player, AST-002 Humanoid NPC, AST-035 HUD and menu, AST-038 One shot SFX, AST-015 Natural terrain. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** serve, faults, point rules. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-099 — Golf

**Core loop:** Aim, strike, reach hole.

**Algorithm candidates:** ballistic, rolling friction, wind. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, combat-interaction, specialized-gameplay, testing, ui-ux.

**Mechanic candidates:** MEC-027 Health and damage, MEC-072 Group tactics, MEC-099 HUD, MEC-159 Match rules and clock. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** course, clubs, ball. Candidate recipes: AST-001 Humanoid player, AST-002 Humanoid NPC, AST-035 HUD and menu, AST-038 One shot SFX, AST-015 Natural terrain. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** stroke count, terrain, cup detection. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-100 — Bowling

**Core loop:** Aim, release, score.

**Algorithm candidates:** rigidbody collision, scoring state. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, combat-interaction, specialized-gameplay, testing, ui-ux.

**Mechanic candidates:** MEC-027 Health and damage, MEC-072 Group tactics, MEC-099 HUD, MEC-159 Match rules and clock. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** lane, pins, ball. Candidate recipes: AST-001 Humanoid player, AST-002 Humanoid NPC, AST-035 HUD and menu, AST-038 One shot SFX, AST-015 Natural terrain. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** pin count, frame rules, spare/strike. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-101 — Boxing

**Core loop:** Move, strike, guard.

**Algorithm candidates:** hit windows, stamina, scoring. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, combat-interaction, specialized-gameplay, testing, ui-ux.

**Mechanic candidates:** MEC-027 Health and damage, MEC-072 Group tactics, MEC-099 HUD, MEC-159 Match rules and clock. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** fighters, ring, audio. Candidate recipes: AST-001 Humanoid player, AST-002 Humanoid NPC, AST-035 HUD and menu, AST-038 One shot SFX, AST-015 Natural terrain. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** rounds, knockdown, recovery. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-102 — Billiards

**Core loop:** Aim, strike, pocket.

**Algorithm candidates:** collision impulse, spin, rules FSM. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, combat-interaction, specialized-gameplay, testing, ui-ux.

**Mechanic candidates:** MEC-027 Health and damage, MEC-072 Group tactics, MEC-099 HUD, MEC-159 Match rules and clock. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** table, balls, cue. Candidate recipes: AST-001 Humanoid player, AST-002 Humanoid NPC, AST-035 HUD and menu, AST-038 One shot SFX, AST-015 Natural terrain. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** legal shots, pockets, fouls. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-103 — Skateboarding

**Core loop:** Move, trick, land, score.

**Algorithm candidates:** surface contact, angular motion, combo. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, combat-interaction, specialized-gameplay, testing, ui-ux.

**Mechanic candidates:** MEC-027 Health and damage, MEC-072 Group tactics, MEC-099 HUD, MEC-159 Match rules and clock. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** skater, boards, park. Candidate recipes: AST-001 Humanoid player, AST-002 Humanoid NPC, AST-035 HUD and menu, AST-038 One shot SFX, AST-015 Natural terrain. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** landing, grind, scoring. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
