# Algorithm discovery and admission

The bundled catalog is a curated starting point, not a complete enumeration of algorithms or a claim of runtime validation. Treat algorithms, design methods, production patterns and validation techniques as distinct categories. Do not assume one method is universally best.

1. Define the problem: inputs, outputs, invariants, dimensions, target device, scale, constraints, real-time budget, expected experience and failure costs.
2. Search official Unity docs for installed Editor/package versions, then original paper or author material, then established open-source implementations and benchmarks. Search alternatives and known failure cases. Do not rely on AI-generated summaries as sole evidence. Open original sources. Record URL, version/date, license, access date, and the claim supported. If offline, label claims unverified and choose a conservative supported method.
3. Compare at least two plausible approaches for high-risk choices; a trivial built-in solution needs no artificial comparison. Distinguish asymptotic analysis from measured performance. Consider correctness, CPU/GPU/memory, determinism, tuning, portability, license, integration cost and maintainability. Avoid library adoption if Unity already solves it.
4. Specify pseudocode, invariants, tolerance, degenerate inputs, complexity assumptions, test oracles, metrics and fallback. Identify whether it is a reference algorithm, a Unity-provided behavior or a custom implementation. Do not invent exact engine internals or APIs.
5. Prototype on a tiny fixture. Compare to a known-answer case or slower reference; then run adversarial inputs, randomized seeds, target scale, runtime visual observation and benchmark. Record results. For learned methods use held-out scenarios/seeds and compare with simple baselines.
6. Admit the method only after evidence; otherwise mark CANDIDATE, REJECTED or BLOCKED. Link the chosen method to requirements, test results and source. Update the project-specific catalog, not installed Skill files unless explicitly asked.
7. Revalidate if engine version, package, algorithm parameters, hardware or problem assumptions change.

## Record

Use `algorithmId`, `problem`, `kind`, `candidateSources`, `chosen`, `rejectedAlternatives`, `version`, `license`, `inputs`, `outputs`, `invariants`, `edgeCases`, `complexityAssumptions`, `unityIntegration`, `testOracle`, `benchmarks`, `fallback`, `evidence`, `status`. No source citation alone counts as a test.
