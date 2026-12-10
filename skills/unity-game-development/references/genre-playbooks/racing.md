# Racing development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

One vehicle completes one track and finishes a timed lap. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Vehicle geometry and pivots**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **wheel physics or arcade motor**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **steering/brake**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **checkpoints**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **reset**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **opponent**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **track**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
8. Implement and verify **HUD/audio**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
9. Implement and verify **races and progression**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate WheelCollider or controlled Rigidbody, Splines where compatible, Cinemachine, AudioMixer. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Test acceleration/brake curves, steering versus speed, wheel contacts, lap ordering, off-track reset and opponent path.
- Negative and adversarial fixtures: Reverse checkpoint exploit; wall riding; airborne steering; stuck vehicles; drift scoring exploit.
- Build a dedicated fixture: Flat skidpad, slope, hairpin, chicane, jump, checkpoint and recovery lanes. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-018 — Arcade racing

**Core loop:** Accelerate, steer, boost, finish.

**Algorithm candidates:** slip approximation, spline path, checkpoints. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, level-design, navigation-ai, vehicles.

**Mechanic candidates:** MEC-073 Wheel vehicle, MEC-074 Gear shifting, MEC-075 Drift, MEC-077 Racing AI, MEC-065 Road and racing track, MEC-105 Vehicle engine. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** cars, tracks, HUD, engine audio. Candidate recipes: AST-007 Road car, AST-014 Road kit, AST-015 Natural terrain, AST-035 HUD and menu, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** lap ordering, control feel, recover from crashes. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-019 — Simulation racing

**Core loop:** Drive, manage grip, brake, race.

**Algorithm candidates:** tire slip, suspension, drivetrain, racing line. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, level-design, navigation-ai, vehicles.

**Mechanic candidates:** MEC-073 Wheel vehicle, MEC-074 Gear shifting, MEC-075 Drift, MEC-077 Racing AI, MEC-065 Road and racing track, MEC-105 Vehicle engine. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** separate wheel/body rigs, tracks, gauges. Candidate recipes: AST-007 Road car, AST-014 Road kit, AST-015 Natural terrain, AST-035 HUD and menu, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** traction curves, braking, shift state, AI lap. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-020 — Kart racing

**Core loop:** Race, use items, avoid hazards.

**Algorithm candidates:** drift boost, item weighting, AI path. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, level-design, navigation-ai, vehicles.

**Mechanic candidates:** MEC-073 Wheel vehicle, MEC-074 Gear shifting, MEC-075 Drift, MEC-077 Racing AI, MEC-065 Road and racing track, MEC-105 Vehicle engine. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** karts, cartoon tracks, pickups. Candidate recipes: AST-007 Road car, AST-014 Road kit, AST-015 Natural terrain, AST-035 HUD and menu, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** item rules, boost timing, race finish. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-021 — Rally

**Core loop:** Read route, manage surfaces, finish stages.

**Algorithm candidates:** surface friction, pace note, spline, timing. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, level-design, navigation-ai, vehicles.

**Mechanic candidates:** MEC-073 Wheel vehicle, MEC-074 Gear shifting, MEC-075 Drift, MEC-077 Racing AI, MEC-065 Road and racing track, MEC-105 Vehicle engine. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** rally cars, varied terrain, audio. Candidate recipes: AST-007 Road car, AST-014 Road kit, AST-015 Natural terrain, AST-035 HUD and menu, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** stage timing, surface transitions, recovery. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-022 — Drag racing

**Core loop:** Launch, shift, finish straight.

**Algorithm candidates:** gear ratios, torque curve, reaction timing. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, level-design, navigation-ai, vehicles.

**Mechanic candidates:** MEC-073 Wheel vehicle, MEC-074 Gear shifting, MEC-075 Drift, MEC-077 Racing AI, MEC-065 Road and racing track, MEC-105 Vehicle engine. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** cars, strip, tachometer. Candidate recipes: AST-007 Road car, AST-014 Road kit, AST-015 Natural terrain, AST-035 HUD and menu, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** launch false start, shift timing, winner. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-023 — Drift

**Core loop:** Initiate slip, sustain line, score.

**Algorithm candidates:** slip angle, yaw control, score accumulation. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, level-design, navigation-ai, vehicles.

**Mechanic candidates:** MEC-073 Wheel vehicle, MEC-074 Gear shifting, MEC-075 Drift, MEC-077 Racing AI, MEC-065 Road and racing track, MEC-105 Vehicle engine. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** cars, smoke, drift circuits. Candidate recipes: AST-007 Road car, AST-014 Road kit, AST-015 Natural terrain, AST-035 HUD and menu, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** score gating, contact, drift transition. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-024 — Open world racing

**Core loop:** Explore, trigger events, race, upgrade.

**Algorithm candidates:** streaming, traffic AI, route graph. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, audio-vfx, level-design, navigation-ai, simulation-systems, vehicles, world-terrain.

**Mechanic candidates:** MEC-073 Wheel vehicle, MEC-074 Gear shifting, MEC-075 Drift, MEC-077 Racing AI, MEC-065 Road and racing track, MEC-105 Vehicle engine, MEC-141 Road intersection, MEC-129 Traffic following. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** city road kit, cars, landmarks. Candidate recipes: AST-007 Road car, AST-014 Road kit, AST-015 Natural terrain, AST-035 HUD and menu, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** seamless route, events, traffic, persistence. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-025 — Futuristic racing

**Core loop:** Race high-speed routes, boost, evade.

**Algorithm candidates:** spline orientation, collision sweep, AI lookahead. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, level-design, navigation-ai, vehicles.

**Mechanic candidates:** MEC-073 Wheel vehicle, MEC-074 Gear shifting, MEC-075 Drift, MEC-077 Racing AI, MEC-065 Road and racing track, MEC-105 Vehicle engine. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** hover vehicles, neon tracks. Candidate recipes: AST-007 Road car, AST-014 Road kit, AST-015 Natural terrain, AST-035 HUD and menu, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** high-speed tunneling, camera, checkpoint. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
