# Strategy development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

One tactical or economic decision changes a small match outcome. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Board/grid or nav**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **selection/orders**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **rule state**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **resources**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **enemy policy**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **victory**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **fog if needed**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
8. Implement and verify **scenario generator and balance**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate Tilemap or world grid, NavMesh, Jobs/Burst only after profiling, UI Toolkit/uGUI. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Compare legal actions and resource accounting; test unit path conflicts, fog boundaries, turn/time rules, win conditions.
- Negative and adversarial fixtures: Runaway economy; stale fog; unit jam; deadlock; impossible scenario.
- Build a dedicated fixture: Symmetric tiny map with blocked routes, resource source, two teams and objective. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-039 — RTS

**Core loop:** Gather, build, command, win.

**Algorithm candidates:** flow fields, formation, resource graph. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, navigation-ai, systems-and-genres, ui-ux.

**Mechanic candidates:** MEC-089 Grid movement, MEC-051 Resource production, MEC-072 Group tactics, MEC-086 Turn scheduler, MEC-099 HUD. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** units, structures, maps. Candidate recipes: AST-002 Humanoid NPC, AST-012 Modular building kit, AST-027 Building pieces, AST-035 HUD and menu, AST-037 Inventory and cards. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** unit pathing, build legality, AI strategy. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-040 — Turn based strategy

**Core loop:** Plan moves, resolve actions, end turn.

**Algorithm candidates:** grid search, turn FSM, influence map. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, navigation-ai, operations-simulation, simulation-systems, spatial-grid, specialized-gameplay, systems-and-genres, ui-ux.

**Mechanic candidates:** MEC-089 Grid movement, MEC-051 Resource production, MEC-072 Group tactics, MEC-086 Turn scheduler, MEC-099 HUD, MEC-144 Fog of war, MEC-130 Job assignment. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** units, tiles, UI. Candidate recipes: AST-002 Humanoid NPC, AST-012 Modular building kit, AST-027 Building pieces, AST-035 HUD and menu, AST-037 Inventory and cards. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** legal actions, AI completion, end conditions. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-041 — Grand strategy

**Core loop:** Manage states, diplomacy, war.

**Algorithm candidates:** graph, influence, agent simulation. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, navigation-ai, operations-simulation, simulation-systems, spatial-grid, specialized-gameplay, systems-and-genres, ui-ux.

**Mechanic candidates:** MEC-089 Grid movement, MEC-051 Resource production, MEC-072 Group tactics, MEC-086 Turn scheduler, MEC-099 HUD, MEC-144 Fog of war, MEC-130 Job assignment. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** maps, flags, dashboards. Candidate recipes: AST-002 Humanoid NPC, AST-012 Modular building kit, AST-027 Building pieces, AST-035 HUD and menu, AST-037 Inventory and cards. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** long simulation, resource conservation. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-042 — 4X

**Core loop:** Explore, expand, exploit, compete.

**Algorithm candidates:** procedural map, research DAG, diplomacy. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, navigation-ai, systems-and-genres, ui-ux.

**Mechanic candidates:** MEC-089 Grid movement, MEC-051 Resource production, MEC-072 Group tactics, MEC-086 Turn scheduler, MEC-099 HUD. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** tiles, units, cities, tech icons. Candidate recipes: AST-002 Humanoid NPC, AST-012 Modular building kit, AST-027 Building pieces, AST-035 HUD and menu, AST-037 Inventory and cards. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** map fairness, victory paths, AI turns. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-043 — Auto battler

**Core loop:** Buy, position, combine, simulate.

**Algorithm candidates:** shop sampling, combat resolution, matchmaking. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, navigation-ai, systems-and-genres, ui-ux.

**Mechanic candidates:** MEC-089 Grid movement, MEC-051 Resource production, MEC-072 Group tactics, MEC-086 Turn scheduler, MEC-099 HUD. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** units, board, shop UI. Candidate recipes: AST-002 Humanoid NPC, AST-012 Modular building kit, AST-027 Building pieces, AST-035 HUD and menu, AST-037 Inventory and cards. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** synergies, combat deterministic oracle, economy. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-044 — MOBA

**Core loop:** Choose hero, farm, team fight, objectives.

**Algorithm candidates:** lanes, minion AI, ability FSM, netcode. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, navigation-ai, operations-simulation, simulation-systems, spatial-grid, specialized-gameplay, systems-and-genres, ui-ux.

**Mechanic candidates:** MEC-089 Grid movement, MEC-051 Resource production, MEC-072 Group tactics, MEC-086 Turn scheduler, MEC-099 HUD, MEC-144 Fog of war, MEC-130 Job assignment. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** heroes, map, spells, HUD. Candidate recipes: AST-002 Humanoid NPC, AST-012 Modular building kit, AST-027 Building pieces, AST-035 HUD and menu, AST-037 Inventory and cards. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** ability timing, objective rules, network fairness. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-045 — Tower defense

**Core loop:** Build towers, survive waves.

**Algorithm candidates:** path validation, target priority, wave economy. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, navigation-ai, systems-and-genres, ui-ux.

**Mechanic candidates:** MEC-089 Grid movement, MEC-051 Resource production, MEC-072 Group tactics, MEC-086 Turn scheduler, MEC-099 HUD. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** towers, enemies, tracks, effects. Candidate recipes: AST-002 Humanoid NPC, AST-012 Modular building kit, AST-027 Building pieces, AST-035 HUD and menu, AST-037 Inventory and cards. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** route remains valid, damage, wave completion. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-046 — Wargame

**Core loop:** Plan movement, resolve engagements.

**Algorithm candidates:** hex graph, LOS, combat tables. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, navigation-ai, operations-simulation, simulation-systems, spatial-grid, specialized-gameplay, systems-and-genres, ui-ux.

**Mechanic candidates:** MEC-089 Grid movement, MEC-051 Resource production, MEC-072 Group tactics, MEC-086 Turn scheduler, MEC-099 HUD, MEC-144 Fog of war, MEC-130 Job assignment. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** map, unit markers, UI. Candidate recipes: AST-002 Humanoid NPC, AST-012 Modular building kit, AST-027 Building pieces, AST-035 HUD and menu, AST-037 Inventory and cards. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** rules, supply, legal movement. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-047 — Real time tactics

**Core loop:** Command squads, capture objectives.

**Algorithm candidates:** formation, influence, cover, behavior tree. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, navigation-ai, operations-simulation, simulation-systems, spatial-grid, specialized-gameplay, systems-and-genres, ui-ux.

**Mechanic candidates:** MEC-089 Grid movement, MEC-051 Resource production, MEC-072 Group tactics, MEC-086 Turn scheduler, MEC-099 HUD, MEC-144 Fog of war, MEC-130 Job assignment. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** squads, arenas, cover. Candidate recipes: AST-002 Humanoid NPC, AST-012 Modular building kit, AST-027 Building pieces, AST-035 HUD and menu, AST-037 Inventory and cards. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** objective logic, formation, pathfinding. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
