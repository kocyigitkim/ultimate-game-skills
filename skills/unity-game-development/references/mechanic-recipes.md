# Mechanic recipes

Select only applicable records. These are reference recipes, not executed test results. Use the corresponding JSON catalog and the stage-specific [master workflow](master-workflow.md).

For missing mechanics, apply [algorithm discovery](algorithm-discovery.md). See [genre playbooks](genre-playbooks/index.md) and [Unity API selection](unity-api-selection.md).

## Movement

| id | family | name | implementation | verification | algorithmDomains |
|---|---|---|---|---|---|
| MEC-001 | Movement | Ground locomotion | Input projection; acceleration limit; capsule sweep/slide or Rigidbody; separate visual rotation | Analog/cardinal/diagonal speeds, slopes, steps, fixed tick and frame rates; no penetration | movement, advanced-movement |
| MEC-002 | Movement | Sprint | State permission; speed/acceleration multiplier; stamina drain only during allowed movement | Start/stop, depleted stamina, blocked states, controller transitions | movement, progression-balance |
| MEC-003 | Movement | Crouch and crawl | Adjust capsule height and center; overlap query before standing; preserve feet | Low ceilings, collision and transitions, camera height | movement, physics |
| MEC-004 | Movement | Jump | Ground probe; initial vertical velocity from target apex; gravity; buffered input/coyote time if desired | Measure apex, reach, air time, ledges, double activation, frame rates | movement |
| MEC-005 | Movement | Double jump | Airborne jump count; reset on confirmed landing; explicit velocity rule | No extra jump from wall contact, reset, apex, input buffer | movement |
| MEC-006 | Movement | Dash and dodge | Bounded state duration; sweep movement; cooldown; optional invulnerability windows | Collision at high speed, cooldown, interruption, recovery, allowed immunity | advanced-movement, combat-interaction |
| MEC-007 | Movement | Slide | Grounded entry; velocity tangent, friction and timed/conditioned exit | Slope, obstacle, low clearance, standing overlap, speed bounds | advanced-movement |
| MEC-008 | Movement | Climb and ladder | Detect climbable surface; constrain motion to surface frame; safe dismount anchors | Top/bottom entry, falling, blocker, moving surface | advanced-movement, animation |
| MEC-009 | Movement | Vault and mantle | Forward obstacle query and clear landing capsule; animation warp to anchor | Low/high ledges, obstructed top, moving object, invalid exit | advanced-movement, animation |
| MEC-010 | Movement | Wall run | Side capsule query; tangent projection; bounded gravity; explicit exit and cooldown | Corners, wall ends, wall slope, jump, contact loss, frame rate | advanced-movement |
| MEC-011 | Movement | Grapple | Raycast valid anchor; spring or length constraint; bounded reel and detach | Anchor loss, obstruction, swing, max stretch, reset | physics, advanced-movement |
| MEC-012 | Movement | Swimming | Volume detection; buoyancy and drag; surface and submerged states | Water entry/exit, breath rules, shallow water, current | physics, specialized-gameplay |
| MEC-013 | Movement | Flying | Quaternion attitude; thrust or arcade velocity; steering damping | Banking, vertical input, stall only if designed, collision, camera | movement, vehicles |
| MEC-014 | Movement | Moving platforms | Track platform-local contact and delta transform; relative velocity policy | Translation/rotation, jump inherit velocity, despawn, multiple contacts | movement, physics |
| MEC-015 | Movement | Teleport | Validate destination and occupancy, then atomic position change | Blocked destination, edge, cooldown, network authority | movement, network-save |
| MEC-113 | Movement | Wall jump | Probe eligible wall, validate cooldown and surface normal, combine upward velocity and outward impulse; consume buffered jump once | Wall sides, corner, repeated press, reattach cooldown, jump height | advanced-movement, movement |
| MEC-114 | Movement | Air control | Project input onto horizontal plane and cap acceleration and air speed; apply gravity separately | No midair speed exploit; release and opposite direction, tick rates | movement, physics |
| MEC-115 | Movement | Ledge hanging | Detect ledge clearance and hand anchor, enter hang with motion disabled, climb only if capsule clears top | Low ceiling, invalid ledge, release, moving ledge | advanced-movement, movement |
| MEC-116 | Movement | Gliding | Switch to air state, bound descent and forward acceleration, exit on valid ground | No altitude gain absent design, stamina, transition and terrain collision | movement, physics |
| MEC-117 | Movement | Zipline | Project onto arc-length parameter, move along spline, release at end with declared momentum | Entry distance, occupied line, endpoints, save/recovery | advanced-movement, systems-and-genres |
| MEC-118 | Movement | Knockback recovery | Apply impulse/kinematic velocity under hitstun state, sweep movement, exit when timer and safety conditions met | Wall contacts, simultaneous hits, immunity rules, no stuck recovery | physics, combat-interaction |

