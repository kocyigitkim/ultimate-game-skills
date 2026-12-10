# Platformer development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

A small obstacle course with movement, jump and finish. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Input motor**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **ground probe**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **jump**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **camera**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **metrics gym**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **hazards**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **checkpoint**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
8. Implement and verify **blockout**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
9. Implement and verify **level progression and art**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate CharacterController or Rigidbody2D/3D, Tilemap, Cinemachine. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Measure jump apex/range, input latency, reachable platforms, camera visibility and recovery at target frame rates.
- Negative and adversarial fixtures: Coyote duplicate jump; tunneling; stuck slopes; camera hides hazard; impossible jumps.
- Build a dedicated fixture: Metrics gym with steps, moving platform, low ceiling, ledges, gaps and hazard. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-026 — 2D platformer

**Core loop:** Jump, traverse, collect, finish.

**Algorithm candidates:** 2D controller, coyote time, reachability. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-movement, level-design, movement, network-save, physics.

**Mechanic candidates:** MEC-001 Ground locomotion, MEC-004 Jump, MEC-014 Moving platforms, MEC-048 Checkpoints, MEC-017 Third person. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** tilesets, sprites, platforms. Candidate recipes: AST-006 2D character, AST-028 Tileset, AST-042 Locomotion clips, AST-030 Sprite effect, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** jump metrics, gaps, respawn, complete levels. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-027 — 3D platformer

**Core loop:** Move camera, jump, collect, explore.

**Algorithm candidates:** capsule sweep, camera occlusion, platform attachment. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-movement, level-design, movement, network-save, physics.

**Mechanic candidates:** MEC-001 Ground locomotion, MEC-004 Jump, MEC-014 Moving platforms, MEC-048 Checkpoints, MEC-017 Third person, MEC-114 Air control, MEC-113 Wall jump, MEC-115 Ledge hanging. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** hero, modular worlds, collectibles. Candidate recipes: AST-006 2D character, AST-028 Tileset, AST-042 Locomotion clips, AST-030 Sprite effect, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** moving platforms, camera, ledge reach. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-028 — Precision platformer

**Core loop:** Attempt challenge, fail, retry.

**Algorithm candidates:** input buffer, fixed tick, trajectory solver. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-movement, level-design, movement, network-save, physics.

**Mechanic candidates:** MEC-001 Ground locomotion, MEC-004 Jump, MEC-014 Moving platforms, MEC-048 Checkpoints, MEC-017 Third person, MEC-114 Air control, MEC-113 Wall jump, MEC-115 Ledge hanging. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** clear hazard tiles, effects. Candidate recipes: AST-006 2D character, AST-028 Tileset, AST-042 Locomotion clips, AST-030 Sprite effect, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** frame consistency, restart speed, required jump. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-029 — Puzzle platformer

**Core loop:** Observe, manipulate, traverse.

**Algorithm candidates:** state graph, physics puzzle, switches. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-movement, level-design, movement, network-save, physics.

**Mechanic candidates:** MEC-001 Ground locomotion, MEC-004 Jump, MEC-014 Moving platforms, MEC-048 Checkpoints, MEC-017 Third person. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** mechanisms, movable props, tiles. Candidate recipes: AST-006 2D character, AST-028 Tileset, AST-042 Locomotion clips, AST-030 Sprite effect, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** solver, reset, no softlock. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-030 — Cinematic platformer

**Core loop:** Traverse authored scenes, reveal story.

**Algorithm candidates:** animation state, camera rail, scripted events. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-movement, level-design, movement, network-save, physics.

**Mechanic candidates:** MEC-001 Ground locomotion, MEC-004 Jump, MEC-014 Moving platforms, MEC-048 Checkpoints, MEC-017 Third person. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** scene kit, cinematic characters. Candidate recipes: AST-006 2D character, AST-028 Tileset, AST-042 Locomotion clips, AST-030 Sprite effect, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** event order, skip, checkpoint. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-031 — Metroidvania

**Core loop:** Explore, unlock abilities, revisit.

**Algorithm candidates:** ability-gated graph, map, save. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, advanced-movement, level-design, movement, network-save, physics.

**Mechanic candidates:** MEC-001 Ground locomotion, MEC-004 Jump, MEC-014 Moving platforms, MEC-048 Checkpoints, MEC-017 Third person, MEC-146 Dungeon lock and key, MEC-114 Air control, MEC-113 Wall jump, MEC-115 Ledge hanging. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** biomes, enemies, doors, icons. Candidate recipes: AST-006 2D character, AST-028 Tileset, AST-042 Locomotion clips, AST-030 Sprite effect, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** lock-key reachability, backtracking, map state. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
