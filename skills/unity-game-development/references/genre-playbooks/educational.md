# Educational development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

One objective with feedback and measurable mastery evidence. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Learning objective**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **target audience and accuracy review**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **interaction**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **assessment**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **hints**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **error recovery**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **progression**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
8. Implement and verify **reporting**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate Unity UI, ScriptableObjects, scenario scene, local consent-aware logging. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Check content correctness against authority, assessment validity and accessible feedback; require expert review if high stakes.
- Negative and adversarial fixtures: False instruction; misleading real-world fidelity; memorization without learning; inaccessible task.
- Build a dedicated fixture: Known-answer scenario with incorrect path, explanation and retry. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-131 — Serious game

**Core loop:** Practice, receive feedback, improve.

**Algorithm candidates:** learning objectives, adaptive difficulty. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: level-design, narrative-social, network-save, ui-ux.

**Mechanic candidates:** MEC-101 Tutorial, MEC-099 HUD, MEC-096 Save and load, MEC-135 Tutorial mastery. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** licensed content, accessible UI. Candidate recipes: AST-035 HUD and menu, AST-026 Tools and equipment, AST-041 Voice, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** expert validation, learning assessment. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-132 — Training simulation

**Core loop:** Perform tasks in scenarios.

**Algorithm candidates:** procedure graph, feedback, telemetry. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, level-design, narrative-social, network-save, simulation-systems, ui-ux, world-terrain.

**Mechanic candidates:** MEC-101 Tutorial, MEC-099 HUD, MEC-096 Save and load, MEC-141 Road intersection, MEC-129 Traffic following, MEC-135 Tutorial mastery. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** domain assets, simulation controls. Candidate recipes: AST-035 HUD and menu, AST-026 Tools and equipment, AST-041 Voice, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** domain validation, task sequence, recovery. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-133 — Educational puzzle

**Core loop:** Solve concept tasks, learn.

**Algorithm candidates:** constraint solver, hint policy. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: level-design, narrative-social, network-save, ui-ux.

**Mechanic candidates:** MEC-101 Tutorial, MEC-099 HUD, MEC-096 Save and load, MEC-135 Tutorial mastery. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** symbols, UI, instructional assets. Candidate recipes: AST-035 HUD and menu, AST-026 Tools and equipment, AST-041 Voice, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** correctness, hint progression, accessibility. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