## Camera

| id | family | name | implementation | verification | algorithmDomains |
|---|---|---|---|---|---|
| MEC-016 | Camera | First person | Separate yaw/pitch; clamp pitch; sensitivity; optional headbob | No camera clipping, mouse/controller, reset, motion settings | movement |
| MEC-017 | Camera | Third person | Orbit target with collision probe; damp movement and use lookahead | Walls, tight spaces, aim alignment, target changes | movement |
| MEC-018 | Camera | Top down / isometric | Orthographic or perspective framing; screen-to-world projection | Input mapping, cursor picking, zoom, world bounds | movement, ui-ux |
| MEC-019 | Camera | Split screen | Per-player cameras and UI; shared input ownership; viewport layouts | Join/leave, aspect ratios, focus, performance | movement, network-save |
| MEC-020 | Camera | Cinematic | Spline or Timeline tracks; blend; event state; skip recovery | Skip at each phase, scene transition, camera handoff | animation, movement |

## Combat

| id | family | name | implementation | verification | algorithmDomains |
|---|---|---|---|---|---|
| MEC-021 | Combat | Melee hit | Animation timing or explicit hit window; overlap sweep; unique hit IDs | Hit once per swing, range, cancel, obstacle, timing | combat-interaction, physics |
| MEC-022 | Combat | Hitscan | Raycast layers from validated aim; server validate if networked | Aim versus muzzle obstruction, friendly fire policy, target, latency | combat-interaction |
| MEC-023 | Combat | Projectile | Velocity integration; swept collision or CCD; time/range limit | Tunneling, lifetime, impact, pooling reset, gravity | physics, combat-interaction |
| MEC-024 | Combat | Combo | Input buffer; graph of allowed transitions and cancel windows | All legal transitions, illegal inputs, resets, interruption | combat-interaction |
| MEC-025 | Combat | Block and parry | Facing cone; guard and timed parry states; consume resource if defined | Angle, hit timing, guard break, repeated hits | combat-interaction |
| MEC-026 | Combat | Lock-on | Candidate cone/distance/LOS; target scoring; hysteresis | Occluded target, target destruction, swap, camera | combat-interaction, navigation-ai |
| MEC-027 | Combat | Health and damage | Explicit damage event; resistance order; clamp; one-shot death state | Zero, overflow, simultaneous events, invulnerability, death/revive | combat-interaction |
| MEC-028 | Combat | Status effects | Duration, stacking and expiration policy; deterministic order | Refresh, duplicate, immunity, dispel, save | combat-interaction, progression-balance |
| MEC-029 | Combat | Area of effect | Overlap query; dedup collider owners; falloff; budget | Multiple colliders, edge range, friendly rules, pooled effects | combat-interaction |
| MEC-030 | Combat | Boss phases | HFSM with health/time/objective transitions and telegraphs | All phases reachable, reset, transitions on simultaneous damage | navigation-ai, combat-interaction |
| MEC-031 | Combat | Stealth takedown | Validate proximity, facing, awareness and safe interaction state | Interrupt, moving targets, co-op authority, failed precondition | combat-interaction |
| MEC-119 | Combat | Weapon reload | Track magazine, reserve, reload state and commit instant; interrupt only under defined rules | Ammo conservation, empty reserve, swap, repeated reload, cancel | combat-interaction, network-security |
| MEC-120 | Combat | Recoil and spread | Separate visual kick and authored aim/spread model; seeded spread within cone; reset after defined recovery | Angle bounds, identical seed, ADS transitions, weapon swap | combat-interaction, movement |
| MEC-121 | Combat | Charge attack | Capture press/release ticks, map bounded charge to effect, reserve cost and commit exactly once | Early release, full charge, interruption and double release | combat-interaction, systems-and-genres |
| MEC-122 | Combat | Damage over time | Schedule ticks by simulation clock; define stacking and expiration order; clamp health | Same elapsed time at frame rates, dispel, immunity and death | combat-interaction, simulation-systems |
| MEC-123 | Combat | Area telegraph | Render indicator from the same authoritative region and timing as effect; damage targets only at commit | Boundary, visual alignment, interrupted cast, occlusion rules | combat-interaction, graphics |
| MEC-124 | Combat | Round and rematch | State machine for ready, active, overtime, results, reset; clear temporary effects and scores by rule | Tie, simultaneous wins, rematch, timer pause | specialized-gameplay, testing |

