# Narrative, social and tutorial systems

All entries are reference candidates. Verify the method-specific primary source and installed Unity APIs before implementation. Use only when the game requires the capability. See [research sources](sources.md).

## ALG-36-01 — Topological quest prerequisite validation

**Use when:** Acyclic mission prerequisites.

**Method:** Build dependency graph, sort nodes, detect cycles and unreferenced requirements.

**Verification:** Reject cycles only for prerequisites; intentional repeatable quest loops modeled separately.

**Research anchors:** S11. **Status:** REFERENCE_CANDIDATE.

## ALG-36-02 — Reachability with fact sets

**Use when:** Branching story with conditional choices.

**Method:** Search node plus relevant fact state; apply choice effects atomically.

**Verification:** Prove reachable required endings; identify missing clues and contradictory predicates.

**Research anchors:** S11. **Status:** REFERENCE_CANDIDATE.

## ALG-36-03 — Storylet utility scheduling

**Use when:** Narrative events with preconditions.

**Method:** Filter feasible storylets, rank utility by pace, relevance and cooldown, apply effects.

**Verification:** No repeats outside policy; prerequisites satisfied; deterministic tie and seed.

**Research anchors:** S11. **Status:** REFERENCE_CANDIDATE.

## ALG-36-04 — Partial-order narrative planning

**Use when:** Story events with causal ordering.

**Method:** Represent actions with preconditions/effects; add causal links and resolve threats.

**Verification:** Every required fact has cause; no incompatible ordering; replay full plan.

**Research anchors:** S11. **Status:** REFERENCE_CANDIDATE.

## ALG-36-05 — Quest graph cut analysis

**Use when:** Optional versus mandatory quest paths.

**Method:** Find nodes or edges whose removal disconnects required objectives.

**Verification:** Known branch fixtures; identify bottleneck without assuming intentional gates are defects.

**Research anchors:** S11, S19. **Status:** REFERENCE_CANDIDATE.

## ALG-36-06 — Constraint-based clue placement

**Use when:** Mystery or escape room.

**Method:** Place clues with prerequisite and information coverage constraints; solver checks deduction order.

**Verification:** Hide one clue, test alternative evidence routes and uniqueness only when required.

**Research anchors:** S11. **Status:** REFERENCE_CANDIDATE.

## ALG-36-07 — Relationship matrix update

**Use when:** Faction/social simulation.

**Method:** Apply directed bounded changes per event and independent decay toward baseline.

**Verification:** Asymmetric links, limits and no accidental reciprocal update.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-36-08 — Reputation threshold hysteresis

**Use when:** Faction status transitions.

**Method:** Use distinct enter/exit thresholds and state persistence.

**Verification:** Oscillation near threshold; save/reload exact state.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-36-09 — Dialogue localization placeholder checking

**Use when:** Localized text with runtime variables.

**Method:** Parse placeholders per locale; compare required names and types before render.

**Verification:** Missing, duplicate, escaped placeholder and RTL layouts.

**Research anchors:** S16. **Status:** REFERENCE_CANDIDATE.

## ALG-36-10 — Adaptive tutorial mastery state

**Use when:** Learning game tutorial.

**Method:** Track observed skill evidence; unlock hint/action only when prerequisites met.

**Verification:** False mastery, retry, skip and replay paths.

**Research anchors:** S15. **Status:** REFERENCE_CANDIDATE.
