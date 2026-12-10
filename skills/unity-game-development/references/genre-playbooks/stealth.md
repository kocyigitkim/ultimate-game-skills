# Stealth development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

Reach an objective using concealment or distraction. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Movement/noise**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **perception**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **cover/visibility**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **alert states**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **distraction**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **patrol routes**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **objective and recovery**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate Physics LOS and trigger volumes, AI Navigation, AudioMixer. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Check LOS and occlusion, alert transitions, noise radius, alternate route and failure recovery.
- Negative and adversarial fixtures: AI sees through wall; impossible patrol timing; no feedback; search never ends.
- Build a dedicated fixture: Two patrol routes, light/cover zones, noise lure and exit. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-122 — Tactical stealth

**Core loop:** Observe, infiltrate, avoid detection.

**Algorithm candidates:** LOS, noise propagation, patrol FSM. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, audio-vfx, combat-interaction, level-design, movement, navigation-ai, physics, specialized-gameplay.

**Mechanic candidates:** MEC-003 Crouch and crawl, MEC-067 Perception, MEC-068 Chase and search, MEC-031 Stealth takedown, MEC-047 Quest, MEC-125 Cover selection, MEC-126 Noise distraction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** guards, facility, hiding spots. Candidate recipes: AST-012 Modular building kit, AST-002 Humanoid NPC, AST-038 One shot SFX, AST-039 Loop ambience. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** detection and recovery, path reach. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-123 — Social stealth

**Core loop:** Blend in, disguise, complete objectives.

**Algorithm candidates:** suspicion state, crowd behavior. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, audio-vfx, combat-interaction, level-design, movement, navigation-ai, physics, specialized-gameplay.

**Mechanic candidates:** MEC-003 Crouch and crawl, MEC-067 Perception, MEC-068 Chase and search, MEC-031 Stealth takedown, MEC-047 Quest, MEC-125 Cover selection, MEC-126 Noise distraction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** crowds, costumes, environment. Candidate recipes: AST-012 Modular building kit, AST-002 Humanoid NPC, AST-038 One shot SFX, AST-039 Loop ambience. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** suspicion consistency, disguise rules. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-124 — Immersive sim

**Core loop:** Use systemic tools, solve objectives.

**Algorithm candidates:** interaction graph, physics, AI, state model. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, combat-interaction, level-design, movement, navigation-ai, physics, specialized-gameplay.

**Mechanic candidates:** MEC-003 Crouch and crawl, MEC-067 Perception, MEC-068 Chase and search, MEC-031 Stealth takedown, MEC-047 Quest. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** modular spaces, tools, NPCs. Candidate recipes: AST-012 Modular building kit, AST-002 Humanoid NPC, AST-038 One shot SFX, AST-039 Loop ambience. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** multiple solution paths, emergent softlocks. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