## Interaction

| id | family | name | implementation | verification | algorithmDomains |
|---|---|---|---|---|---|
| MEC-032 | Interaction | Pickup and use | Layer/mask query; priority and distance; reserve/commit item | Full inventory, duplicate pickup, disabled object, network retry | combat-interaction, network-save |
| MEC-033 | Interaction | Grab and throw | Attach point or joint; collision policy; throw velocity from tracked motion | Mass bounds, release, blocked hands, collisions | physics, combat-interaction |
| MEC-034 | Interaction | Push and pull | Constraint/joint or controlled velocity; friction and collision checks | Obstacle, slope, release, player overlap | physics |
| MEC-035 | Interaction | Doors and locks | Explicit open/closed/locked state; key rule; collision sync | Blocked door, concurrent trigger, saved state, key consumption | level-design, combat-interaction |
| MEC-036 | Interaction | Switches and triggers | Trigger state; debounce; dependency graph | Enter/exit, multiple actors, reset, repeated events | level-design, combat-interaction |
| MEC-037 | Interaction | Dialogue | Node graph with conditions and effects; transaction on choice | Missing nodes, loops, all required branches, save and skip | specialized-gameplay |

## Inventory

| id | family | name | implementation | verification | algorithmDomains |
|---|---|---|---|---|---|
| MEC-038 | Inventory | Slot and stack inventory | Stable item IDs; capacities; atomic transfer; stack rules | Conservation, full bag, split/merge, duplicates | progression-balance, network-save |
| MEC-039 | Inventory | Grid inventory | Occupancy bitset or grid; rotated shape fit; atomic placement | Collision, rotation, out of bounds, moving occupied item | specialized-gameplay |
| MEC-040 | Inventory | Equipment | Slot compatibility; unique ownership; recompute derived stats | Swap, unequip, invalid item, modifiers removed correctly | progression-balance |
| MEC-041 | Inventory | Crafting | Recipe DAG; validate all inputs before atomic consumption/output | Insufficient inputs, capacity, cycles, no duplication | progression-balance |
| MEC-042 | Inventory | Loot | Weighted sampling; rarity restrictions; seeded RNG | Distribution test, bounds, duplicate rules, persistence | progression-balance, systems-and-genres |
| MEC-043 | Inventory | Durability | Clamp wear; apply repair/break state; preserve identity | Zero, repair, repeated use, save | progression-balance |

## Progression

| id | family | name | implementation | verification | algorithmDomains |
|---|---|---|---|---|---|
| MEC-044 | Progression | Experience and levels | Monotonic threshold table; multi-level rewards; idempotent unlock | Boundary, large XP, max level, save/reload | progression-balance |
| MEC-045 | Progression | Skill tree | DAG prerequisites; validate cost and eligibility transactionally | Cycles, missing prerequisite, refund, no double reward | progression-balance, level-design |
| MEC-046 | Progression | Achievements | Event-driven counters; monotonic/idempotent awards | Repeated events, migration, offline progress | progression-balance |
| MEC-047 | Progression | Quest | State machine with prerequisites and atomic rewards | Reachability, retries, objective order, rewards once | level-design, specialized-gameplay |
| MEC-048 | Progression | Checkpoints | Versioned snapshot and spawn validity | Death, invalid saved state, scene mismatch, restore | network-save, level-design |
| MEC-131 | Progression | Branching narrative | Maintain story node and fact state; validate choices; apply effects atomically before transition | Every intended ending reachable; no duplicate consequences after reload | narrative-social, advanced-levels |
| MEC-132 | Progression | Clue deduction | Represent clues as facts and rules; validate solution and alternatives; expose evidence in UI | No inaccessible prerequisite, wrong answer recovery, branch consistency | narrative-social, board-puzzles |
| MEC-133 | Progression | Run meta progression | Separate per-run and persistent state; commit earned unlocks once at terminal transition | Death/reset, duplicate rewards, seed separation, reload | progression-balance, network-save |
| MEC-134 | Progression | Reputation and faction | Bound directed relationship changes; thresholds with hysteresis; gate content on explicit state | Threshold oscillation, competing factions, save migration | narrative-social, progression-balance |
| MEC-135 | Progression | Tutorial mastery | Track demonstrated actions rather than elapsed time; show next relevant hint and allow retry/skip | No impossible required action, false completion, accessibility and replay | narrative-social, ui-ux |

