# Advanced verification, measurement and exploration

Domain reference IDs: S51, S52, S56, S57 in [source registry](sources.md). Use [algorithm discovery](algorithm-discovery.md) to verify the exact method before implementation. These are original summaries and candidate tests, not pre-tested code. Use Unity-native solutions first. Define concrete numerical tolerances, complexity and target budgets before production.

## ALG-27-01 — Boundary-value equivalence classes
- **Select:** Mechanic inputs and limits.
- **Apply:** Partition legal and illegal ranges and select endpoints plus just-inside/outside cases.
- **Verify:** Check each requirement has cases for relevant partitions and edge failures.

## ALG-27-02 — Decision table testing
- **Select:** Interacting gameplay rules.
- **Apply:** Enumerate condition combinations and expected actions; reduce impossible cases with justification.
- **Verify:** Inject wrong action and verify table catches it.

## ALG-27-03 — MC/DC-inspired rule checks
- **Select:** High-risk compound rules.
- **Apply:** Toggle individual conditions while holding others fixed where possible.
- **Verify:** Verify each condition can independently affect outcome or document dependency.

## ALG-27-04 — Delta debugging
- **Select:** Minimize reproducible failure.
- **Apply:** Remove chunks of input trace while preserving same failure signature; cap runs.
- **Verify:** Replay minimized and original traces; ensure unrelated failure not substituted.

## ALG-27-05 — State hashing for replay divergence
- **Select:** Compare deterministic or quantized states.
- **Apply:** Serialize canonical ordered observable state and hash each checkpoint.
- **Verify:** Inject one field difference and compare first divergence; handle non-deterministic fields explicitly.

## ALG-27-06 — Differential testing
- **Select:** Two implementations or solver oracle.
- **Apply:** Run same fixtures through reference and optimized implementation; compare within tolerances.
- **Verify:** Inject discrepant output and verify report; avoid common-mode reference errors.

## ALG-27-07 — Metamorphic geometry invariance
- **Select:** Spatial math without exact oracle.
- **Apply:** Translate or rotate fixture and compare equivalent results where semantics permit.
- **Verify:** Test known invariant and deliberately axis-biased implementation.

## ALG-27-08 — Sequential probability ratio test
- **Select:** Repeated stochastic pass-rate experiments.
- **Apply:** Predefine hypotheses and error bounds; accumulate likelihood ratio and stop at boundary or cap.
- **Verify:** Simulate null and alternative distributions; report inconclusive capped cases.

## ALG-27-09 — Wilson interval
- **Select:** Uncertain success proportions.
- **Apply:** Compute interval for binomial successes; avoid claiming certainty from small samples.
- **Verify:** Compare known edge cases including zero and all successes.

## ALG-27-10 — Bootstrap confidence intervals
- **Select:** Skewed session metrics.
- **Apply:** Resample independent sessions, not correlated frames; compute percentile or appropriate interval.
- **Verify:** Check seeded reproducibility and compare on synthetic known distribution.

## ALG-27-11 — Benjamini-Hochberg correction
- **Select:** Many exploratory balance comparisons.
- **Apply:** Sort p-values and control false discovery rate under appropriate assumptions.
- **Verify:** Test known p-value list and clearly separate exploratory from confirmatory metrics.

## ALG-27-12 — Holdout seed evaluation
- **Select:** Procedural or balance tuning.
- **Apply:** Reserve fixed unseen seeds before optimization; never tune against final holdout.
- **Verify:** Check manifest separation and report generalization gap.

## ALG-27-13 — Risk-based test prioritization
- **Select:** Limited execution budget.
- **Apply:** Rank tests by severity, change impact, likelihood and runtime; always run mandatory critical cases.
- **Verify:** Simulate changed core and low-risk UI; ensure critical tests never excluded.

## ALG-27-14 — Dependency graph invalidation
- **Select:** Asset or code changes.
- **Apply:** Traverse reverse dependency edges from changed artifacts; invalidate affected evidence and gates.
- **Verify:** Test transitive dependency, cycle and deleted reference cases.

## ALG-27-15 — Flaky test detection
- **Select:** Inconsistent automation results.
- **Apply:** Repeat isolated test under controlled seeds and environment; classify rather than silently retry green.
- **Verify:** Inject nondeterministic failure and report rate with conditions.

## ALG-27-16 — PCG quality diversity controllability benchmark
- **Select:** Evaluate content generators.
- **Apply:** Define independent quality checks, behavior descriptors and requested control parameters; benchmark fixed and held-out seeds.
- **Verify:** Reject invalid content regardless of diversity; report runtime and failure rates.
