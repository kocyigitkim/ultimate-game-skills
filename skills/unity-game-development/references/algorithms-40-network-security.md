# Network consistency, resilience and authority

All entries are reference candidates. Verify the method-specific primary source and installed Unity APIs before implementation. Use only when the game requires the capability. See [research sources](sources.md).

## ALG-40-01 — Reliable ordered sequence window

**Use when:** Custom messaging only when transport lacks semantics.

**Method:** Track sequence and acknowledgments; drop duplicates; buffer bounded gaps; retransmit with timeout.

**Verification:** Loss, reorder, wrap and bounded buffer; prefer existing transport.

**Research anchors:** S61. **Status:** REFERENCE_CANDIDATE.

## ALG-40-02 — Exponential backoff with jitter

**Use when:** Reconnect and provider polling.

**Method:** Bound randomized retry delay, respect server retry hints and idempotency.

**Verification:** Failure storm, cancellation, terminal rejection and maximum delay.

**Research anchors:** S61. **Status:** REFERENCE_CANDIDATE.

## ALG-40-03 — Optimistic concurrency compare-and-swap

**Use when:** Persistent inventory transaction.

**Method:** Validate expected version and commit atomic update; retry only after reload.

**Verification:** Concurrent transfers, stale version and duplicate request.

**Research anchors:** S61. **Status:** REFERENCE_CANDIDATE.

## ALG-40-04 — Server input validation window

**Use when:** Authoritative multiplayer.

**Method:** Validate ownership, tick range, movement bounds and game rule legality on server.

**Verification:** Forged inputs, stale tick, replay duplicate and legal delayed input.

**Research anchors:** S61. **Status:** REFERENCE_CANDIDATE.

## ALG-40-05 — Merkle chunk digest comparison

**Use when:** Large world state reconciliation.

**Method:** Hash canonical chunk data and combine digests in tree; compare divergent subtrees.

**Verification:** Single chunk change, deterministic serialization and missing data.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-40-06 — Circuit breaker

**Use when:** Unreliable optional backend.

**Method:** Track failures within window; open, wait, allow bounded probe; close on recovery.

**Verification:** No request storm; fallback, probe and reset.

**Research anchors:** S61. **Status:** REFERENCE_CANDIDATE.

## ALG-40-07 — Consistent hash partitioning

**Use when:** Persistent service distribution.

**Method:** Assign keys to virtual nodes on hash ring; remap affected keys on topology changes.

**Verification:** Distribution skew, node failure and migration invariants.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-40-08 — Conflict-free replicated set

**Use when:** Noncritical collaborative content where eventual consistency allowed.

**Method:** Represent add/remove with causal tags; merge commutatively and idempotently.

**Verification:** Reordered concurrent edits converge; do not use for authoritative currency.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.