## Economy

| id | family | name | implementation | verification | algorithmDomains |
|---|---|---|---|---|---|
| MEC-049 | Economy | Currency and shop | Integer/fixed precision units; transaction; validate before commit | No negative balance, double purchase, refunds, race conditions | progression-balance, network-save |
| MEC-050 | Economy | Trading | Offer escrow or server transaction; bilateral validation | Cancel, duplicate, concurrent offer, disconnect | network-save |
| MEC-051 | Economy | Resource production | Discrete-event or tick integration; recipe flow network | Input/output conservation, capacity, bottlenecks, offline bounds | systems-and-genres |
| MEC-052 | Economy | Dynamic pricing | Bounded supply/demand response; damping; explicit price floor | Extreme demand, oscillation, exploit, long-run simulation | progression-balance |
| MEC-053 | Economy | Idle income | Integrate production rate over bounded elapsed time; monotonic/verified clock | Clock rollback, overflow, max offline interval | systems-and-genres |
| MEC-136 | Economy | Production chain | Model recipes, input/output capacity, processing time and buffers; reserve materials and commit once | Conservation, full output, cancellation, power loss and cycle | simulation-systems, operations-simulation |
| MEC-137 | Economy | Service queue | Enqueue arrivals by declared policy; assign staff/capacity; record service and abandonment | Zero capacity, burst arrivals, starvation, throughput under load | simulation-systems, operations-simulation |
| MEC-138 | Economy | Crop growth | Integrate bounded growth with weather/soil/season inputs; harvest only at maturity | Time skip, zero water, harvest twice, persistence | simulation-systems, world-simulation |
| MEC-139 | Economy | Construction cost transaction | Validate placement and resources, reserve and commit atomically, refund on defined cancellation | Invalid placement no spend; simultaneous purchase, cancel and reload | simulation-systems, network-security |
| MEC-140 | Economy | Market order matching | Match price/time-priority legal orders, reserve assets, settle atomically, cap quantities | Partial fill, stale order, duplicate settle, balance conservation | operations-simulation, network-security |

## Construction

| id | family | name | implementation | verification | algorithmDomains |
|---|---|---|---|---|---|
| MEC-054 | Construction | Grid placement | World-to-grid snap; occupancy; support and access check | Rotations, bounds, blocked path, invalid support | level-design, systems-and-genres |
| MEC-055 | Construction | Free placement | Raycast surface; oriented bounds overlap; slope/support rules | Clipping, terrain, rotation, persistence | physics, systems-and-genres |
| MEC-056 | Construction | Structural support | Connectivity graph or load approximation; update on change | Disconnected parts, cycles, collapse budget | systems-and-genres |
| MEC-057 | Construction | Destruction | Prefracture or runtime partition; constraints and debris limits | Fragment count, collision, pooling, performance | world-simulation, physics |

## World

