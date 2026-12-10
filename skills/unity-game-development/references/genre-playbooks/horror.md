# Horror development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

Explore, perceive a threat, make an escape or hide choice. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Atmosphere baseline**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **movement**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **light/audio**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **threat perception**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **hiding/escape**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **encounter director**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **level pacing**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
8. Implement and verify **recovery**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate URP/HDRP according to target, AudioMixer, Physics, AI Navigation, Timeline where appropriate. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Measure threat cue readability, escape path feasibility, fair perception, darkness accessibility and pacing; human fear not inferred from bot.
- Negative and adversarial fixtures: Random unavoidable death; loudness spikes; invisible route; repetitive jumpscare; motion discomfort.
- Build a dedicated fixture: Dark route with safe area, sound cue, pursuer, hiding and escape. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-079 — Psychological horror

**Core loop:** Explore, uncover, sustain tension.

**Algorithm candidates:** tension curve, encounter scheduling, audio. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, advanced-movement, audio-vfx, level-design, movement, navigation-ai, network-save.

**Mechanic candidates:** MEC-001 Ground locomotion, MEC-067 Perception, MEC-068 Chase and search, MEC-107 Spatial sound, MEC-048 Checkpoints, MEC-125 Cover selection, MEC-126 Noise distraction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** atmospheric environments, props. Candidate recipes: AST-013 Interior room, AST-021 Sky and atmosphere, AST-002 Humanoid NPC, AST-039 Loop ambience, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** pacing, navigation, triggers. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-080 — Survival horror

**Core loop:** Manage resources, evade or fight, escape.

**Algorithm candidates:** scarcity economy, stealth, gated graph. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, advanced-movement, audio-vfx, geometry-spatial, level-design, movement, navigation-ai, network-save, network-security, physics, simulation-systems.

**Mechanic candidates:** MEC-001 Ground locomotion, MEC-067 Perception, MEC-068 Chase and search, MEC-107 Spatial sound, MEC-048 Checkpoints, MEC-125 Cover selection, MEC-126 Noise distraction, MEC-145 Destructible support graph, MEC-139 Construction cost transaction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** enemies, interior kits, items. Candidate recipes: AST-013 Interior room, AST-021 Sky and atmosphere, AST-002 Humanoid NPC, AST-039 Loop ambience, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** resource sufficiency, save, escape. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-081 — Stealth horror

**Core loop:** Hide, observe, evade.

**Algorithm candidates:** perception, LOS, noise, search FSM. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, advanced-movement, audio-vfx, level-design, movement, navigation-ai, network-save.

**Mechanic candidates:** MEC-001 Ground locomotion, MEC-067 Perception, MEC-068 Chase and search, MEC-107 Spatial sound, MEC-048 Checkpoints, MEC-125 Cover selection, MEC-126 Noise distraction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** enemy, hiding spots, sound. Candidate recipes: AST-013 Interior room, AST-021 Sky and atmosphere, AST-002 Humanoid NPC, AST-039 Loop ambience, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** detection consistency, escape routes. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-082 — Multiplayer horror

**Core loop:** Cooperate or hunt, complete objectives.

**Algorithm candidates:** asymmetric roles, authority, matchmaking. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, advanced-movement, audio-vfx, level-design, movement, navigation-ai, network-runtime, network-save, network-security.

**Mechanic candidates:** MEC-001 Ground locomotion, MEC-067 Perception, MEC-068 Chase and search, MEC-107 Spatial sound, MEC-048 Checkpoints, MEC-125 Cover selection, MEC-126 Noise distraction, MEC-161 Server action authority, MEC-162 Spectator and replay. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** characters, maps, effects. Candidate recipes: AST-013 Interior room, AST-021 Sky and atmosphere, AST-002 Humanoid NPC, AST-039 Loop ambience, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** role balance, reconnect, win states. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
