# Specialized genres and simulation methods

Domain reference IDs: S08, S11, S19, S21, S27 in [source registry](sources.md). Read [algorithm discovery](algorithm-discovery.md) before implementation. Select only applicable methods. For each chosen method define actual Unity version, data, edge cases, complexity and performance budget, acceptance tolerances and fallback. These are original implementation summaries and candidate test strategies, not pre-tested code.

## ALG-17-01 — Grid occupancy and placement
- **Select:** RTS, tower defense, building.
- **Apply:** Represent cells and footprints; validate overlap, terrain, resources and route preservation before atomic placement.
- **Verify:** Rotated footprints, blocked exit, failed purchase rollback and edge cells.

## ALG-17-02 — Hex axial coordinates
- **Select:** Strategy and board games.
- **Apply:** Use axial/cube coordinates, neighbor offsets, cube distance and correct rounding for selection.
- **Verify:** Neighbor symmetry, conversion round trip, edge cells and distance parity.

## ALG-17-03 — Fog of war
- **Select:** RTS and tactics.
- **Apply:** Track visible/explored sets per faction; use range and LOS/occlusion; update on changes.
- **Verify:** No enemy info leak, blocker changes, persistence and performance.

## ALG-17-04 — Formation assignment
- **Select:** Squad movement.
- **Apply:** Construct formation slots, assign agents by distance or minimum-cost matching; follow navigable targets.
- **Verify:** Narrow passages, casualties, reassignment and collision.

## ALG-17-05 — Hungarian assignment
- **Select:** Optimal small squad or task matching.
- **Apply:** Build cost matrix, solve minimum assignment with validated implementation; handle infeasible slots.
- **Verify:** Known matrix vs brute force, rectangular cases and cost budget.

## ALG-17-06 — Target prioritization
- **Select:** Tower defense and squad AI.
- **Apply:** Filter eligible targets, rank by progress/threat/distance, apply stable ties and hysteresis.
- **Verify:** Range edges, lost target, deterministic selection and no targeting through blockers.

## ALG-17-07 — Wave scheduling
- **Select:** Enemy waves and rhythm of encounters.
- **Apply:** Schedule tick-timed groups with spawn capacity and completion rules; enforce safe spawn.
- **Verify:** No duplicate/missed spawn, pause, wave restart, resource sufficiency.

## ALG-17-08 — Fisher-Yates shuffle
- **Select:** Cards, loot bags and randomized order.
- **Apply:** For each index from end, swap with uniformly sampled earlier-or-current index.
- **Verify:** Permutation invariant, small distribution test, seed reproducibility.

## ALG-17-09 — Deck and hand state machine
- **Select:** Card games.
- **Apply:** Maintain explicit deck/hand/discard zones and legal moves; enforce ownership and turn priority.
- **Verify:** Card conservation, hidden information, reshuffle, illegal moves and replay.

## ALG-17-10 — Turn scheduler
- **Select:** Turn-based games.
- **Apply:** Maintain ordered eligible actors and action economy; define tie, death, interrupt and end-turn behavior.
- **Verify:** No extra turns, empty queue, skipped/dead actor, undo rules.

## ALG-17-11 — Undo/redo command history
- **Select:** Puzzle and editor-like gameplay.
- **Apply:** Store reversible commands or bounded snapshots; clear redo after new branch; restore RNG/state.
- **Verify:** Round-trip state equality, repeated undo and branching, resource cap.

## ALG-17-12 — Constraint backtracking puzzle solver
- **Select:** Puzzle generation.
- **Apply:** Choose variable with smallest domain, try candidate, propagate constraints, undo on failure; bound search.
- **Verify:** Known puzzles, multiple solutions, unsat vs timeout, verify solution.

## ALG-17-13 — Hint derivation
- **Select:** Puzzle assistance.
- **Apply:** Find valid solution path from current state; choose next useful legal step without exposing full answer unless requested.
- **Verify:** Hint legal and progress-making, alternate solution support, no misleading advice.

## ALG-17-14 — Dialogue graph and conditional branches
- **Select:** Narrative games.
- **Apply:** Represent nodes, conditions, choices and effects; validate reachability and persist state flags.
- **Verify:** Every required branch, dead end, localized text, save/reload.

## ALG-17-15 — Planning-based quest generation
- **Select:** Procedural narrative.
- **Apply:** Define world facts and actions with preconditions/effects; construct goal plan then realize narrative and level constraints.
- **Verify:** No impossible prerequisite, consistency, stateful replay and bounded generation.

## ALG-17-16 — Beat clock synchronization
- **Select:** Rhythm games.
- **Apply:** Derive beats from audio DSP clock and chart tempo map; timestamp input against calibrated windows.
- **Verify:** Drift, variable FPS, pause/resume, tempo change and device latency.

## ALG-17-17 — Timing grade calculation
- **Select:** Rhythm and sports timing.
- **Apply:** Compute signed input offset relative to target beat/event; classify by declared nonoverlapping windows.
- **Verify:** Exact boundaries, early/late input, duplicates and calibration.

## ALG-17-18 — Ball interception prediction
- **Select:** Sports NPC.
- **Apply:** Predict trajectory using measured simulation or bounded ballistic model; evaluate earliest reachable contact.
- **Verify:** Bounce/drag, unreachable ball, moving agent and time budget.

## ALG-17-19 — Team role allocation
- **Select:** Sports/tactics.
- **Apply:** Score player-role candidates by position/skill/task constraints; assign with stable policy and hysteresis.
- **Verify:** No duplicate required role, transitions, team coverage and fairness.

## ALG-17-20 — Procedural road graph
- **Select:** City and racing levels.
- **Apply:** Grow graph with bounded branching, snap valid junctions and reject intersections/grades violating rules.
- **Verify:** Connectivity, drivable intersections, map boundaries, physical route tests.

## ALG-17-21 — Inventory grid packing
- **Select:** Spatial inventory.
- **Apply:** Check rotated footprint against occupancy; reserve cells atomically; use first-fit or bounded search.
- **Verify:** Overlap, rotation, fragmentation, full grid and transactional move.

## ALG-17-22 — Time-of-day cycle
- **Select:** World simulation.
- **Apply:** Advance normalized simulation clock; interpolate lighting/audio/weather curves; persist day/time.
- **Verify:** Wraparound, pause, save/load, frame-rate independence.

## ALG-17-23 — Weather Markov chain
- **Select:** World variation.
- **Apply:** Choose next state from seeded transition probabilities; smooth visual changes and enforce allowed states.
- **Verify:** Probabilities, duration bounds, transitions and replay.

## ALG-17-24 — Virtual joystick
- **Select:** Mobile touch control.
- **Apply:** Track pointer ownership, center/radius, radial deadzone and normalized output; reset on cancel.
- **Verify:** Multi-touch, safe area, pointer loss and orientation.

## ALG-17-25 — Gesture recognizer
- **Select:** Touch gameplay.
- **Apply:** Track timestamped pointer sequence and thresholds for tap/swipe/pinch; resolve conflicts and cancel.
- **Verify:** Boundary time/distance, multi-touch, interruption and accessibility.

## ALG-17-26 — VR teleport targeting
- **Select:** Comfort locomotion.
- **Apply:** Cast arc or ray, validate surface slope and clearance, apply approved comfort transition.
- **Verify:** Blocked target, boundary, correct orientation and physical headset comfort check.

## ALG-17-27 — VR grab attachment
- **Select:** Interactive objects.
- **Apply:** Track hand pose; validate target; constrain or parent according to physics policy; compute release velocity.
- **Verify:** Two-hand conflict, tracking loss, collider stability and release.

