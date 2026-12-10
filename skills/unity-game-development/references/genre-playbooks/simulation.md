# Simulation development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

One closed input-state-output loop with measurable expected behavior. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Choose fidelity target**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **units and calibration**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **integrator or discrete events**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **controls**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **observables**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **scenarios**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **save and performance**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate FixedUpdate and Rigidbody, Mathematics/Jobs if justified, ScriptableObject, UI. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Validate against reference cases and units, timestep sensitivity, conserved quantities and numerical bounds.
- Negative and adversarial fixtures: Unstable integrator; unit conversion; unrealistic extrapolation; unbounded resource use.
- Build a dedicated fixture: Calibration scene with known expected input/output and boundary states. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-048 — Life simulator

**Core loop:** Manage needs, relationships, time.

**Algorithm candidates:** utility AI, scheduler, relationship graph. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: narrative-social, network-save, progression-balance, simulation-systems, ui-ux, world-simulation.

**Mechanic candidates:** MEC-096 Save and load, MEC-099 HUD, MEC-138 Crop growth, MEC-134 Reputation and faction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** avatars, homes, objects. Candidate recipes: AST-035 HUD and menu, AST-038 One shot SFX, AST-026 Tools and equipment. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** need bounds, schedules, save. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-049 — Vehicle simulator

**Core loop:** Operate vehicle realistically.

**Algorithm candidates:** physics, drivetrain, controls, instrumentation. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: network-save, ui-ux.

**Mechanic candidates:** MEC-096 Save and load, MEC-099 HUD. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** vehicle model, cockpit, environment. Candidate recipes: AST-035 HUD and menu, AST-038 One shot SFX, AST-026 Tools and equipment. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** measured handling, controls, state recovery. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-050 — Flight simulator

**Core loop:** Taxi, take off, navigate, land.

**Algorithm candidates:** lift/drag, quaternion, PID. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: network-save, ui-ux.

**Mechanic candidates:** MEC-096 Save and load, MEC-099 HUD. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** aircraft parts, cockpit, airports. Candidate recipes: AST-035 HUD and menu, AST-038 One shot SFX, AST-026 Tools and equipment. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** stall response, landing, controller mapping. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-051 — Train simulator

**Core loop:** Drive timetable, signal, stop.

**Algorithm candidates:** rail graph, braking, signal FSM. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, network-save, simulation-systems, ui-ux, world-terrain.

**Mechanic candidates:** MEC-096 Save and load, MEC-099 HUD, MEC-141 Road intersection, MEC-129 Traffic following. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** trains, tracks, stations. Candidate recipes: AST-035 HUD and menu, AST-038 One shot SFX, AST-026 Tools and equipment. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** signal rules, stop distance, schedule. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-052 — Ship simulator

**Core loop:** Navigate, steer, dock.

**Algorithm candidates:** buoyancy, drag, current, PID. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: network-save, physics, render-audio, ui-ux.

**Mechanic candidates:** MEC-096 Save and load, MEC-099 HUD, MEC-142 Water level and buoyancy. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** ships, water, ports. Candidate recipes: AST-035 HUD and menu, AST-038 One shot SFX, AST-026 Tools and equipment. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** stability, docking, collision. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-053 — Farming simulator

**Core loop:** Plant, grow, harvest, sell.

**Algorithm candidates:** calendar, growth state, weather, economy. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: narrative-social, network-save, progression-balance, simulation-systems, ui-ux, world-simulation.

**Mechanic candidates:** MEC-096 Save and load, MEC-099 HUD, MEC-138 Crop growth, MEC-134 Reputation and faction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** crops, farm tools, land. Candidate recipes: AST-035 HUD and menu, AST-038 One shot SFX, AST-026 Tools and equipment. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** growth, inventory, season transitions. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-054 — Business simulator

**Core loop:** Invest, operate, manage revenue.

**Algorithm candidates:** discrete event, demand, accounting. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: network-save, network-security, operations-simulation, simulation-systems, ui-ux.

**Mechanic candidates:** MEC-096 Save and load, MEC-099 HUD, MEC-136 Production chain, MEC-137 Service queue, MEC-139 Construction cost transaction. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** business props, dashboards. Candidate recipes: AST-035 HUD and menu, AST-038 One shot SFX, AST-026 Tools and equipment. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** ledger, pricing, long-run balance. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-055 — Physics sandbox

**Core loop:** Place objects, simulate, experiment.

**Algorithm candidates:** rigidbody, constraints, CCD. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: network-save, ui-ux.

**Mechanic candidates:** MEC-096 Save and load, MEC-099 HUD. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** physics props, tools. Candidate recipes: AST-035 HUD and menu, AST-038 One shot SFX, AST-026 Tools and equipment. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** stable constraints, reset, save. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-056 — Construction simulator

**Core loop:** Operate equipment, build tasks.

**Algorithm candidates:** IK, hydraulics approximation, task graph. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: network-save, ui-ux.

**Mechanic candidates:** MEC-096 Save and load, MEC-099 HUD. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** machinery, construction kit. Candidate recipes: AST-035 HUD and menu, AST-038 One shot SFX, AST-026 Tools and equipment. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** tool interaction, task order, collision. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-057 — Space simulator

**Core loop:** Fly, orbit, dock, trade.

**Algorithm candidates:** orbital integration, quaternion, docking. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: network-save, ui-ux.

**Mechanic candidates:** MEC-096 Save and load, MEC-099 HUD. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** ships, stations, space environment. Candidate recipes: AST-035 HUD and menu, AST-038 One shot SFX, AST-026 Tools and equipment. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** orbit error, docking, navigation. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-058 — Medical training

**Core loop:** Practice defined procedure in simulation.

**Algorithm candidates:** task graph, state validation, feedback. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, narrative-social, network-save, simulation-systems, ui-ux, world-terrain.

**Mechanic candidates:** MEC-096 Save and load, MEC-099 HUD, MEC-141 Road intersection, MEC-129 Traffic following, MEC-135 Tutorial mastery. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** licensed educational props, UI. Candidate recipes: AST-035 HUD and menu, AST-038 One shot SFX, AST-026 Tools and equipment. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** procedure reviewed by domain expert; no clinical accuracy claim without evidence. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
