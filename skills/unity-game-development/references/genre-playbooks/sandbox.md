# Sandbox development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

Create, modify and reload a small world region without corrupting it. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Spatial representation**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **placement and removal**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **physics**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **chunk mesh updates**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **persistence**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **tools**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **world exploration and performance**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate Unity meshes, MeshCollider or simplified colliders, Jobs/Burst when profiling warrants, scene streaming. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Validate edit identity, boundaries and neighbor seams, connectivity and saved world state, long repeated edits.
- Negative and adversarial fixtures: Cracks; stale collider; chunk race; lost edit; memory growth.
- Build a dedicated fixture: Adjacent chunk boundary, edit/remove, reload and stress edit fixture. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-071 — Voxel sandbox

**Core loop:** Mine, build, explore.

**Algorithm candidates:** greedy meshing, chunk streaming, voxel raycast. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: geometry-spatial, level-design, network-save, network-security, physics, simulation-systems, systems-and-genres, world-simulation, world-terrain.

**Mechanic candidates:** MEC-054 Grid placement, MEC-057 Destruction, MEC-058 Chunk streaming, MEC-060 Voxel editing, MEC-096 Save and load, MEC-145 Destructible support graph, MEC-139 Construction cost transaction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** block materials, tools, icons. Candidate recipes: AST-019 Voxel block materials, AST-027 Building pieces, AST-025 Destructible prop, AST-032 PBR surface. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** chunk seams, edit persistence, physics. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-072 — Destruction sandbox

**Core loop:** Interact, break, observe.

**Algorithm candidates:** fracture, constraint break, debris pooling. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: geometry-spatial, level-design, network-save, network-security, physics, simulation-systems, systems-and-genres, world-simulation, world-terrain.

**Mechanic candidates:** MEC-054 Grid placement, MEC-057 Destruction, MEC-058 Chunk streaming, MEC-060 Voxel editing, MEC-096 Save and load, MEC-145 Destructible support graph, MEC-139 Construction cost transaction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** destructible meshes, effects. Candidate recipes: AST-019 Voxel block materials, AST-027 Building pieces, AST-025 Destructible prop, AST-032 PBR surface. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** fragment budget, collisions, replay. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-073 — Building sandbox

**Core loop:** Place, snap, connect, save.

**Algorithm candidates:** spatial hash, support graph, placement constraints. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: geometry-spatial, level-design, network-save, network-security, physics, simulation-systems, systems-and-genres, world-simulation, world-terrain.

**Mechanic candidates:** MEC-054 Grid placement, MEC-057 Destruction, MEC-058 Chunk streaming, MEC-060 Voxel editing, MEC-096 Save and load, MEC-145 Destructible support graph, MEC-139 Construction cost transaction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** modular construction kit. Candidate recipes: AST-019 Voxel block materials, AST-027 Building pieces, AST-025 Destructible prop, AST-032 PBR surface. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** snap accuracy, overlap, save. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-074 — God game

**Core loop:** Modify world, watch agents evolve.

**Algorithm candidates:** agent simulation, diffusion, resource graph. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: level-design, network-save, physics, systems-and-genres, world-simulation, world-terrain.

**Mechanic candidates:** MEC-054 Grid placement, MEC-057 Destruction, MEC-058 Chunk streaming, MEC-060 Voxel editing, MEC-096 Save and load. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** terrain, inhabitants, effects. Candidate recipes: AST-019 Voxel block materials, AST-027 Building pieces, AST-025 Destructible prop, AST-032 PBR surface. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** simulation invariants, scaling. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
