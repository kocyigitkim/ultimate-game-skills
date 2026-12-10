# Pathfinding, steering and NPC decisions

Domain reference IDs: S09, S19, S20, S21 in [source registry](sources.md). Read [algorithm discovery](algorithm-discovery.md) before implementation. Select only applicable methods. For each chosen method define actual Unity version, data, edge cases, complexity and performance budget, acceptance tolerances and fallback. These are original implementation summaries and candidate test strategies, not pre-tested code.

## ALG-03-01 — Breadth-first search
- **Select:** Uniform graph reachability.
- **Apply:** Queue unvisited nodes with predecessor, stop at goal or exhaust; reconstruct path.
- **Verify:** Known disconnected/cyclic graphs; shortest edge count; zero-length path.

## ALG-03-02 — Depth-first search
- **Select:** Graph traversal / exploration.
- **Apply:** Use stack/visited; backtrack when exhausted; do not assume shortest path.
- **Verify:** Cycles, disconnected nodes, recursion depth or iterative stack.

## ALG-03-03 — Dijkstra
- **Select:** Nonnegative weighted paths.
- **Apply:** Priority queue by best g; relax edges and ignore stale entries.
- **Verify:** Known weighted graph vs reference; unreachable and zero costs.

## ALG-03-04 — A star
- **Select:** Single goal weighted path.
- **Apply:** Queue by g+h; admissible heuristic for optimality; handle reopening if needed; use movement-consistent cost.
- **Verify:** Compare cost to Dijkstra; unreachable, ties, diagonals and corner cutting.

## ALG-03-05 — Jump point search
- **Select:** Uniform grid A* acceleration.
- **Apply:** Prune symmetric paths and jump to forced neighbors under supported grid rules.
- **Verify:** Path cost parity with A*; obstacles and movement constraints.

## ALG-03-06 — Hierarchical pathfinding
- **Select:** Large maps.
- **Apply:** Partition into regions; precompute portals; search abstract graph then refine local paths.
- **Verify:** Connectivity, route cost/stretch vs full A*, dynamic invalidation.

## ALG-03-07 — Flow field
- **Select:** Many agents one goal.
- **Apply:** Compute cost-to-go field from target via Dijkstra; choose descending neighbor gradient.
- **Verify:** Agents reach goal, no loops, blocked cells and dynamic costs.

## ALG-03-08 — NavMesh pathfinding
- **Select:** Unity 3D walkable surfaces.
- **Apply:** Bake NavMeshSurface for actual agent dimensions, request paths and check complete status; use links for traversal.
- **Verify:** Valid/partial/invalid path, dynamic obstacle, agent type, link behavior.

## ALG-03-09 — Funnel smoothing
- **Select:** Portal corridor path refinement.
- **Apply:** Maintain apex and left/right portal boundaries; emit corners when funnel crosses.
- **Verify:** Straight corridor, alternating portals and clearance; no wall cutting.

## ALG-03-10 — D star Lite
- **Select:** Incremental replanning.
- **Apply:** Maintain g/rhs and priority keys; update changed edges and replan; use only justified dynamic graph.
- **Verify:** Cost vs fresh A* after changes; blocked goal and budget.

## ALG-03-11 — Cooperative reservation
- **Select:** Discrete multi-agent paths.
- **Apply:** Reserve vertex/edge by tick; search space-time graph; avoid edge swaps; resolve priorities.
- **Verify:** Corridor swaps, bottleneck, starvation, timeout/fallback.

## ALG-03-12 — Seek/flee
- **Select:** Simple steering.
- **Apply:** Desired velocity toward/away from target minus current velocity; limit acceleration.
- **Verify:** Zero distance, speed bounds, convergence and obstacle integration.

## ALG-03-13 — Arrival
- **Select:** Stopping at goal.
- **Apply:** Scale desired speed by remaining distance/stopping radius; brake smoothly.
- **Verify:** Stop error, overshoot, varied approach speed.

## ALG-03-14 — Pursuit/evasion
- **Select:** Moving target steering.
- **Apply:** Predict target position with bounded lookahead from relative speed/distance; seek/flee prediction.
- **Verify:** Crossing, stationary/fast targets, no unbounded lookahead.

