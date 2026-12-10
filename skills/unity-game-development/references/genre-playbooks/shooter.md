# Shooter development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

A complete aim-fire-reload-target loop in a small arena. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Input and aim**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **hit resolution**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **weapon timing**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **target dummy**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **enemy perception**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **match/objective**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **map and spawn design**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
8. Implement and verify **weapon/content variants**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate Input System, Cinemachine, Physics.Raycast or Rigidbody projectile, AI Navigation. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Measure aim and hit correspondence, ammo conservation, friendly-fire rules, spawn safety, occlusion and actual controller use.
- Negative and adversarial fixtures: Wrong layer mask; duplicated hit; shots through cover; weapon swap cancels cost; unreadable targets.
- Build a dedicated fixture: Shooting range with walls, moving targets, varying distances and reload interruptions. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-007 — FPS

**Core loop:** Aim, move, fire, reload, win.

**Algorithm candidates:** raycast/projectile, recoil, hitbox, AI cover. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, audio-vfx, combat-interaction, graphics, movement, navigation-ai, network-security, physics.

**Mechanic candidates:** MEC-022 Hitscan, MEC-023 Projectile, MEC-027 Health and damage, MEC-067 Perception, MEC-069 Combat AI, MEC-108 Impact feedback, MEC-119 Weapon reload, MEC-120 Recoil and spread. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** weapon rigs, maps, audio. Candidate recipes: AST-026 Tools and equipment, AST-002 Humanoid NPC, AST-012 Modular building kit, AST-038 One shot SFX, AST-045 Combat particles. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** hit accuracy, reload, aim latency, complete match. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-008 — TPS

**Core loop:** Move, aim, use cover, defeat.

**Algorithm candidates:** camera collision, aim alignment, cover graph. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, audio-vfx, combat-interaction, graphics, movement, navigation-ai, network-security, physics.

**Mechanic candidates:** MEC-022 Hitscan, MEC-023 Projectile, MEC-027 Health and damage, MEC-067 Perception, MEC-069 Combat AI, MEC-108 Impact feedback, MEC-119 Weapon reload, MEC-120 Recoil and spread. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** characters, weapons, cover kits. Candidate recipes: AST-026 Tools and equipment, AST-002 Humanoid NPC, AST-012 Modular building kit, AST-038 One shot SFX, AST-045 Combat particles. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** occlusion, crosshair alignment, shoulder swap. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-009 — Tactical shooter

**Core loop:** Plan, coordinate, execute rounds.

**Algorithm candidates:** sound propagation, navigation, server authority. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, audio-vfx, combat-interaction, graphics, movement, navigation-ai, network-security, physics.

**Mechanic candidates:** MEC-022 Hitscan, MEC-023 Projectile, MEC-027 Health and damage, MEC-067 Perception, MEC-069 Combat AI, MEC-108 Impact feedback, MEC-119 Weapon reload, MEC-120 Recoil and spread, MEC-125 Cover selection, MEC-126 Noise distraction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** maps, equipment, footsteps. Candidate recipes: AST-026 Tools and equipment, AST-002 Humanoid NPC, AST-012 Modular building kit, AST-038 One shot SFX, AST-045 Combat particles. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** round state, visibility, fair spawn, latency. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-010 — Arena shooter

**Core loop:** Acquire pickups, fight, respawn.

**Algorithm candidates:** spawn scoring, movement, projectile, item timer. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, audio-vfx, combat-interaction, graphics, movement, navigation-ai, network-security, physics.

**Mechanic candidates:** MEC-022 Hitscan, MEC-023 Projectile, MEC-027 Health and damage, MEC-067 Perception, MEC-069 Combat AI, MEC-108 Impact feedback, MEC-119 Weapon reload, MEC-120 Recoil and spread. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** arena, weapons, pickup icons. Candidate recipes: AST-026 Tools and equipment, AST-002 Humanoid NPC, AST-012 Modular building kit, AST-038 One shot SFX, AST-045 Combat particles. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** spawn safety, item timing, score rules. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-011 — Boomer shooter

**Core loop:** Explore, shoot, collect keys, exit.

**Algorithm candidates:** sector graph, hitscan, enemy FSM. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, audio-vfx, combat-interaction, graphics, movement, navigation-ai, network-security, physics.

**Mechanic candidates:** MEC-022 Hitscan, MEC-023 Projectile, MEC-027 Health and damage, MEC-067 Perception, MEC-069 Combat AI, MEC-108 Impact feedback, MEC-119 Weapon reload, MEC-120 Recoil and spread. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** retro sprites/models, modular maps. Candidate recipes: AST-026 Tools and equipment, AST-002 Humanoid NPC, AST-012 Modular building kit, AST-038 One shot SFX, AST-045 Combat particles. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** key reachability, secret routes, ammo budget. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-012 — Extraction shooter

