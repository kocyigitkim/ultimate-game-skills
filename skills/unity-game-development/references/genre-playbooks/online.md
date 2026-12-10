# Online development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

Two authenticated or local-test clients share an authoritative state. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Authority**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **session**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **state replication**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **interest**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **persistence**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **moderation and abuse handling**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **scalability**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
8. Implement and verify **content**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate Netcode for GameObjects or Entities, Dedicated Server, transport and chosen backend. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Check forged actions, late join, reconnect, conflicts, network faults, load and persistence.
- Negative and adversarial fixtures: Duplication; stale state; unauthorized access; griefing; leaked user data.
- Build a dedicated fixture: Server plus two clients, ownership conflict, reconnect and adverse network. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-137 — Persistent sandbox

**Core loop:** Build and trade in shared world.

**Algorithm candidates:** authority, persistence, streaming. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, network-save.

**Mechanic candidates:** MEC-090 Lobby and matchmaking, MEC-091 Replication, MEC-094 Reconnect, MEC-095 Interest management, MEC-096 Save and load. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** world assets, avatars, tools. Candidate recipes: AST-001 Humanoid player, AST-035 HUD and menu, AST-012 Modular building kit, AST-024 Pickup item. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** concurrent edits, durability, scale. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-138 — Social world

**Core loop:** Meet, chat, customize.

**Algorithm candidates:** presence, interest, moderation. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-ai, network-save.

**Mechanic candidates:** MEC-090 Lobby and matchmaking, MEC-091 Replication, MEC-094 Reconnect, MEC-095 Interest management, MEC-096 Save and load. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** avatars, hubs, UI. Candidate recipes: AST-001 Humanoid player, AST-035 HUD and menu, AST-012 Modular building kit, AST-024 Pickup item. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** privacy, reconnect, moderation flow. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
