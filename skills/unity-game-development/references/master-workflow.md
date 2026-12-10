# Master production sequence

This document expands [stage contracts](workflow.md) without changing the existing 00–20 stage IDs. Read [autonomy](autonomy.md) and [quality gates](quality-gates.md) first. All actions are conditional on requested scope and actual prerequisites. Use normal player input for black-box tests. Independent work may continue when an unrelated task is blocked. The phase order is a dependency order, not a requirement to wait for every asset before beginning any implementation.

## Scheduling and transition rules

- Resolve creative scope, rights, tools and limits at intake. Ask only essential game questions, in a single grouped request when possible. Choose reversible technical defaults; record assumptions. Never ask routine technical or asset questions.
- For each work item, record dependencies, requirement IDs, input, output, acceptance oracle, evidence, estimated budget, rollback point, ownership and status. Schedule only ready tasks. Keep single-writer ownership of scenes and prefabs; use Git checkpoints and separate working branches if multi-agent support exists.
- Predefine measurable criteria before coding. Implement the smallest complete increment, compile, run, observe, compare, repair, review, checkpoint. On failure, localize the defect, change the hypothesis, retry within bounded limits, and continue other independent work.
- Gate exit requires every applicable mandatory task and its evidence. A partial gate is not a pass. Repeat affected gates after change. Do not weaken tests, remove required content, or silently approve missing external evidence.
- For scoped requests (ideas, assets, audit, fix, optimization) run only requested outcomes and required prerequisites; do not build an entire game without authorization. For a new game run all applicable phases. Post-release work requires a request and authorization.
- Full release readiness requires the exact target artifact, applicable compliance, genuine human experience validation when promised, and documented limitations. AI evaluation alone cannot validate human fun.

## Phase 00 — Preflight and creative intake

Gate: `G00`.

| Step | Action | Required output | Exit criterion |
|---|---|---|---|
| T001 Intake | Identify requested outcome, existing project, creative constraints and delegated decisions | Scope, game brief and unanswered essential creative questions | No redundant questions; explicit user scope; no operational questions |
| T002 Environment | Detect Unity, license, modules, CLI, editor, graphics, shell, disk, Git and authorized providers | Capability and budget manifest | Probe actual tools; no invented commands; no secrets |
| T003 Baseline | Inspect Git, packages, scenes, settings, existing assets and tests; preserve dirty files | Baseline commit or snapshot, inventory, initial diagnostics | Reconcile actual project and existing evidence; no overwritten user work |

## Phase 01 — Research and profile composition

Gate: `G01 (partial)`.

| Step | Action | Required output | Exit criterion |
|---|---|---|---|
| T004 Genre composition | Resolve genre, subgenres, world, perspective, mode, style, platform and scale | Composed profile with mechanic requirements and conflicts | Every required mechanic linked to a profile or new research task |
| T005 Research | Study current comparable games, verified reviews, mechanics, audiences, sources and IP risks | Evidence-backed research brief | Separate observed facts, sampling limitations and assumptions |

## Phase 02 — Concept laboratory

Gate: `G01 (partial)`.

| Step | Action | Required output | Exit criterion |
|---|---|---|---|
| T006 Concept alternatives | Generate differentiated concepts with scope, loop, asset demands and constraints | Candidate concept matrix | Reject infeasible candidates; avoid copying protected art or code |
| T007 Concept experiments | Prototype uncertain core concepts when within scope; use comparative criteria | Selected concept and rationale | Observed evidence or explicit hypothesis; no false fun claim |

## Phase 03 — Game design and scope

Gate: `G01`.

