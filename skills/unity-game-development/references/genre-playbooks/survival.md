# Survival development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

Collect a resource, craft, survive a hazard, save and restore. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Movement**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **resource nodes**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **inventory/crafting**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **health and needs**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **hazards**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **building**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **AI**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
8. Implement and verify **world generation**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
9. Implement and verify **persistence**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate Physics, Terrain/Tilemap, ScriptableObjects, Addressables if streaming warranted. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Check resource conservation, craft atomicity, survival timers, respawn, world consistency, co-op conflicts when applicable.
- Negative and adversarial fixtures: Unrecoverable starvation; duplication; disconnected spawn; inaccessible resource; save mismatch.
- Build a dedicated fixture: Small region with resource, shelter, threat, death/recovery and reload. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-067 — Survival crafting

**Core loop:** Gather, craft, eat, shelter.

**Algorithm candidates:** resource graph, inventory, needs. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-movement, combat-interaction, geometry-spatial, level-design, movement, network-save, network-security, physics, progression-balance, simulation-systems, systems-and-genres.

**Mechanic candidates:** MEC-001 Ground locomotion, MEC-027 Health and damage, MEC-038 Slot and stack inventory, MEC-041 Crafting, MEC-054 Grid placement, MEC-096 Save and load, MEC-145 Destructible support graph, MEC-139 Construction cost transaction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** tools, resources, environment. Candidate recipes: AST-015 Natural terrain, AST-016 Foliage, AST-024 Pickup item, AST-027 Building pieces, AST-002 Humanoid NPC. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** recipe legality, resource flow, survival. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-068 — Open world survival

**Core loop:** Explore, gather, build, endure.

**Algorithm candidates:** streaming, weather, survival stats. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-movement, combat-interaction, geometry-spatial, level-design, movement, network-save, network-security, physics, progression-balance, simulation-systems, systems-and-genres.

**Mechanic candidates:** MEC-001 Ground locomotion, MEC-027 Health and damage, MEC-038 Slot and stack inventory, MEC-041 Crafting, MEC-054 Grid placement, MEC-096 Save and load, MEC-145 Destructible support graph, MEC-139 Construction cost transaction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** biomes, structures, creatures. Candidate recipes: AST-015 Natural terrain, AST-016 Foliage, AST-024 Pickup item, AST-027 Building pieces, AST-002 Humanoid NPC. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** world seams, persistence, resource availability. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-069 — Base defense

**Core loop:** Build, upgrade, survive assaults.

**Algorithm candidates:** placement grid, wave schedule, pathfinding. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-movement, combat-interaction, geometry-spatial, level-design, movement, network-save, network-security, physics, progression-balance, simulation-systems, systems-and-genres.

**Mechanic candidates:** MEC-001 Ground locomotion, MEC-027 Health and damage, MEC-038 Slot and stack inventory, MEC-041 Crafting, MEC-054 Grid placement, MEC-096 Save and load, MEC-145 Destructible support graph, MEC-139 Construction cost transaction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** walls, turrets, enemies. Candidate recipes: AST-015 Natural terrain, AST-016 Foliage, AST-024 Pickup item, AST-027 Building pieces, AST-002 Humanoid NPC. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** placement, attack route, repair. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-070 — Cooperative survival

**Core loop:** Share resources, build, survive.

**Algorithm candidates:** authority, inventory transactions, team state. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-movement, combat-interaction, geometry-spatial, level-design, movement, network-runtime, network-save, network-security, physics, progression-balance, simulation-systems, systems-and-genres.

**Mechanic candidates:** MEC-001 Ground locomotion, MEC-027 Health and damage, MEC-038 Slot and stack inventory, MEC-041 Crafting, MEC-054 Grid placement, MEC-096 Save and load, MEC-145 Destructible support graph, MEC-139 Construction cost transaction, MEC-161 Server action authority, MEC-162 Spectator and replay. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** avatars, tools, base kit. Candidate recipes: AST-015 Natural terrain, AST-016 Foliage, AST-024 Pickup item, AST-027 Building pieces, AST-002 Humanoid NPC. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** disconnect, shared state, duplication. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
