# Physics and collision

Domain reference IDs: S06, S08, S17, S18 in [source registry](sources.md). Read [algorithm discovery](algorithm-discovery.md) before implementation. Select only applicable methods. For each chosen method define actual Unity version, data, edge cases, complexity and performance budget, acceptance tolerances and fallback. These are original implementation summaries and candidate test strategies, not pre-tested code.

## ALG-02-01 — Fixed timestep
- **Select:** Physics simulation.
- **Apply:** Use Unity FixedUpdate; consume buffered input once; configure timestep and max catch-up; interpolate render state.
- **Verify:** Same input across render rates; overload recovery; no double action.

## ALG-02-02 — Semi-implicit Euler
- **Select:** Simple custom particle/motor integrator.
- **Apply:** Update velocity from acceleration then position from new velocity using fixed dt.
- **Verify:** Constant acceleration analytic comparison; energy drift and timestep sensitivity.

## ALG-02-03 — Verlet integration
- **Select:** Rope/particle simulation.
- **Apply:** Predict position from current/previous and acceleration; apply constraints iteratively.
- **Verify:** Rest length tolerance, pinned endpoints, long-run stability.

## ALG-02-04 — Runge-Kutta integration
- **Select:** Smooth ODE simulation outside built-in physics.
- **Apply:** Evaluate derivatives at staged points; combine weighted increments; use only if measured need.
- **Verify:** Known analytic trajectory and timestep convergence; cost benchmark.

## ALG-02-05 — AABB overlap
- **Select:** Broad collision filtering.
- **Apply:** Compare min/max bounds on each axis, then exact query if needed.
- **Verify:** Separated/touching/contained boxes; rotated shapes require proper bounds.

## ALG-02-06 — Spatial hash grid
- **Select:** Many local queries.
- **Apply:** Hash objects into covered cells, query neighboring cells and deduplicate candidate IDs.
- **Verify:** Compare to brute force, negative coordinates, multi-cell overlap and clustering.

## ALG-02-07 — Sweep and prune
- **Select:** Broad phase for sorted intervals.
- **Apply:** Sort interval endpoints and maintain active set; filter axes and exact collision.
- **Verify:** Compare against all-pairs oracle; moving bounds and worst-case overlap.

## ALG-02-08 — BVH / dynamic AABB tree
- **Select:** Large spatial query set.
- **Apply:** Build/refit hierarchical bounds, prune disjoint nodes, query leaves; rebalance as needed.
- **Verify:** Brute-force equivalence; moving objects and query cost.

## ALG-02-09 — SAT
- **Select:** Convex polygon collision.
- **Apply:** Project convex shapes on candidate normals (and cross-product axes in 3D); separate on any disjoint interval.
- **Verify:** Touching, rotation, containment, parallel/degenerate axes; concave shapes decomposed.

## ALG-02-10 — GJK
- **Select:** Convex intersection/distance.
- **Apply:** Use Minkowski support points and update simplex toward origin; stop with tolerance/iteration bound.
- **Verify:** Known convex pairs, near-touch, degeneracy; compare engine query.

## ALG-02-11 — EPA
- **Select:** Convex penetration estimate after GJK.
- **Apply:** Expand enclosing polytope toward nearest face until convergence; return depth and normal.
- **Verify:** Overlap depth against known fixtures, failure fallback, iteration limit.

## ALG-02-12 — Continuous collision detection
- **Select:** Fast-moving objects.
- **Apply:** Use appropriate Unity collision detection or swept shape/time-of-impact query; bound movement.
- **Verify:** Thin obstacles at max speed, grazing and moving targets.

## ALG-02-13 — Impulse collision response
- **Select:** Custom simple dynamics.
- **Apply:** Compute normal relative velocity, restitution and inverse mass impulse; apply only approaching contacts.
- **Verify:** Momentum/restitution within tolerance, static body, separating contact.

## ALG-02-14 — Coulomb friction
- **Select:** Custom contact response.
- **Apply:** Clamp tangent impulse by friction coefficient times normal impulse; prefer Unity material/solver.
- **Verify:** Incline threshold, sliding deceleration, static friction stability.

## ALG-02-15 — Spring-damper
- **Select:** Suspension, tether or soft constraints.
- **Apply:** Apply restoring force -kx and damping -cv with stable tick; tune from mass.
- **Verify:** Step response, energy decay, high stiffness and stability.

## ALG-02-16 — Position-based dynamics
- **Select:** Ropes/cloth-like constraints.
- **Apply:** Predict positions, iteratively project distance/bend constraints, update velocities.
- **Verify:** Constraint residual, pin positions, high dt and collision.

## ALG-02-17 — Raycast / shape cast
- **Select:** Queries and interaction.
- **Apply:** Filter layers and triggers; use closest valid hit, shape cast where volume matters.
- **Verify:** Occlusion, starting overlap, multiple hits, high-speed path.

## ALG-02-18 — Projectile trajectory
- **Select:** Game projectiles.
- **Apply:** Integrate position/velocity with gravity; sweep between previous and new positions; expire lifetime.
- **Verify:** Analytic arc, moving target, thin surface, one damage event.

## ALG-02-19 — Hitscan
- **Select:** Instant virtual hit.
- **Apply:** Raycast from authorized origin/direction; resolve first valid hit and apply rules once.
- **Verify:** Occluders, range, layer masks, friendly target and duplicate event.

## ALG-02-20 — Overlap area effect
- **Select:** Area damage or interaction.
- **Apply:** Query radius/volume, deduplicate entity roots, apply falloff/occlusion policy.
- **Verify:** Boundary radius, multi-collider entity, no duplicate damage.

## ALG-02-21 — Ragdoll
- **Select:** Physics-driven character reaction.
- **Apply:** Configure joints/limits and mass; switch control authority; align animation on recovery.
- **Verify:** Extreme pose, joint stretch, floor collision, recover state.

