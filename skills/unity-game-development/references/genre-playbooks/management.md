# Management development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

One resource flows through a complete service or production chain. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Clock**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **inventory/resource ledger**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **jobs and queues**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **placement**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **demand and pricing**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **staff/agent decisions**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **UI**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
8. Implement and verify **persistence**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate Pure C# simulation, ScriptableObject definitions, Tilemap/grid, Jobs if measured. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Check throughput against capacity, conservation, blocked chains, queue recovery and idle progression.
- Negative and adversarial fixtures: Deadlocked queue; negative inventory; money printing; scheduling starvation; offline overflow.
- Build a dedicated fixture: Source, buffer, service, sink and breakdown fixture. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-059 — City builder

**Core loop:** Zone, build, service, grow.

**Algorithm candidates:** road graph, traffic, demand, agent model. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, level-design, network-save, progression-balance, simulation-systems, systems-and-genres, world-terrain.

**Mechanic candidates:** MEC-051 Resource production, MEC-052 Dynamic pricing, MEC-054 Grid placement, MEC-071 Utility schedules, MEC-096 Save and load, MEC-141 Road intersection, MEC-129 Traffic following. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** roads, buildings, UI. Candidate recipes: AST-027 Building pieces, AST-024 Pickup item, AST-035 HUD and menu, AST-012 Modular building kit. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** routing, service coverage, long-run economy. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-060 — Colony simulator

**Core loop:** Assign tasks, survive, expand.

**Algorithm candidates:** job scheduler, utility AI, resources. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, level-design, network-save, progression-balance, simulation-systems, systems-and-genres, world-terrain.

**Mechanic candidates:** MEC-051 Resource production, MEC-052 Dynamic pricing, MEC-054 Grid placement, MEC-071 Utility schedules, MEC-096 Save and load, MEC-141 Road intersection, MEC-129 Traffic following. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** colonists, structures, terrain. Candidate recipes: AST-027 Building pieces, AST-024 Pickup item, AST-035 HUD and menu, AST-012 Modular building kit. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** task starvation, survival, saves. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-061 — Factory automation

**Core loop:** Design production chains, optimize throughput.

**Algorithm candidates:** flow network, queues, discrete event. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, level-design, network-save, network-security, operations-simulation, progression-balance, simulation-systems, systems-and-genres.

**Mechanic candidates:** MEC-051 Resource production, MEC-052 Dynamic pricing, MEC-054 Grid placement, MEC-071 Utility schedules, MEC-096 Save and load, MEC-136 Production chain, MEC-137 Service queue, MEC-139 Construction cost transaction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** machines, conveyors, resources. Candidate recipes: AST-027 Building pieces, AST-024 Pickup item, AST-035 HUD and menu, AST-012 Modular building kit. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** mass conservation, throughput, deadlock. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-062 — Tycoon

**Core loop:** Build business, serve customers, reinvest.

**Algorithm candidates:** queueing, demand, budget model. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, level-design, network-save, network-security, operations-simulation, progression-balance, simulation-systems, systems-and-genres.

**Mechanic candidates:** MEC-051 Resource production, MEC-052 Dynamic pricing, MEC-054 Grid placement, MEC-071 Utility schedules, MEC-096 Save and load, MEC-136 Production chain, MEC-137 Service queue, MEC-139 Construction cost transaction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** facility, customers, UI. Candidate recipes: AST-027 Building pieces, AST-024 Pickup item, AST-035 HUD and menu, AST-012 Modular building kit. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** cash ledger, service, scaling. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-063 — Hospital management

**Core loop:** Assign staff, patients, resources.

**Algorithm candidates:** queues, scheduling, priority. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, level-design, network-save, network-security, operations-simulation, progression-balance, simulation-systems, systems-and-genres.

**Mechanic candidates:** MEC-051 Resource production, MEC-052 Dynamic pricing, MEC-054 Grid placement, MEC-071 Utility schedules, MEC-096 Save and load, MEC-136 Production chain, MEC-137 Service queue, MEC-139 Construction cost transaction, MEC-130 Job assignment. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** rooms, staff, icons. Candidate recipes: AST-027 Building pieces, AST-024 Pickup item, AST-035 HUD and menu, AST-012 Modular building kit. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** patient flow, queue starvation, financial ledger. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-064 — Restaurant management

**Core loop:** Prepare orders, serve, upgrade.

**Algorithm candidates:** job DAG, queue, scheduling. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, level-design, network-save, network-security, operations-simulation, progression-balance, simulation-systems, systems-and-genres.

**Mechanic candidates:** MEC-051 Resource production, MEC-052 Dynamic pricing, MEC-054 Grid placement, MEC-071 Utility schedules, MEC-096 Save and load, MEC-136 Production chain, MEC-137 Service queue, MEC-139 Construction cost transaction, MEC-130 Job assignment. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** food, kitchen, diners. Candidate recipes: AST-027 Building pieces, AST-024 Pickup item, AST-035 HUD and menu, AST-012 Modular building kit. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** order completion, resource count, queue. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-065 — Logistics management

**Core loop:** Route freight, assign vehicles, fulfill.

**Algorithm candidates:** VRP, shortest path, inventory. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, level-design, network-save, network-security, operations-simulation, progression-balance, simulation-systems, systems-and-genres, world-terrain.

**Mechanic candidates:** MEC-051 Resource production, MEC-052 Dynamic pricing, MEC-054 Grid placement, MEC-071 Utility schedules, MEC-096 Save and load, MEC-141 Road intersection, MEC-129 Traffic following, MEC-136 Production chain, MEC-137 Service queue, MEC-139 Construction cost transaction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** vehicles, depots, maps. Candidate recipes: AST-027 Building pieces, AST-024 Pickup item, AST-035 HUD and menu, AST-012 Modular building kit. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** capacity, delivery constraints, inventory conservation. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-066 — Theme park management

**Core loop:** Build attractions, manage guests.

**Algorithm candidates:** queueing, graph, utility AI. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, level-design, network-save, network-security, operations-simulation, progression-balance, simulation-systems, systems-and-genres.

**Mechanic candidates:** MEC-051 Resource production, MEC-052 Dynamic pricing, MEC-054 Grid placement, MEC-071 Utility schedules, MEC-096 Save and load, MEC-136 Production chain, MEC-137 Service queue, MEC-139 Construction cost transaction, MEC-130 Job assignment. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** rides, paths, guests. Candidate recipes: AST-027 Building pieces, AST-024 Pickup item, AST-035 HUD and menu, AST-012 Modular building kit. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** queue, connectivity, budgets. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