| id | family | name | implementation | verification | algorithmDomains |
|---|---|---|---|---|---|
| MEC-058 | World | Chunk streaming | Spatial index; async load/unload with hysteresis and state save | Seams, travel speed, cancellation, memory, revisit | world-terrain, world-simulation |
| MEC-059 | World | Terrain generation | Seeded noise, erosion, biome and height constraints | Deterministic seed, boundaries, slope and reachability | world-terrain |
| MEC-060 | World | Voxel editing | Chunk data; dirty-region remesh; save deltas | Boundary edits, collision rebuild, save, memory | world-terrain, world-simulation |
| MEC-061 | World | Weather | Seeded state machine; interpolate transitions; influence surfaces/audio | Transitions, save, performance, gameplay effect | world-simulation |
| MEC-062 | World | Day/night | Clock and cyclical sun/ambient; schedule events | Wraparound, pause, save, consistent lighting | world-simulation |
| MEC-063 | World | Procedural dungeon | Room graph; generator with constraints and solver; bounded repair | Key state reachability, holdout seeds, no infinite generation | level-design, advanced-levels |
| MEC-064 | World | Modular city | Road graph, parcel constraints, modular snapping; navigation | Connectivity, collision, street width, streaming | world-terrain, advanced-levels |
| MEC-065 | World | Road and racing track | Spline sampling, curvature and grade; checkpoints and racing line | Loop closure, safe widths, AI completion, seams | vehicles, level-design |
| MEC-141 | World | Road intersection | Build typed road graph, assign lanes and intersection conflicts; reserve turns or signals | Dead ends, crossing conflicts, reroute and invalid geometry | world-terrain, simulation-systems |
| MEC-142 | World | Water level and buoyancy | Sample water height and forces at hull points; integrate with Rigidbody fixed step | Rest equilibrium, wave transitions, mass scaling and water exit | physics, render-audio |
| MEC-143 | World | Procedural weather event | Advance seeded weather state with durations, transition curves, gameplay effects and visuals | No duplicate event, seed replay, safe transition and save restore | world-simulation, audio-vfx |
| MEC-144 | World | Fog of war | Compute visibility from owned units; distinguish unexplored, remembered, current; update presentation | Occlusion, ownership change, hidden entities and multiplayer secrecy | spatial-grid, specialized-gameplay |
| MEC-145 | World | Destructible support graph | Track structural connectivity and support, invalidate affected regions, apply bounded collapse | Unsupported pieces fall, valid bridge, collider cleanup and save | geometry-spatial, physics |
| MEC-146 | World | Dungeon lock and key | Generate or author prerequisite graph before geometry; prove each key reachable before consuming lock | No circular prerequisite, optional routes, state after death/save | advanced-levels, level-design |

## NPC

| id | family | name | implementation | verification | algorithmDomains |
|---|---|---|---|---|---|
| MEC-066 | NPC | Patrol | Waypoint/navmesh path; dwell and resume FSM | Unreachable point, interruption, stuck recovery | navigation-ai |
| MEC-067 | NPC | Perception | FOV, range, LOS and sound; memory/hysteresis | Occlusion, false/true positives, detection delay | navigation-ai, advanced-ai |
| MEC-068 | NPC | Chase and search | Path replanning bounded by rate; last known location; search state | Lost target, dynamic obstacles, unreachable, retreat | navigation-ai |
| MEC-069 | NPC | Combat AI | Behavior tree or FSM; action selection by range/cooldowns; telegraph | No impossible actions, reactions, difficulty, encounter completion | navigation-ai |
| MEC-070 | NPC | Crowd | Local steering/avoidance or flow field; partition and priority | Congestion, narrow passages, deadlocks, scale | advanced-ai, navigation-ai |
| MEC-071 | NPC | Utility schedules | Score actions by needs and schedule; hysteresis and tie break | Starvation, changing needs, long simulation | advanced-ai |
| MEC-072 | NPC | Group tactics | Roles and blackboard; assignment and position constraints | Role loss, communication delays, no invalid overlap | advanced-ai |
| MEC-125 | NPC | Cover selection | Score reachable cover by LOS, exposure, occupancy, path cost; reserve best feasible point | Unreachable cover, threat movement, concurrent reservation | navigation-ai, advanced-ai |
| MEC-126 | NPC | Noise distraction | Publish bounded spatial noise event, filter listeners by range and occlusion rule, update investigation target | Silent actions, blocked sound, decay and competing stimulus | navigation-ai, audio-vfx |
| MEC-127 | NPC | Escort formation | Assign formation slots and replan around obstacles; define abandonment/rejoin conditions | Narrow corridor, leader speed change, obstacle and reset | advanced-ai, specialized-gameplay |
| MEC-128 | NPC | Enemy encounter director | Select affordable encounter from pacing state and spawn constraints; rate-limit spikes | Spawn outside prohibited view; difficulty cap, no softlock on failed spawn | level-design, advanced-levels |
| MEC-129 | NPC | Traffic following | Use desired-speed and gap model or lane cells; maintain intersection reservation; recovery when blocked | Stopped leader, merges, crossings, no overlap, throughput | simulation-systems, advanced-ai |
| MEC-130 | NPC | Job assignment | Queue job requests, validate skill/location availability, select priority or cost, release on cancellation | No duplicated assignment, starvation, worker unavailable | operations-simulation, simulation-systems |