## ALG-03-15 — Wander
- **Select:** Ambient NPC motion.
- **Apply:** Perturb heading with bounded seeded noise; use navigable samples.
- **Verify:** No jitter, no invalid region, reproducible seed.

## ALG-03-16 — Obstacle avoidance
- **Select:** Local steering.
- **Apply:** Sample/cast ahead, compute avoidance direction from obstacles; combine prioritized steering.
- **Verify:** Wall/corner, narrow passage, high speed, stuck recovery.

## ALG-03-17 — Boids flocking
- **Select:** Group motion.
- **Apply:** Combine separation, alignment, cohesion with neighbor queries and capped forces.
- **Verify:** No overlap beyond tolerance, bounded speed, dense group cost.

## ALG-03-18 — ORCA / reciprocal avoidance
- **Select:** Dense moving agents.
- **Apply:** Construct pairwise velocity constraints and select feasible velocity near preferred; fallback under infeasibility.
- **Verify:** Head-on, crossing, corridor, collision rate and deadlocks.

## ALG-03-19 — Finite state machine
- **Select:** Small predictable NPC behavior.
- **Apply:** Define states, guarded transitions, entry/exit, priorities and timers.
- **Verify:** Every allowed edge, forbidden transitions, interrupt and reset.

## ALG-03-20 — Hierarchical FSM
- **Select:** Shared behavior states.
- **Apply:** Nest states with parent transitions; define event propagation and exit ordering.
- **Verify:** Parent interrupt, nested exit, stale timer prevention.

## ALG-03-21 — Behavior tree
- **Select:** Composable reactive behavior.
- **Apply:** Tick selectors/sequences/decorators; define running/success/failure and abort behavior.
- **Verify:** Branch priority, running task cancellation, blackboard validity.

## ALG-03-22 — Utility AI
- **Select:** Context-based decisions.
- **Apply:** Score normalized action factors with response curves; choose eligible high utility; add hysteresis.
- **Verify:** Known score cases, invalid actions, no oscillation, diverse choices.

## ALG-03-23 — GOAP
- **Select:** Goal-directed planning.
- **Apply:** Model facts, preconditions, effects, action cost; search to satisfy goal then execute/replan.
- **Verify:** Impossible goal, plan validity, world change, cost and budget.

## ALG-03-24 — HTN planning
- **Select:** Authored task decomposition.
- **Apply:** Decompose compound tasks into feasible subtasks with methods and preconditions.
- **Verify:** Valid plan order, fallback branch, interruption, no recursion cycle.

## ALG-03-25 — Perception cone and LOS
- **Select:** NPC sight.
- **Apply:** Filter radius and dot-product field of view, raycast occluders, maintain last-known position.
- **Verify:** Boundary angle, cover, moving target, no omniscience.

## ALG-03-26 — Hearing stimulus
- **Select:** NPC sound awareness.
- **Apply:** Emit gameplay events with position/intensity; attenuate by distance and occlusion policy.
- **Verify:** Silent action, distance threshold, multiple signals and expiry.

## ALG-03-27 — Influence map
- **Select:** Tactical positioning.
- **Apply:** Accumulate/decay threat or value field; sample for safe/valuable locations.
- **Verify:** Symmetric fixtures, normalization, stale influence and obstacles.

## ALG-03-28 — Minimax with alpha-beta
- **Select:** Turn-based adversarial game.
- **Apply:** Search legal move tree, evaluate terminal/cutoff nodes, prune bounds; cap time.
- **Verify:** Small solved states vs exhaustive minimax; legal moves and timeout.

## ALG-03-29 — Monte Carlo tree search
- **Select:** Large sequential decision space.
- **Apply:** Select via exploration score, expand, simulate, backpropagate rewards; time cap.
- **Verify:** Known small game, legal moves, seed repeat, baseline comparison.

## ALG-03-30 — Reinforcement learning
- **Select:** Exploration/test bot or advanced NPC.
- **Apply:** Define observations/actions/reward and episode reset; train with ML-Agents; evaluate held-out scenarios.
- **Verify:** Compare scripted baseline, reward hacking, generalization and inference budget.

