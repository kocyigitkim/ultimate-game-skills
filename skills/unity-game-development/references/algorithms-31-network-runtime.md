# Online runtime and synchronization

Domain references: S61 in [source registry](sources.md). These are candidate methods, not tested implementations. Verify the exact primary method and installed Unity version with [algorithm discovery](algorithm-discovery.md). Use the simplest applicable method.

## ALG-31-01 — Snapshot extrapolation
- **Select:** Temporary missing remote snapshots
- **Apply:** Predict short motion from recent velocity within bounded horizon; stop or reconcile on new data
- **Verify:** Inject lost packets and direction changes; measure visible error and correction

## ALG-31-02 — Adaptive interpolation buffer
- **Select:** Variable network jitter
- **Apply:** Estimate arrival variance and adjust buffered render time within min/max; avoid oscillation
- **Verify:** Test jitter traces, loss, added latency and smoothness

## ALG-31-03 — Sequence-number input deduplication
- **Select:** Reliable player commands
- **Apply:** Associate input with monotonically ordered sequence; reject duplicates and stale sequence with wrap policy
- **Verify:** Duplicate, reordered, missing and wrapped packets; no double effects

## ALG-31-04 — Tick-based snapshot ring buffer
- **Select:** Prediction and replay
- **Apply:** Index fixed-capacity snapshots by tick; retain exact state and input window
- **Verify:** Test wrap, lookup, expired tick, bounded memory and resimulation

## ALG-31-05 — Prediction switching
- **Select:** Reduce prediction CPU cost
- **Apply:** Switch entity between predicted and interpolated modes using relevance and hysteresis
- **Verify:** Measure CPU, ownership, switching discontinuity and state correctness

## ALG-31-06 — Reconciliation error smoothing
- **Select:** Hide small prediction corrections
- **Apply:** Correct authoritative simulation immediately; smooth only presentation over bounded time; snap large errors
- **Verify:** Test collision correctness, teleport, lag and visual error convergence

## ALG-31-07 — Relevance-prioritized snapshot budget
- **Select:** Large replicated worlds
- **Apply:** Rank eligible entities by distance, importance and update age; cap bytes and prevent starvation
- **Verify:** Measure bandwidth and stale entities; test visibility/hidden information boundaries

## ALG-31-08 — Network time offset estimation
- **Select:** Shared timers and synchronized events
- **Apply:** Estimate server time from timestamp exchange and round-trip delay; smooth offset, handle skew
- **Verify:** Test delay asymmetry, jitter, clock changes and monotonic timer behavior

## ALG-31-09 — Late-join state hydration
- **Select:** Persistent multiplayer match
- **Apply:** Send authoritative baseline plus subsequent deltas with version and sequence; apply in order
- **Verify:** Late join during transitions, missing delta, duplicate join and hidden information

## ALG-31-10 — Packet-loss simulation fixture
- **Select:** Network QA
- **Apply:** Apply seeded loss, delay, duplication and reorder to test transport with explicit profile
- **Verify:** Repeat trace, compare baseline, verify timeouts, recovery and no duplicated transactions
