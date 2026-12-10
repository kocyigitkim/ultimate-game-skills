# Advanced game AI and multi-agent planning

Domain reference IDs: S20, S21, S39, S54 in [source registry](sources.md). Use [algorithm discovery](algorithm-discovery.md) to verify the exact method before implementation. These are original summaries and candidate tests, not pre-tested code. Use Unity-native solutions first. Define concrete numerical tolerances, complexity and target budgets before production.

## ALG-24-01 — Theta star any-angle routing
- **Select:** Grid paths requiring smoother routes.
- **Apply:** Relax parent links when line of sight exists; enforce clearance and cost model.
- **Verify:** Compare collision-free path lengths and runtime with A star.

## ALG-24-02 — Weighted A star
- **Select:** Real-time search budget.
- **Apply:** Multiply admissible heuristic by configurable weight; track bounded/suboptimal behavior under valid assumptions.
- **Verify:** Compare cost and expansions to exact search on small maps.

## ALG-24-03 — Anytime Repairing A star
- **Select:** Improve path over time.
- **Apply:** Start with inflated heuristic then reduce weight and reuse search state under time budget.
- **Verify:** Test incumbent quality improvement and cancellation safety.

## ALG-24-04 — Lifelong Planning A star
- **Select:** Repeated changing graphs.
- **Apply:** Maintain g and rhs values and update inconsistent nodes when edges change.
- **Verify:** Compare repaired path against fresh Dijkstra after obstacle changes.

## ALG-24-05 — Conflict-based search
- **Select:** Small multi-agent routing.
- **Apply:** Search high-level collision constraints and low-level agent paths; branch on conflicts.
- **Verify:** Test edge swaps, bottlenecks and infeasible cases with bounded timeout.

## ALG-24-06 — Safe interval path planning
- **Select:** Time-varying obstacles.
- **Apply:** Represent each node by safe occupancy intervals; search arrival times and waiting actions.
- **Verify:** Check dynamic collisions, waiting and narrow passage cases.

## ALG-24-07 — Velocity obstacle steering
- **Select:** Local moving-agent avoidance.
- **Apply:** Construct forbidden relative-velocity cones and choose feasible preferred velocity.
- **Verify:** Test crossing agents and constrained exits; retain global routing.

## ALG-24-08 — Context steering
- **Select:** NPC directional behavior.
- **Apply:** Score directional samples for interest and danger; choose feasible direction with smoothing.
- **Verify:** Test competing goals, obstacles and local minima.

## ALG-24-09 — Threat utility with hysteresis
- **Select:** Stable enemy target choice.
- **Apply:** Score visible threats using distance, damage and objective weight; require margin to switch.
- **Verify:** Test rapid alternation, stale target and tie-breaking.

## ALG-24-10 — Blackboard behavior coordination
- **Select:** NPC shared tactical facts.
- **Apply:** Use typed scoped facts with owner, TTL and change notifications; behavior consumes snapshots.
- **Verify:** Test expired facts, conflicting writes and independent NPC state.

## ALG-24-11 — Influence diffusion
- **Select:** Tactical spatial reasoning.
- **Apply:** Spread influence across traversable neighbors with decay and obstacle constraints.
- **Verify:** Check source magnitude, barrier isolation and time budget.

## ALG-24-12 — Monte Carlo rollout evaluation
- **Select:** Discrete tactical alternatives.
- **Apply:** Sample bounded action trajectories, estimate expected value with common seeds.
- **Verify:** Compare with exact small cases and held-out opponents.

## ALG-24-13 — Behavior cloning
- **Select:** Learn test or NPC actions.
- **Apply:** Train policy from authorized demonstrations; validate held-out episodes and recovery behavior.
- **Verify:** Compare success, action error and distribution shift; no proof of human fun.
