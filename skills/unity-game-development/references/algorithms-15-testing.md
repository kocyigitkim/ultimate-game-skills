# Testing, verification and evidence algorithms

Domain reference IDs: S03, S14, S19, S21, S36, S37 in [source registry](sources.md). Read [algorithm discovery](algorithm-discovery.md) before implementation. Select only applicable methods. For each chosen method define actual Unity version, data, edge cases, complexity and performance budget, acceptance tolerances and fallback. These are original implementation summaries and candidate test strategies, not pre-tested code.

## ALG-15-01 — Known-answer tests
- **Select:** Core algorithms.
- **Apply:** Use independently calculated small fixtures with precise expected outputs.
- **Verify:** Mutate implementation; test must fail; include boundary and negative input.

## ALG-15-02 — Property-based testing
- **Select:** Broad correctness.
- **Apply:** Generate valid/invalid inputs from defined domains; assert invariants and shrink failures where supported.
- **Verify:** Seed repeat, minimal counterexample, no vacuous property.

## ALG-15-03 — Metamorphic testing
- **Select:** No easy exact oracle.
- **Apply:** Transform input with known relation (translation, permutation, scaling where valid); compare outputs.
- **Verify:** Verify relation assumptions and detect deliberate violation.

## ALG-15-04 — Model-based state testing
- **Select:** Menu/quest/game state.
- **Apply:** Build abstract state model; generate legal/illegal transition sequences; compare real state.
- **Verify:** All required states/edges, forbidden actions and reset.

## ALG-15-05 — Pairwise combinatorial testing
- **Select:** Configuration matrix.
- **Apply:** Generate combinations covering pairs of parameters under constraints; add high-risk higher-order cases.
- **Verify:** Pair coverage and constraints; do not claim full Cartesian coverage.

## ALG-15-06 — Fuzzing / random action walks
- **Select:** Unexpected failures.
- **Apply:** Generate bounded seeded action sequences through real input; monitor crashes, invalid states and progress.
- **Verify:** Replay failing seed; time/resource cap; legal/illegal behavior separated.

## ALG-15-07 — Coverage-guided exploration
- **Select:** Rare game states.
- **Apply:** Maintain visited state/edge descriptors; prioritize novel reachable states; cap exploration.
- **Verify:** Coverage growth, fixed baseline, false novelty due to noisy values.

## ALG-15-08 — Fault injection
- **Select:** Recovery testing.
- **Apply:** Inject failed I/O, missing asset, network loss or controlled exception in isolated fixture.
- **Verify:** Expected recovery, no data loss, restore environment.

## ALG-15-09 — Mutation testing
- **Select:** Test strength.
- **Apply:** Change one semantic rule in disposable copy; run relevant tests; revert; report killed/surviving/equivalent.
- **Verify:** Baseline passes, mutant fails, original restored, no shipping mutations.

## ALG-15-10 — Record/replay
- **Select:** Reproduce gameplay failure.
- **Apply:** Capture tick input, seed, build and snapshots; replay with tolerances; compare divergence.
- **Verify:** Same environment, exact bug repro, post-fix and divergent state handling.

## ALG-15-11 — Vision-based playtest
- **Select:** Player-view usability.
- **Apply:** Capture frames and send normal inputs, observe action-result progression; no hidden state for decision.
- **Verify:** Actual frame advance, complete loop, UI and objective discovery.

## ALG-15-12 — State-aware playtest
- **Select:** Deep gameplay exploration.
- **Apply:** Read authorized runtime state plus inputs; explore valid actions with scripted/planning policy.
- **Verify:** Normal input path for full runs, no debug bypass, coverage metrics.

## ALG-15-13 — Visual pixel difference
- **Select:** Deterministic render regression.
- **Apply:** Capture fixed camera/time/settings; compare pixel tolerance/mask against approved baseline.
- **Verify:** Known shader break detected, platform variance handled, no silent rebaseline.

## ALG-15-14 — SSIM comparison
- **Select:** Perceptual image similarity.
- **Apply:** Compare structural similarity on aligned captures; choose thresholds via known acceptable differences.
- **Verify:** Known degradation and acceptable variations; semantic review separate.

## ALG-15-15 — Temporal visual inspection
- **Select:** Animation/camera regression.
- **Apply:** Capture real frame sequence; inspect pose/contact, jitter, flicker and transition boundaries.
- **Verify:** Known foot slip, stutter, clipping; frame timestamps and coverage.

## ALG-15-16 — Soak and stress tests
- **Select:** Long sessions and peak load.
- **Apply:** Run representative repeated sessions and extreme valid workloads; monitor trends, crashes and memory.
- **Verify:** Actual duration, workload, stable resource use and recovery.

## ALG-15-17 — Frame-time percentile benchmark
- **Select:** Runtime performance.
- **Apply:** Record same Player workload after warmup; summarize median, p95/p99 and budget violations.
- **Verify:** Repeat trials, hardware/config match, compare baseline and regressions.

## ALG-15-18 — Confidence interval estimation
- **Select:** Stochastic test reporting.
- **Apply:** Report sample size and uncertainty; use appropriate interval or bootstrap for metric and sampling design.
- **Verify:** Known data, reproducible resample, no overclaim from small sample.