| Step | Action | Required output | Exit criterion |
|---|---|---|---|
| T008 Design pillars | Define intended emotion, fantasy, player motivation and non-goals | Vision and design pillars | Each mandatory feature contributes to a pillar |
| T009 Core loop | Define action, feedback, reward, decision, repeat and failure | Loop diagram and state model | Reachable entry, success, loss/recovery, repeat/exit |
| T010 Systems design | Define mechanics, rules, progression, content, economy and narrative | Traceable requirements with acceptance oracles | No contradictory rules; boundaries and invariants explicit |
| T011 Experience design | Design onboarding, controls, challenge, pacing, readability and accessibility | Experience hypotheses and test questions | Observable criteria chosen before tests; human evidence separate |
| T012 Scope and delivery plan | Define minimum complete game, content counts, excluded features and target hardware | Scope baseline, milestones and task DAG | Dependencies acyclic; no silent scope reduction |

## Phase 04 — Technical architecture and algorithm selection

Gate: `G02`.

| Step | Action | Required output | Exit criterion |
|---|---|---|---|
| T013 Algorithm research | Map required mechanics to candidates; verify primary references and Unity APIs | Algorithm decision register | Compare tradeoffs, constraints, failure modes and test fixtures |
| T014 Technical architecture | Select pinned Unity version, native packages, render path, data ownership and scene model | Architecture decisions | Compile-compatible choices; no unjustified dependencies |
| T015 Risk spikes | Test difficult physics, streaming, multiplayer, hardware, import or performance risks | Small proof-of-concept scenes and measurements | Critical technical risks resolved or explicitly blocked |
| T016 Budgets | Define frame, memory, build, startup, input, asset, network and cost limits | Quality policy and performance budgets | Target-specific values recorded before implementation |

## Phase 05 — Project and test setup

Gate: `G02`.

| Step | Action | Required output | Exit criterion |
|---|---|---|---|
| T017 Repository setup | Create/reconcile Unity project, source control, .meta files, package lock and build profiles | Reproducible baseline | Real Editor compilation; source preservation |
| T018 Testing harness | Create EditMode and PlayMode tests, input drivers, logging, test scene and runner | Test harness and known failing fixture | A deliberate broken case fails; test logs match build |
| T019 Runtime observability | Provide frame progress, state snapshots, captures and replay metadata | Evidence and replay registry | Player advances and input produces observable response |

## Phase 06 — Playable core prototype

Gate: `G03`.

| Step | Action | Required output | Exit criterion |
|---|---|---|---|
| T020 Metrics gym | Block out movement, hitboxes, traversal, interaction and camera with test distances | Playable mechanics gym | Test measured targets, slopes, ledges, contact and inputs |
| T021 Core mechanics | Implement smallest end-to-end loop with reset, success and failure | Playable prototype | Complete loop with normal inputs; no debug shortcuts |
| T022 Game feel | Tune input buffering, response, timing, animation, camera, VFX and sound | Comparable parameter variants | Measured response plus observed player feedback; accessibility options |

## Phase 07 — Prototype and experience evaluation

Gate: `G04`.

| Step | Action | Required output | Exit criterion |
|---|---|---|---|
| T023 Prototype playtest | Play novice and expert scenarios, compare variants, collect evidence | Prototype evaluation | Accept, iterate or reject using predeclared criteria |
| T024 Fun candidate | Assess mechanics, agency, mastery and pacing; prepare human test plan | Provisional experience assessment | Human validation remains NOT_RUN if not available |

## Phase 08 — Art direction and asset planning

Gate: `G05 (partial)`.

| Step | Action | Required output | Exit criterion |
|---|---|---|---|
| T025 Art direction | Define style DNA, palettes, scales, silhouette, material and audio references | Art and audio bibles | References licensed for intended usage; visual targets measurable |
| T026 Asset inventory | Derive BOM from all requirements, states, content and platforms | Asset manifest and dependency graph | Every mandatory feature has assets, explicit reuse or procedural plan |

## Phase 09 — Asset factory

Gate: `G05`.