## Vehicle

| id | family | name | implementation | verification | algorithmDomains |
|---|---|---|---|---|---|
| MEC-073 | Vehicle | Wheel vehicle | Wheel contact/suspension, slip forces, drivetrain; fixed physics | Acceleration/brake, grip curves, uneven road, crash recovery | vehicles |
| MEC-074 | Vehicle | Gear shifting | Torque/RPM mapping; gear FSM; shift constraints | Neutral/reverse, redline, high load, automatic/manual | vehicles |
| MEC-075 | Vehicle | Drift | Slip and yaw; assist if arcade; score gates | Entry/exit, wall collision, score and handling | vehicles |
| MEC-076 | Vehicle | Vehicle damage | Impact threshold and part state; bounded deformation/visual changes | Repeated collisions, repair, no invalid physics | vehicles |
| MEC-077 | Vehicle | Racing AI | Spline racing line, lookahead, PID; obstacle handling | All tracks, overtaking, recovery, lap completion | vehicles, navigation-ai |
| MEC-078 | Vehicle | Aircraft | Forces from lift/drag/thrust; quaternion attitude; control modes | Stall if modeled, takeoff/landing, timestep stability | vehicles, specialized-gameplay |
| MEC-079 | Vehicle | Boat | Buoyancy samples, drag, water flow, steering | Tilt, waves, docking, recovery | physics, specialized-gameplay |
| MEC-080 | Vehicle | Train | Rail spline/graph constraints; route and signal state | Switches, stops, collisions, timetable | systems-and-genres |

## Puzzle

| id | family | name | implementation | verification | algorithmDomains |
|---|---|---|---|---|---|
| MEC-081 | Puzzle | Match and cascade | Scan matches, clear, gravity, refill; bounded cascade | Legal swaps, no moves, scoring, no infinite cascade | specialized-gameplay |
| MEC-082 | Puzzle | Sliding tiles | Parity-valid shuffle and move graph; search oracle | Reachable goal, undo, illegal moves | specialized-gameplay |
| MEC-083 | Puzzle | Lock-key | Search augmented state (location, keys, flags) | All mandatory objectives reachable, no circular dependencies | advanced-levels |
| MEC-084 | Puzzle | Physics mechanism | Define allowed manipulations; constraint and runtime solution | Replay solution, reset, edge conditions | physics, level-design |
| MEC-085 | Puzzle | Constraint puzzle | Generate valid solutions then clues; solver checks uniqueness if required | Multiple/zero solutions, difficulty, hints | advanced-levels |
| MEC-147 | Puzzle | Sokoban push rules | Represent walls, goals, crates and player; allow legal adjacent push only; solver checks goal occupancy | Invalid double push, dead square, solved board, undo/reset | board-puzzles, testing |
| MEC-148 | Puzzle | Nonogram line clues | Maintain marked cells; evaluate row/column runs; use constraint solver for generation and hint | Empty line, contradictory clues, multiple solution policy | board-puzzles, advanced-levels |
| MEC-149 | Puzzle | Sudoku constraints | Track row/column/box domains, validate givens, solver and uniqueness policy | Duplicate number, empty board, multiple solution, valid completion | board-puzzles, advanced-levels |
| MEC-150 | Puzzle | Falling blocks | Fixed grid, bag, gravity timer, collision, ordered kick rules and row clear | Top-out, rotation at wall, simultaneous clear, seeded bag | board-puzzles, specialized-gameplay |
| MEC-151 | Puzzle | Word matching | Normalize language according to declared rules, validate dictionary and path/adjacency, score once | Unicode, repeated letters, invalid word, locale | systems-and-genres, testing |

## Board

