# Rhythm development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

One calibrated chart with timed inputs and clear scoring. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **DSP clock**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **chart parser**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **input timestamps**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **judgment windows**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **visual sync**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **score**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **calibration**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
8. Implement and verify **content and pause behavior**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate AudioSettings.dspTime, AudioSource.PlayScheduled, Input System. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Compare event times with chart, early/late windows, frame-rate independence and hardware latency.
- Negative and adversarial fixtures: Audio/visual drift; pause exploit; incorrect offset; missing notes.
- Build a dedicated fixture: Metronome chart with known timestamp boundaries and latency offset. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-119 — Rhythm action

**Core loop:** Hit beat inputs, score combos.

**Algorithm candidates:** DSP clock, timing windows, input calibration. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, render-audio, specialized-gameplay, ui-ux.

**Mechanic candidates:** MEC-099 HUD, MEC-106 Dynamic music, MEC-156 Beat chart and judgement, MEC-157 Hold note. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** licensed music, charts, effects. Candidate recipes: AST-040 Music and stems, AST-035 HUD and menu, AST-030 Sprite effect, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** latency, sync, accuracy, score. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-120 — Music game

**Core loop:** Perform notes, finish song.

**Algorithm candidates:** beat map, timing, score state. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, render-audio, specialized-gameplay, ui-ux.

**Mechanic candidates:** MEC-099 HUD, MEC-106 Dynamic music, MEC-156 Beat chart and judgement, MEC-157 Hold note. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** music, notes, UI. Candidate recipes: AST-040 Music and stems, AST-035 HUD and menu, AST-030 Sprite effect, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** pause/resume sync, chart legality. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-121 — Dance game

**Core loop:** Follow motion patterns, score.

**Algorithm candidates:** pose or input scoring, timing. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: audio-vfx, render-audio, specialized-gameplay, ui-ux.

**Mechanic candidates:** MEC-099 HUD, MEC-106 Dynamic music, MEC-156 Beat chart and judgement, MEC-157 Hold note. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** avatar, tracks, choreography. Candidate recipes: AST-040 Music and stems, AST-035 HUD and menu, AST-030 Sprite effect, AST-038 One shot SFX. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** device accuracy, timing, accessibility. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