| Step | Action | Required output | Exit criterion |
|---|---|---|---|
| T027 Asset discovery | Search local and authorized external providers; filter rights, style and technical fit | Ranked candidates and provenance | Rights verified for use and modifications; reject unknowns |
| T028 Golden assets | Generate representative 2D images via OpenAI/Meshy and required 3D models via Meshy | Golden assets and QC renders | Inspect multi-angle renders, scale, style and import before batch |
| T029 Asset production | Acquire or generate remaining assets; track tasks, budget, cache and retries | Completed asset acquisition ledger | No duplicate billing; correct artifacts downloaded and checksummed |
| T030 Asset post-production | Repair topology, rig, UV, materials, LOD, alpha, audio and texture budgets | Validated production assets | Category-specific tests; no unlicensed transformations |
| T031 Unity asset integration | Set import options, build prefabs, assign materials and bind gameplay components | Prefab and runtime asset evidence | No missing references; correct behavior in Player |

## Phase 10 — Level/world blockout

Gate: `G06 (partial)`.

| Step | Action | Required output | Exit criterion |
|---|---|---|---|
| T032 Level design metrics | Define size, jump distance, speed, sightline, difficulty and spawn constraints | Level metric sheet | Measured against prototype mechanics |
| T033 Level flow | Design topology, encounter beats, landmarks, rewards, gating and routes | Flow graph, blockout plan and solver model | All required objectives reachable in state-space model |
| T034 Blockout | Build playable graybox; validate routes, sightlines, pacing and navigation | Playable blockout and route captures | Normal player route completes; no critical softlocks |
| T035 Procedural generation | If needed, implement deterministic seed generator, constraints, bounded retries and repair | Generator and seed test corpus | Fixed and holdout seeds pass hard constraints; bounded generation |

## Phase 11 — Vertical slice

Gate: `G06`.

| Step | Action | Required output | Exit criterion |
|---|---|---|---|
| T036 Vertical slice | Integrate representative polished gameplay, assets, HUD, audio, save and feedback | Representative build | All applicable slice quality dimensions pass; no full-scale duplication first |

## Phase 12 — Incremental production

Gate: `G07 (partial)`.

| Step | Action | Required output | Exit criterion |
|---|---|---|---|
| T037 Systems production | Implement feature increments according to dependencies, test immediately | Feature traceability and passing increment tests | Each feature completes acceptance, negative and regression tests |
| T038 World and level production | Build all mandatory levels, zones, encounters and content variants | Level catalog and map evidence | Every required zone/mission playable or validated by equivalent solver plus sampled runtime |
| T039 Character and AI production | Integrate rigs, locomotion, combat, AI perception and behavior | Character prefabs, animations and AI scenarios | Contacts, transitions, navigation and representative encounters verified |
| T040 Narrative and content | Create dialogue, quests, items, localization keys and branching paths | Narrative graph and content catalog | Required endings reachable; no broken flags or missing keys |
| T041 Interface and accessibility | Build menus, HUD, settings, onboarding, pause and input modes | UI and accessibility matrix | Normal inputs; resolution, text, focus, remap and required options checked |
| T042 Audio and VFX | Integrate event feedback, mixer, music layers and VFX | Audio and VFX catalog | Correct triggers, no clipping, loop and visual performance verified |
| T043 Persistence and online | Implement applicable save/versioning, network authority, session lifecycle and data safety | Save and networking test evidence | Atomic save, recovery, reconnect, invalid state and loss/jitter tested when applicable |

## Phase 13 — Alpha integration

Gate: `G07`.

| Step | Action | Required output | Exit criterion |
|---|---|---|---|
| T044 Alpha integration | Connect startup to endings/repeat loops; audit scenes and content | Alpha build | All mandatory features and content complete; full loop traversable |

## Phase 14 — Autonomous QA

Gate: `G08`.

| Step | Action | Required output | Exit criterion |
|---|---|---|---|
| T045 Functional QA | Run EditMode, PlayMode, Player and integration tests | Test result matrix | Actual tests executed; positive, boundary, negative, regression pass |
| T046 Autonomous playtesting | Run scripted, state-aware and screen-only players; adversarial exploration | Playthroughs, captures, input traces and coverage | Real controls; no privileged shortcuts for black-box certification |
| T047 Solvability and coverage | Check reachable state, levels, missions, strategies, seeds and recovery paths | Coverage and counterexample report | Critical paths covered; remaining state space and sampling risk stated |
| T048 Test quality | Use applicable mutation, differential, fuzz, metamorphic and replay tests | Test adequacy report | Known defects detected; no weakened oracle; failed mutations reported |

