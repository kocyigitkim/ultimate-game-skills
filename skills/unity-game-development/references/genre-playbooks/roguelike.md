# Roguelike development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

A seeded run with encounter, reward, failure and restart. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Run state**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **deterministic seed streams**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **room/encounter generator**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **combat**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **loot**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **modifiers**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **run end**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
8. Implement and verify **meta progression**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
9. Implement and verify **held-out validation**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate ScriptableObjects, Tilemap or modular scenes, seedable pure C# generators. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Test solvability on held-out seeds, loot bounds, run reset, meta state separation, replay reproducibility.
- Negative and adversarial fixtures: Unreachable exit; overpowered single strategy; failed run grants incorrect permanent reward.
- Build a dedicated fixture: Seed corpus with short rooms, reward choice and boss/exit. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-104 — Traditional roguelike

**Core loop:** Explore turns, fight, die, restart.

**Algorithm candidates:** grid FOV, dungeon generation, turn state. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, combat-interaction, level-design, narrative-social, network-save, progression-balance, systems-and-genres.

**Mechanic candidates:** MEC-063 Procedural dungeon, MEC-027 Health and damage, MEC-042 Loot, MEC-044 Experience and levels, MEC-096 Save and load, MEC-133 Run meta progression, MEC-131 Branching narrative. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** tiles, sprites, items. Candidate recipes: AST-018 Dungeon kit, AST-024 Pickup item, AST-002 Humanoid NPC, AST-045 Combat particles. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** seed solvability, turn order, permadeath. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-105 — Roguelite

**Core loop:** Fight, choose upgrades, repeat runs.

**Algorithm candidates:** procedural graph, weighted choices, meta progression. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, combat-interaction, level-design, narrative-social, network-save, progression-balance, systems-and-genres.

**Mechanic candidates:** MEC-063 Procedural dungeon, MEC-027 Health and damage, MEC-042 Loot, MEC-044 Experience and levels, MEC-096 Save and load, MEC-133 Run meta progression, MEC-131 Branching narrative. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** biomes, enemies, upgrades. Candidate recipes: AST-018 Dungeon kit, AST-024 Pickup item, AST-002 Humanoid NPC, AST-045 Combat particles. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** run loop, upgrade effects, saved progress. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-106 — Deckbuilding roguelike

**Core loop:** Draw, play, choose rewards, repeat.

**Algorithm candidates:** deck shuffle, encounter graph, state solver. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, board-puzzles, combat-interaction, level-design, narrative-social, network-save, network-security, progression-balance, specialized-gameplay, systems-and-genres, testing.

**Mechanic candidates:** MEC-063 Procedural dungeon, MEC-027 Health and damage, MEC-042 Loot, MEC-044 Experience and levels, MEC-096 Save and load, MEC-133 Run meta progression, MEC-131 Branching narrative, MEC-154 Card effect resolution, MEC-153 Hidden hand information, MEC-155 Draft and deck validation. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** cards, enemies, UI. Candidate recipes: AST-018 Dungeon kit, AST-024 Pickup item, AST-002 Humanoid NPC, AST-045 Combat particles. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** card legality, draw/exhaust, encounter reach. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-107 — Bullet heaven

**Core loop:** Move, survive waves, choose upgrades.

**Algorithm candidates:** pooling, spatial query, spawn schedule. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, combat-interaction, level-design, network-save, progression-balance, systems-and-genres.

**Mechanic candidates:** MEC-063 Procedural dungeon, MEC-027 Health and damage, MEC-042 Loot, MEC-044 Experience and levels, MEC-096 Save and load. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** enemies, projectiles, VFX. Candidate recipes: AST-018 Dungeon kit, AST-024 Pickup item, AST-002 Humanoid NPC, AST-045 Combat particles. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** performance under swarm, timer, upgrade rules. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