| id | family | name | implementation | verification | algorithmDomains |
|---|---|---|---|---|---|
| MEC-086 | Board | Turn scheduler | Explicit phase and ownership; stable order; validate action | Skip, timeout, ties, no double turns | systems-and-genres |
| MEC-087 | Board | Card draw | Seeded Fisher-Yates; draw/discard/exhaust rules | Uniform shuffle test, empty deck, hidden information | systems-and-genres |
| MEC-088 | Board | Board game AI | Generate legal actions; minimax/MCTS where justified | Known tactical fixtures, time budget, legal output | navigation-ai, systems-and-genres |
| MEC-089 | Board | Grid movement | A*/Dijkstra with occupied tiles and movement budgets | Blocked path, diagonal policy, range, dynamic units | navigation-ai |
| MEC-152 | Board | Legal move generator | Separate rule state from presentation; generate moves using current turn, constraints and terminal rules | Known-answer move lists, terminal, invalid action, undo invariant | board-search, board-puzzles |
| MEC-153 | Board | Hidden hand information | Store secret state only on authority; expose per-player view; sample unseen cards without leakage | Spectator, replay redaction, reconnect, opponent cannot inspect secret | board-puzzles, network-security |
| MEC-154 | Board | Card effect resolution | Queue effects in declared priority, validate targets at resolution, use stable IDs and loop limits | Simultaneous triggers, empty deck, cancellation and infinite loops | specialized-gameplay, testing |
| MEC-155 | Board | Draft and deck validation | Enforce deck sizes, duplicates and permitted categories; use seeded pool; atomically commit selection | Illegal card, incomplete deck, timeout, restart and no card duplication | specialized-gameplay, board-puzzles |

## Multiplayer

| id | family | name | implementation | verification | algorithmDomains |
|---|---|---|---|---|---|
| MEC-090 | Multiplayer | Lobby and matchmaking | Session lifecycle; validated team/skill assignment | Join/leave, timeout, duplicate requests, fairness | network-save |
| MEC-091 | Multiplayer | Replication | Authoritative state snapshots/deltas and ownership | Loss, jitter, ordering, late join, invalid client state | network-save |
| MEC-092 | Multiplayer | Prediction | Client prediction and server reconciliation with input sequence | Correction, latency, replay and divergence | network-save |
| MEC-093 | Multiplayer | Rollback | Deterministic state save/restore and input history | Late inputs, resimulation, stable result and CPU budget | network-save |
| MEC-094 | Multiplayer | Reconnect | Session identity, resume token, authoritative state restore | Expired session, duplicate client, lost connection | network-save |
| MEC-095 | Multiplayer | Interest management | Spatial/grid or relevance groups with enter/exit hysteresis | Boundary churn, hidden state, scale | network-save, advanced-ai |
| MEC-161 | Multiplayer | Server action authority | Validate ownership, tick, sequence and rule legality before changing authoritative state | Forged packet, duplicate, stale, legal delayed input | network-security, network-save |
| MEC-162 | Multiplayer | Spectator and replay | Replicate permitted public view, align replay to ticks, redact private state; apply delay if required | Hidden state not exposed, late join and replay parity | network-runtime, network-security |
| MEC-163 | Multiplayer | Session migration | Snapshot authorized session, elect or select authority per protocol, restore with epoch and validation | Lost host, conflicting authority, incomplete snapshot, recovery or clear failure | network-runtime, network-security |

## Persistence

| id | family | name | implementation | verification | algorithmDomains |
|---|---|---|---|---|---|
| MEC-096 | Persistence | Save and load | Versioned schema; atomic write; checksums and backup; migrations | Interrupted writes, corruption, old versions, missing content | network-save |
| MEC-097 | Persistence | Settings | Typed defaults, validation, apply/restore on failure | Resolution fallback, remap conflicts, restart | ui-ux, network-save |
| MEC-098 | Persistence | Offline recovery | Reconcile pending commands idempotently; no duplicate grants | Repeated retries, clock anomalies, concurrent saves | network-save |

## UI

| id | family | name | implementation | verification | algorithmDomains |
|---|---|---|---|---|---|
| MEC-099 | UI | HUD | Bind view to authoritative gameplay state; layout and safe area | State updates, multiple resolutions, readability | ui-ux |
| MEC-100 | UI | Menus and pause | Explicit UI stack and game time policy; input focus | Pause/resume, back navigation, multiplayer restriction | ui-ux |
| MEC-101 | UI | Tutorial | Task-state sequence; hints from observed behavior; skip/replay | First-time flow, wrong action, skip, retry | ui-ux, level-design |
| MEC-102 | UI | Map and minimap | World-to-map transform; icon filtering; fog-of-war | Coordinate accuracy, markers, zoom, hidden info | ui-ux, world-terrain |
| MEC-103 | UI | Accessibility settings | Remap, subtitles, text scale, reduce motion, color-independent cues | Keyboard/gamepad navigation, no blocked states, actual devices | ui-ux |

