# Research, release and lifecycle methods

Domain reference IDs: S01, S02, S10, S14, S15, S27, S33, S38 in [source registry](sources.md). Read [algorithm discovery](algorithm-discovery.md) before implementation. Select only applicable methods. For each chosen method define actual Unity version, data, edge cases, complexity and performance budget, acceptance tolerances and fallback. These are original implementation summaries and candidate test strategies, not pre-tested code.

## ALG-16-01 — Structured review coding
- **Select:** Idea research.
- **Apply:** Define themes, code sample of reviews, deduplicate and report counts/source bias.
- **Verify:** Independent spot review; distinguish observation from inferred need.

## ALG-16-02 — Weighted decision matrix
- **Select:** Concept/technology choices.
- **Apply:** Define criteria and weights before scoring; record evidence, sensitivity and veto constraints.
- **Verify:** Weights sum, hard constraints respected, rank sensitivity.

## ALG-16-03 — Risk-first prototype
- **Select:** Feasibility.
- **Apply:** Select largest uncertain claim; design smallest Unity experiment and measurable exit oracle.
- **Verify:** Actual playable artifact and result, not design document alone.

## ALG-16-04 — Vertical slice
- **Select:** Production proof.
- **Apply:** Integrate representative gameplay, art, UI, audio, performance and tests in small segment.
- **Verify:** Real build, final-like quality and independent review.

## ALG-16-05 — Requirements traceability
- **Select:** Completeness.
- **Apply:** Link stable requirement IDs to implementation, assets, tests, evidence and gates.
- **Verify:** No orphan mandatory requirement, stale evidence invalidated.

## ALG-16-06 — Change impact graph
- **Select:** Regression selection.
- **Apply:** Trace changed code/assets/settings to dependent requirements/scenes/tests; expand for uncertainty.
- **Verify:** Known dependency changes trigger expected tests; full critical smoke.

## ALG-16-07 — Build hash verification
- **Select:** Artifact identity.
- **Apply:** Compute SHA-256 for candidate/artifacts; tie tests to exact build hash.
- **Verify:** Hash changes on modification; packaged run matches recorded artifact.

## ALG-16-08 — Clean environment smoke
- **Select:** Release correctness.
- **Apply:** Install or extract exact package in clean target, launch, play representative path and exit.
- **Verify:** No editor dependency, missing module, broken save path or crash.

## ALG-16-09 — License provenance audit
- **Select:** Asset redistribution.
- **Apply:** Record exact source/terms/attribution and rights per asset/package; reject unknown rights.
- **Verify:** Manifest completeness, conflicting licenses flagged, restricted raw asset excluded.

## ALG-16-10 — Secret and debug audit
- **Select:** Release security.
- **Apply:** Search source/build configuration for secrets/test endpoints; inspect production permissions.
- **Verify:** No exposed credentials or debug bridge; authorized runtime functionality intact.

## ALG-16-11 — Reproducible build procedure
- **Select:** Delivery.
- **Apply:** Pin Unity/packages/settings, document commands and required inputs; rebuild in clean environment if possible.
- **Verify:** Actual rebuild and smoke; distinguish reproducibility from byte equality.

## ALG-16-12 — Skill evaluation regression
- **Select:** Skill quality.
- **Apply:** Run fixed prompts on supported hosts with/without skill; evaluate artifact and evidence behavior.
- **Verify:** No false completion/spending, correct routing, independent scoring and logs.