## Phase 15 — Balance and experience laboratory

Gate: `G10 (human evidence separate)`.

| Step | Action | Required output | Exit criterion |
|---|---|---|---|
| T049 Balance lab | Simulate economy, difficulty, strategy diversity and parameter variants | Balance data and selected configuration | Held-out seeds, controlled comparisons; no proxy treated as fun proof |
| T050 Experience lab | Run human playtest if authorized and available; collect behavior and PXI where relevant | Separate AI, behavioral and human results | Target sample and criteria declared; no fabricated human observations |

## Phase 16 — Polish and optimization

Gate: `G09 / G11`.

| Step | Action | Required output | Exit criterion |
|---|---|---|---|
| T051 Visual polish | Inspect rendered camera sweeps, UI states, VFX and animation in actual game | Before/after captures and defect report | Semantic review and deterministic tolerances; no unreadable final assets |
| T052 Performance optimization | Measure Player baseline, find bottlenecks, change targeted code, remeasure | Comparable CPU/GPU/frame/memory reports | Meets predeclared target or reports precise gap; no gameplay regression |
| T053 Accessibility and localization | Validate text, control, audio, motion, languages and layouts | Accessibility and localization test matrix | All applicable checks run; external human/device limitations explicit |

## Phase 17 — Beta and independent audit

Gate: `G08 / G09 / G11`.

| Step | Action | Required output | Exit criterion |
|---|---|---|---|
| T054 Stress and compatibility | Soak, recovery, low memory, focus loss, device, network and build variation tests | Platform test matrix | Required hardware evidence exists; no assumed device pass |
| T055 Independent audit | Review requirements, coverage, provenance, security, scope and known defects separately | Audit findings and gate decision | No blocker or unaccepted major defect; independent evidence review |

## Phase 18 — Release candidate

Gate: `G12`.

| Step | Action | Required output | Exit criterion |
|---|---|---|---|
| T056 Release build | Produce exact distribution candidate with pinned configuration and stripped debug tooling | Build artifact, checksum and build log | Correct target, no dev/test endpoints, valid packaging |
| T057 Clean environment acceptance | Install/run exact candidate in representative clean environment and repeat critical gameplay | Candidate acceptance evidence | Actual package runs; settings, startup, controls and progression verified |
| T058 Store and compliance | Check target store, ratings, legal notices, platform policies and privacy | Compliance checklist and exceptions | Separate external certification; no unauthorized publication |

## Phase 19 — Delivery

Gate: `G13`.

| Step | Action | Required output | Exit criterion |
|---|---|---|---|
| T059 Delivery | Package source, asset licenses, build, instructions, audit and remaining limitations | Delivered artifacts and handover | Each link exists; accurate readiness states; no fabricated pass |

## Phase 20 — Authorized post-release work

Gate: `Affected gates`.

| Step | Action | Required output | Exit criterion |
|---|---|---|---|
| T060 Post-release | Only if requested and authorized: monitor issues, plan patches and rerun affected gates | Patch plan and evidence | No unapproved monitoring, publication or silent changes |

## Gate re-entry

Prototype failure -> 03/04/06; asset QC failure -> 08/09; unreachable level -> 03/06/10; slice failure -> affected design/asset/implementation; feature and QA failure -> 12/13/14; balance or experience regression -> 03/06/12/15; performance failure -> 04/12/16; candidate failure -> affected phase and repeat 18. Keep earlier valid evidence only if unaffected.

## Algorithm and profile routing

Use [genre composition](genre-composition.md), [subgenre catalog](subgenres.md), [mechanic recipes](mechanic-recipes.md), [asset recipes](asset-recipes.md), [platform profiles](platform-profiles.md), [design patterns](design-patterns.md) and the [algorithm index](algorithm-index.md). Load only relevant chapters.
