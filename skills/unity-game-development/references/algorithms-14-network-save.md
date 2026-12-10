# Networking, persistence and runtime architecture

Domain reference IDs: S06, S27, S35 in [source registry](sources.md). Read [algorithm discovery](algorithm-discovery.md) before implementation. Select only applicable methods. For each chosen method define actual Unity version, data, edge cases, complexity and performance budget, acceptance tolerances and fallback. These are original implementation summaries and candidate test strategies, not pre-tested code.

## ALG-14-01 — Server-authoritative state
- **Select:** Multiplayer game integrity.
- **Apply:** Client sends intent; server validates and simulates authoritative state; replicate approved results.
- **Verify:** Invalid input, duplicate request, ownership, latency and disconnect.

## ALG-14-02 — Client prediction/reconciliation
- **Select:** Responsive local multiplayer.
- **Apply:** Predict input locally, retain sequence, reconcile to acknowledged authoritative state and replay pending inputs.
- **Verify:** Latency/loss, correction magnitude, no duplicate effects.

## ALG-14-03 — Snapshot interpolation
- **Select:** Remote actor smoothness.
- **Apply:** Buffer timestamped authoritative states, interpolate at delayed render time; bound extrapolation.
- **Verify:** Jitter, reorder, loss, teleport and bandwidth.

## ALG-14-04 — Deterministic lockstep
- **Select:** Compatible turn/tick simulation only.
- **Apply:** Exchange tick inputs and simulate same deterministic state; checksum; resync policy.
- **Verify:** Cross-platform state parity; no assumption that Unity physics is deterministic.

## ALG-14-05 — Rollback simulation
- **Select:** Latency-sensitive deterministic gameplay.
- **Apply:** Save tick state, predict remote input, rewind/replay when mismatch; separate side effects.
- **Verify:** Late input, replay equivalence, bounded memory and audio deduplication.

## ALG-14-06 — Delta state compression
- **Select:** Reduce bandwidth.
- **Apply:** Send changes relative to acknowledged baseline; quantize with tolerances; full resync on lost baseline.
- **Verify:** Round-trip accuracy, packet loss and malformed data.

## ALG-14-07 — Interest management
- **Select:** Large multiplayer worlds.
- **Apply:** Filter replication by spatial/semantic relevance and permissions; hysteresis for transitions.
- **Verify:** Enter/exit region, no leaked private state, bandwidth and teleport.

## ALG-14-08 — Lag compensation
- **Select:** Authorized virtual hit validation.
- **Apply:** Use bounded server history and validated timestamps for historical queries; enforce fairness policy.
- **Verify:** Known latency fixtures, stale/future requests, occlusion and exploit tests.

## ALG-14-09 — Atomic save replacement
- **Select:** Protect local progress.
- **Apply:** Serialize validated data to temp; flush/replace where supported; retain previous recovery copy.
- **Verify:** Interrupt writes, disk full, corrupt file, valid recovery.

## ALG-14-10 — Schema migration
- **Select:** Versioned saves.
- **Apply:** Run ordered version transforms, validate invariants, preserve backup; reject unsupported versions safely.
- **Verify:** Old/current/future versions, migration idempotence and data integrity.

## ALG-14-11 — Idempotent transaction
- **Select:** Rewards and purchases.
- **Apply:** Use stable transaction ID; check processed state; atomically update ledger and inventory.
- **Verify:** Duplicate, reorder, interruption, rollback and authority.

## ALG-14-12 — State/event queue
- **Select:** Decouple gameplay phases.
- **Apply:** Queue commands/events with explicit ordering and lifecycle; bound capacity; do not hide errors.
- **Verify:** Reentrancy, ordering, scene unload, overflow and subscriptions.

## ALG-14-13 — Scene streaming lifetime
- **Select:** Additive/Addressables content.
- **Apply:** Track ownership and handles; load async, activate when ready, cancel/release once.
- **Verify:** Rapid transition, failure, duplicate loads, memory plateau.