## Audio

| id | family | name | implementation | verification | algorithmDomains |
|---|---|---|---|---|---|
| MEC-104 | Audio | Footsteps | Surface detection; distance/animation event gating; randomized variants | Surface switch, rate, no duplicate sound | audio-vfx |
| MEC-105 | Audio | Vehicle engine | RPM/load layered loops; pitch and mixer limits | Shift transition, idle, clipping, repeated playback | audio-vfx, vehicles |
| MEC-106 | Audio | Dynamic music | State-driven layers and beat-scheduled transitions | Seam, pause/resume, timing, loop | audio-vfx |
| MEC-107 | Audio | Spatial sound | Distance attenuation, occlusion and listener policy | Directional accuracy, obstructed audio, clipping | audio-vfx |

## VFX

| id | family | name | implementation | verification | algorithmDomains |
|---|---|---|---|---|---|
| MEC-108 | VFX | Impact feedback | Event-driven pooled particles and decals; lifetime and budget | Correct timing, pool reset, overdraw, visibility | audio-vfx, graphics |
| MEC-109 | VFX | Weather particles | Bounded emitters near camera; world/scene state integration | Long session, culling, overdraw, transition | audio-vfx, world-simulation |

## XR

| id | family | name | implementation | verification | algorithmDomains |
|---|---|---|---|---|---|
| MEC-110 | XR | Grab interaction | Tracked input, grab anchors, motion and release velocity | Device tracking loss, collision, handedness, comfort | physics, combat-interaction |
| MEC-111 | XR | Teleport locomotion | Arc raycast; valid destination and comfort fade | Blocked surface, tracking loss, reachable areas | movement, physics |
| MEC-112 | XR | AR placement | Tracked plane/anchor state; scale and persistence policy | Tracking loss, invalid anchors, actual device | world-simulation, ui-ux |
| MEC-166 | XR | Comfort locomotion | Use teleport/snap turn or comfort-approved motion; configurable speed and vignette; preserve tracking reference | Tracking loss, boundaries, recenter, physical device and human comfort | ui-ux, specialized-gameplay |
| MEC-167 | XR | Hand and controller interaction | Resolve selected target and grab pose from tracking; detach on loss; avoid conflicting ownership | Two hands, invalid tracking, collision, device-specific input | specialized-gameplay, physics |

## Rhythm

| id | family | name | implementation | verification | algorithmDomains |
|---|---|---|---|---|---|
| MEC-156 | Rhythm | Beat chart and judgement | Schedule audio with DSP clock; judge timestamp offset against nonoverlapping windows; consume note once | Exact boundaries, calibrated offset, pause and frame rates | render-audio, specialized-gameplay |
| MEC-157 | Rhythm | Hold note | Track press window and release duration on DSP clock; score ticks and end once | Early release, duplicate event, pause, missed start | render-audio, specialized-gameplay |

## Sports

| id | family | name | implementation | verification | algorithmDomains |
|---|---|---|---|---|---|
| MEC-158 | Sports | Ball possession | Define authoritative ownership and free-ball states; use geometric/control eligibility; resolve simultaneous contacts | Boundary, contested pickup, pass, turnover, invalid owner | physics, specialized-gameplay |
| MEC-159 | Sports | Match rules and clock | Author rule events and restart states; separate elapsed game time and display; score once | Goal boundary, foul, timeout, tie and simultaneous events | specialized-gameplay, testing |
| MEC-160 | Sports | Formation and passing | Assign role slots; evaluate legal pass targets using travel/intercept time and risk; preserve fallback | Blocked target, offside if required, team transitions and no impossible teleport | specialized-gameplay, advanced-ai |

## Automation

| id | family | name | implementation | verification | algorithmDomains |
|---|---|---|---|---|---|
| MEC-164 | Automation | Circuit and signal network | Represent typed ports, graph connections, tick or event evaluation; define cycle semantics and limit execution | Type mismatch, feedback, deterministic order, disconnect and undo | operations-simulation, simulation-systems |
| MEC-165 | Automation | Programmable machine | Execute bounded instruction VM with validated opcodes, deterministic step budget and isolated state | Infinite loop, invalid opcode, reset, output and resource bounds | simulation-systems, testing |
