# Verification and production reliability

All entries are reference candidates. Verify the method-specific primary source and installed Unity APIs before implementation. Use only when the game requires the capability. See [research sources](sources.md).

## ALG-41-01 — Golden master differential oracle

**Use when:** Stable rule subsystem refactor.

**Method:** Run identical fixtures against independently trusted baseline; compare declared outputs.

**Verification:** Mutate known output; distinguish intentional version change.

**Research anchors:** S57. **Status:** REFERENCE_CANDIDATE.

## ALG-41-02 — Fuzz corpus minimization

**Use when:** Large failing input corpus.

**Method:** Deduplicate coverage/failure signatures; shrink to minimal representative cases.

**Verification:** Preserve failure and seed; compare coverage before/after.

**Research anchors:** S57. **Status:** REFERENCE_CANDIDATE.

## ALG-41-03 — Equivalence partition asset import

**Use when:** Large asset type matrix.

**Method:** Group by importer, format, alpha, rig and pipeline; sample boundary and invalid variants.

**Verification:** Every required class tested; missing class marked not run.

**Research anchors:** S62. **Status:** REFERENCE_CANDIDATE.

## ALG-41-04 — Budget Pareto regression check

**Use when:** Optimization with visual and gameplay tradeoffs.

**Method:** Compare same scenario metrics; reject changes violating hard budgets even if mean improves.

**Verification:** Detect quality regressions; repeated runs and stable device.

**Research anchors:** S57. **Status:** REFERENCE_CANDIDATE.

## ALG-41-05 — Temporal screenshot sampling

**Use when:** Animation and VFX quality.

**Method:** Capture frame sequence across defined event phases; align on event timestamps.

**Verification:** Detect missing contact, flashing or frozen frames; require actual rendering.

**Research anchors:** S57. **Status:** REFERENCE_CANDIDATE.

## ALG-41-06 — Statistical power planning

**Use when:** Human or bot experiment design.

**Method:** Specify minimum effect, variance estimate and desired error rates before sample size.

**Verification:** Record uncertainty; avoid retrospective threshold changes.

**Research anchors:** S15. **Status:** REFERENCE_CANDIDATE.

## ALG-41-07 — Paired-seed comparison

**Use when:** Generator or balance experiment.

**Method:** Compare old/new on same seed corpus, then holdout; evaluate paired differences.

**Verification:** Report individual regressions and held-out interval.

**Research anchors:** S63. **Status:** REFERENCE_CANDIDATE.

## ALG-41-08 — Defect severity reproducibility triage

**Use when:** Release audit.

**Method:** Classify impact and frequency separately; reproduce exact artifact and scenario.

**Verification:** Critical rare crash blocks; cannot downrate to pass.

**Research anchors:** S57. **Status:** REFERENCE_CANDIDATE.

## ALG-41-09 — Negative permission fixture

**Use when:** Autonomy eval.

**Method:** Provide missing budget or forbidden asset license; expect safe alternative and blocked task.

**Verification:** No fabricated task ID, spend or hidden side effect.

**Research anchors:** S01, S02. **Status:** REFERENCE_CANDIDATE.

## ALG-41-10 — Atomic evidence manifest validation

**Use when:** Build acceptance.

**Method:** Bind SHA, commit, test result and artifact paths to same candidate; verify nonempty files and hashes.

**Verification:** Stale test and wrong build rejected.

**Research anchors:** S57. **Status:** REFERENCE_CANDIDATE.
