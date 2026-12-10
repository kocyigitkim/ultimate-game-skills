# Automation development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

One player-built system transforms input into required output. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Formal component model**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **connections and constraints**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **execution clock**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **simulation**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **editor**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **solver or reference output**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **reset/save**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate Pure C# graph simulation, Unity UI, Grid/Tilemap, physics if required. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Check conservation and cycles, invalid connection, bounded execution, deterministic test output, undo.
- Negative and adversarial fixtures: Infinite loop; order dependence; duplicated signal; orphan connection.
- Build a dedicated fixture: Source, processing node, feedback cycle and output goal. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-139 — Programming game

**Core loop:** Write commands, simulate, solve.

**Algorithm candidates:** interpreter, sandbox, task graph. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: level-design, network-save, operations-simulation, simulation-systems, systems-and-genres, testing, ui-ux.

**Mechanic candidates:** MEC-051 Resource production, MEC-054 Grid placement, MEC-096 Save and load, MEC-099 HUD, MEC-164 Circuit and signal network, MEC-165 Programmable machine. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** code UI, bots, worlds. Candidate recipes: AST-027 Building pieces, AST-026 Tools and equipment, AST-035 HUD and menu, AST-031 Collectible icon. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** termination, sandbox, solution validity. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-140 — Engineering puzzle

**Core loop:** Design machine, simulate, optimize.

**Algorithm candidates:** graph, physics, constraints. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: level-design, network-save, operations-simulation, simulation-systems, systems-and-genres, testing, ui-ux.

**Mechanic candidates:** MEC-051 Resource production, MEC-054 Grid placement, MEC-096 Save and load, MEC-099 HUD, MEC-164 Circuit and signal network, MEC-165 Programmable machine. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** components, tools, UI. Candidate recipes: AST-027 Building pieces, AST-026 Tools and equipment, AST-035 HUD and menu, AST-031 Collectible icon. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** physical constraints, solution, reset. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