**Core loop:** Enter, loot, survive, extract.

**Algorithm candidates:** inventory, extraction state, authority, persistence. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, audio-vfx, combat-interaction, graphics, movement, navigation-ai, network-runtime, network-save, network-security, physics.

**Mechanic candidates:** MEC-022 Hitscan, MEC-023 Projectile, MEC-027 Health and damage, MEC-067 Perception, MEC-069 Combat AI, MEC-108 Impact feedback, MEC-119 Weapon reload, MEC-120 Recoil and spread, MEC-125 Cover selection, MEC-126 Noise distraction, MEC-161 Server action authority, MEC-162 Spectator and replay. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** map, equipment, loot, UI. Candidate recipes: AST-026 Tools and equipment, AST-002 Humanoid NPC, AST-012 Modular building kit, AST-038 One shot SFX, AST-045 Combat particles. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** extraction atomicity, disconnect, item duplication. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-013 — Battle royale

**Core loop:** Land, loot, survive shrinking area.

**Algorithm candidates:** spatial interest, zone scheduling, matchmaking. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, audio-vfx, combat-interaction, graphics, movement, navigation-ai, network-runtime, network-save, network-security, physics.

**Mechanic candidates:** MEC-022 Hitscan, MEC-023 Projectile, MEC-027 Health and damage, MEC-067 Perception, MEC-069 Combat AI, MEC-108 Impact feedback, MEC-119 Weapon reload, MEC-120 Recoil and spread, MEC-161 Server action authority, MEC-162 Spectator and replay. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** large map, weapons, characters. Candidate recipes: AST-026 Tools and equipment, AST-002 Humanoid NPC, AST-012 Modular building kit, AST-038 One shot SFX, AST-045 Combat particles. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** last survivor, zone timing, server load. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-014 — Bullet hell

**Core loop:** Read pattern, dodge, shoot, survive.

**Algorithm candidates:** object pool, parametric trajectories, collision. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, audio-vfx, combat-interaction, graphics, navigation-ai, physics.

**Mechanic candidates:** MEC-022 Hitscan, MEC-023 Projectile, MEC-027 Health and damage, MEC-067 Perception, MEC-069 Combat AI, MEC-108 Impact feedback. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** bullet sprites, bosses, VFX. Candidate recipes: AST-026 Tools and equipment, AST-002 Humanoid NPC, AST-012 Modular building kit, AST-038 One shot SFX, AST-045 Combat particles. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** pattern solvability, dense projectile load. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-015 — Twin stick

**Core loop:** Move and aim independently, clear waves.

**Algorithm candidates:** independent input, wave FSM, steering. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, audio-vfx, combat-interaction, graphics, navigation-ai, physics.

**Mechanic candidates:** MEC-022 Hitscan, MEC-023 Projectile, MEC-027 Health and damage, MEC-067 Perception, MEC-069 Combat AI, MEC-108 Impact feedback. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** top-down sprites/models, arenas. Candidate recipes: AST-026 Tools and equipment, AST-002 Humanoid NPC, AST-012 Modular building kit, AST-038 One shot SFX, AST-045 Combat particles. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** dual input, wave progression, crowd load. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-016 — Rail shooter

**Core loop:** Track along route, aim, score.

**Algorithm candidates:** spline movement, spawn timeline, targeting. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, audio-vfx, combat-interaction, graphics, movement, navigation-ai, network-security, physics.

**Mechanic candidates:** MEC-022 Hitscan, MEC-023 Projectile, MEC-027 Health and damage, MEC-067 Perception, MEC-069 Combat AI, MEC-108 Impact feedback, MEC-119 Weapon reload, MEC-120 Recoil and spread. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** scenes, targets, camera rail. Candidate recipes: AST-026 Tools and equipment, AST-002 Humanoid NPC, AST-012 Modular building kit, AST-038 One shot SFX, AST-045 Combat particles. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** timeline reachability, missed shots, scoring. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-017 — Looter shooter

**Core loop:** Fight, loot, equip, repeat.

**Algorithm candidates:** weighted loot, rarity constraints, stat stacking. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, audio-vfx, combat-interaction, graphics, movement, navigation-ai, network-security, physics.

**Mechanic candidates:** MEC-022 Hitscan, MEC-023 Projectile, MEC-027 Health and damage, MEC-067 Perception, MEC-069 Combat AI, MEC-108 Impact feedback, MEC-119 Weapon reload, MEC-120 Recoil and spread. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** guns, gear, inventory UI. Candidate recipes: AST-026 Tools and equipment, AST-002 Humanoid NPC, AST-012 Modular building kit, AST-038 One shot SFX, AST-045 Combat particles. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** drop distribution, inventory, progression. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
