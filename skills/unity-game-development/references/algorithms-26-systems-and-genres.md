# Additional gameplay, simulation and data algorithms

Domain reference IDs: S39, S50, S56 in [source registry](sources.md). Use [algorithm discovery](algorithm-discovery.md) to verify the exact method before implementation. These are original summaries and candidate tests, not pre-tested code. Use Unity-native solutions first. Define concrete numerical tolerances, complexity and target budgets before production.

## ALG-26-01 — Alias method sampling
- **Select:** Large repeated weighted loot tables.
- **Apply:** Precompute probability and alias arrays; draw one bucket and one uniform value.
- **Verify:** Compare empirical distribution and zero weights; rebuild when table changes.

## ALG-26-02 — Reservoir sampling
- **Select:** Uniform choice from streaming candidates.
- **Apply:** Maintain bounded reservoir and replace with probability k/n as items arrive.
- **Verify:** Statistical uniformity test across varying stream lengths.

## ALG-26-03 — PCG or xoshiro random streams
- **Select:** Independent reproducible systems.
- **Apply:** Use documented PRNG and separate seeds for gameplay, generation and cosmetics; persist necessary state.
- **Verify:** Compare known vectors and repeat sessions; do not use for security.

## ALG-26-04 — Fixed-point arithmetic
- **Select:** Strict deterministic simulation.
- **Apply:** Represent bounded values as scaled integers with explicit rounding and overflow policy.
- **Verify:** Cross-platform known vectors, overflow and long-run drift tests.

## ALG-26-05 — Aho-Corasick matching
- **Select:** Large dialogue or word-puzzle dictionary.
- **Apply:** Build trie with failure links; scan once and report overlapping matches.
- **Verify:** Compare brute-force matches including Unicode policy and overlaps.

## ALG-26-06 — Min-cost max-flow
- **Select:** Allocate tasks or resource transport.
- **Apply:** Model capacities and costs; augment flow under explicit constraints.
- **Verify:** Compare tiny exhaustive assignment and conservation; test infeasible supply.

## ALG-26-07 — Union-find connectivity
- **Select:** Dynamic merging of connected components.
- **Apply:** Maintain parent/rank with path compression; use rebuild for arbitrary deletion.
- **Verify:** Compare with BFS after unions and deletion rebuilds.

## ALG-26-08 — Fenwick tree
- **Select:** Dynamic weighted selection or prefix sums.
- **Apply:** Maintain indexed cumulative sums and binary-lift for target weight.
- **Verify:** Compare naive sums after random updates and boundary values.

## ALG-26-09 — Segment tree
- **Select:** Range queries on mutable game data.
- **Apply:** Maintain associative aggregates over interval nodes; update changed leaves.
- **Verify:** Randomized comparison with direct range scans.

## ALG-26-10 — Hex cube rounding
- **Select:** Convert pointer positions to hex cells.
- **Apply:** Round cube coordinates and correct component with largest error to maintain sum zero.
- **Verify:** Test edges, negative coordinates and world-to-grid roundtrips.

## ALG-26-11 — Spline arc length lookup
- **Select:** Stable motion on curved paths.
- **Apply:** Sample cumulative distances and invert with binary search and interpolation.
- **Verify:** Measure speed variance and endpoint errors on sharp curves.

## ALG-26-12 — Catmull-Rom interpolation
- **Select:** Camera, path or race track curves.
- **Apply:** Build smooth interpolant through points, choose centripetal parameterization for irregular spacing.
- **Verify:** Check overshoot, duplicate points and continuity at joins.

## ALG-26-13 — Bezier de Casteljau evaluation
- **Select:** Authorable curve motions.
- **Apply:** Interpolate control points recursively; use derivative or arc-length table for speed.
- **Verify:** Compare endpoints and known curves; test degenerate control points.

## ALG-26-14 — Discrete event simulation
- **Select:** Economy or factory simulation.
- **Apply:** Queue timestamped events; process by stable order with explicit resource accounting.
- **Verify:** Compare against small timestep model and test simultaneous events.

## ALG-26-15 — Token bucket
- **Select:** Rate-limit actions or network commands.
- **Apply:** Refill tokens at fixed rate and consume on allowed actions; cap burst size.
- **Verify:** Test burst, long idle, clock reversal and sustained throughput.
