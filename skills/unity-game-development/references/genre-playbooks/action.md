# Action development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

A responsive fight with one enemy and one meaningful defensive choice. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Movement and camera**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **hitbox windows**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **damage and recovery**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **enemy telegraph**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **encounter win/lose**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **chain encounters**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **progression if requested**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate Animator, Animation Rigging, Physics or Physics2D, Input System. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Compare timeline contact to damage events; test interrupted attacks and repeated input; check readable telegraphs at gameplay camera distance.
- Negative and adversarial fixtures: Unfair unseen hits; animation lock; permanent invulnerability; spam dominates.
- Build a dedicated fixture: Combat arena with target dummy, shielded enemy and two attackers. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-001 — Hack and slash

**Core loop:** Move, attack, chain, evade, reward.

**Algorithm candidates:** combo, hitbox, animation cancel, targeting. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, combat-interaction, graphics, navigation-ai, physics, specialized-gameplay, systems-and-genres, testing.

**Mechanic candidates:** MEC-021 Melee hit, MEC-025 Block and parry, MEC-027 Health and damage, MEC-069 Combat AI, MEC-108 Impact feedback, MEC-118 Knockback recovery, MEC-121 Charge attack, MEC-124 Round and rematch. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** characters, weapons, arenas, impact VFX. Candidate recipes: AST-001 Humanoid player, AST-002 Humanoid NPC, AST-026 Tools and equipment, AST-043 Interaction clips, AST-045 Combat particles. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** hit windows, combo legality, recovery, encounter clear. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-002 — Beat em up

**Core loop:** Advance, crowd control, defeat waves.

**Algorithm candidates:** lane movement, crowd steering, encounter gates. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, combat-interaction, graphics, navigation-ai, physics, specialized-gameplay, systems-and-genres, testing.

**Mechanic candidates:** MEC-021 Melee hit, MEC-025 Block and parry, MEC-027 Health and damage, MEC-069 Combat AI, MEC-108 Impact feedback, MEC-118 Knockback recovery, MEC-121 Charge attack, MEC-124 Round and rematch. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** fighters, street kits, enemies, VFX. Candidate recipes: AST-001 Humanoid player, AST-002 Humanoid NPC, AST-026 Tools and equipment, AST-043 Interaction clips, AST-045 Combat particles. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** all waves clear, knockback, co-op camera. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-003 — Character action

**Core loop:** Learn enemy tells, chain style moves.

**Algorithm candidates:** combo graph, score multiplier, lock-on. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, combat-interaction, graphics, navigation-ai, physics, specialized-gameplay, systems-and-genres, testing.

**Mechanic candidates:** MEC-021 Melee hit, MEC-025 Block and parry, MEC-027 Health and damage, MEC-069 Combat AI, MEC-108 Impact feedback, MEC-118 Knockback recovery, MEC-121 Charge attack, MEC-124 Round and rematch. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** hero rigs, enemy rigs, arena. Candidate recipes: AST-001 Humanoid player, AST-002 Humanoid NPC, AST-026 Tools and equipment, AST-043 Interaction clips, AST-045 Combat particles. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** style scoring, cancel rules, boss phase reachability. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-004 — Soulslike

**Core loop:** Explore, commit attacks, recover, improve.

**Algorithm candidates:** stamina, invulnerability windows, checkpoint, boss FSM. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, combat-interaction, graphics, navigation-ai, physics, specialized-gameplay, systems-and-genres, testing.

**Mechanic candidates:** MEC-021 Melee hit, MEC-025 Block and parry, MEC-027 Health and damage, MEC-069 Combat AI, MEC-108 Impact feedback, MEC-118 Knockback recovery, MEC-121 Charge attack, MEC-124 Round and rematch. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** world kits, bosses, weapons, armor. Candidate recipes: AST-001 Humanoid player, AST-002 Humanoid NPC, AST-026 Tools and equipment, AST-043 Interaction clips, AST-045 Combat particles. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** telegraphs, stamina boundaries, death recovery. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-005 — Monster hunting

**Core loop:** Track, prepare, hunt, craft.

**Algorithm candidates:** part damage, behavior tree, loot table. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, audio-vfx, combat-interaction, graphics, narrative-social, navigation-ai, network-save, physics, progression-balance.

**Mechanic candidates:** MEC-021 Melee hit, MEC-025 Block and parry, MEC-027 Health and damage, MEC-069 Combat AI, MEC-108 Impact feedback, MEC-133 Run meta progression, MEC-131 Branching narrative. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** creatures, habitats, equipment. Candidate recipes: AST-001 Humanoid player, AST-002 Humanoid NPC, AST-026 Tools and equipment, AST-043 Interaction clips, AST-045 Combat particles. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** part break, phase changes, crafting conservation. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-006 — Musou

**Core loop:** Traverse battlefield, defeat formations.

**Algorithm candidates:** spatial partition, crowd AI, pooled attacks. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, combat-interaction, graphics, navigation-ai, physics.

**Mechanic candidates:** MEC-021 Melee hit, MEC-025 Block and parry, MEC-027 Health and damage, MEC-069 Combat AI, MEC-108 Impact feedback. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** troops, battlefield, effects. Candidate recipes: AST-001 Humanoid player, AST-002 Humanoid NPC, AST-026 Tools and equipment, AST-043 Interaction clips, AST-045 Combat particles. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** crowd load, objective transitions, targeting. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
