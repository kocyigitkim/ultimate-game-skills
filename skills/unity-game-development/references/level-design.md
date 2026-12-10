# Level design, generation and verification

See S09–S13 in [sources](sources.md) and the level/world algorithm chapters. Use an authored level when its intended pacing needs precise control. Use procedural methods where variation, scale or replayability justifies complexity. Hybrid is often suitable: authored critical path plus constrained generation. Do not equate a generated mesh with a playable level.

## Production sequence

1. Define experience beats, objective, required mechanics, failure/recovery, target time, camera and narrative. Specify spatial metrics: player capsule, eye height, jump range (measured), step, minimum hallway width, doorway height, camera clearance, traversal speed, enemy ranges and safe spawn distances.
2. Build metrics gym in Unity. Run actual player movement and navigation tests; update measured values. Use a consistent scale and grid, not assumed real-world dimensions.
3. Draw adjacency graph (start, tutorial, gates, encounters, rest, secrets, exit). Annotate each edge with traversal ability, key, cost, direction and prerequisite. Design flow, landmarks, sightlines and pacing before decoration.
4. Whitebox with ProBuilder or basic meshes/colliders. Build path and constraints, add landmarks, collision, spawn and checkpoint volumes. Use actual camera and controller. Do not invest in final art before feasibility.
5. Solve and playtest: graph BFS/A* for topology; stateful search for doors/keys/abilities; movement simulator for platform jumps; NavMesh with agent radius/height for NPC routes; actual black-box player for readability. Test reverse traversal, dead ends, alternate paths, respawn, resource sufficiency and dynamic changes.
6. Encounter pass: telegraph threats, space enemies and cover, schedule waves, provide recovery space, test multiple play styles and difficulty. Balance between intense and quiet beats. Provide meaningful decisions and optional rewards, not uniform density.
7. Art pass: modular kit grid and pivots, collision fidelity, silhouette, material/lighting, audio zones and wayfinding. Keep traversal affordances recognizable. Protect navigable dimensions after art replacement.
8. Optimize: bake navigation/lighting where appropriate; LOD/culling, occlusion, streaming, pooling; measure target Player. Preserve gameplay during optimization.
9. Final validation: whole level from ordinary spawn to goal, all required routes and unlock states, replay of known defects, different resolutions and inputs, capture video and metrics. Re-test whenever geometry, player metrics, AI or gates change.

## Constructive / search-based level generation

Choose BSP for room partition, random walk or cellular automata for caves, graph grammar for mission logic, WFC for local modular adjacency, search-based generation for target metrics, constraints/SAT for hard rule satisfaction. WFC alone does not ensure connectivity, viable progression or interesting encounters. Generate gameplay graph separately or apply repair/rejection; use authored fallback when bounded attempts exhausted.

```
seed := derive(projectSeed, levelId, generatorVersion)
for attempt in 1..attemptBudget:
    graph := generateMissionGraph(seed, constraints)
    geometry := realizeGraph(graph, metrics, modularKit)
    if not validateLocalGeometry(geometry): continue
    if not reachableInStateSpace(graph, initialState, requiredGoals): continue
    if not validatePhysicalTraversal(geometry, controller, abilities): continue
    if not validateSpawnsResourcesAndNavMesh(geometry): continue
    score := measurePacingVarietyAndDifficulty(geometry)
    if meetsDeclaredTargets(score): return geometry, evidence
return validatedFallback or BLOCKED
```

State search uses `(node, keyMask, abilityMask, switches, relevant bounded resources)` rather than node only. Model consumption of keys, one-way gates, quest dependencies, checkpoints, state resets and mutually exclusive choices. BFS for uniform transitions; Dijkstra/A* for weighted. Bound state explosion with abstraction and budgets; an abstraction may yield false feasibility, so verify with actual gameplay. A solver timeout is UNKNOWN not unsolvable. For platformers derive feasible jump arcs from measured controller, include collider clearance, velocity and timing; verify with simulation and real input. NavMesh only demonstrates path existence for its configured agent type, not player jump/quest solvability.

## Validation corpus

- Curated known-good and intentionally broken fixtures: disconnected exit, key behind its own lock, insufficient resource, one-way trap, inaccessible platform, unsafe spawn, blocked door, missing NavMeshLink, post-art collider obstruction.
- Fixed regression seeds and held-out random seeds. Record generator version, seed, budgets, outcomes, retry rates, p50/p95 time, diversity and failing seeds. Report numerator and denominator; do not claim universal validity from sampling. Reject or safely repair invalid levels before exposing them.
- Collect completion rate, route length, navigation hesitation, deaths, restart count, objective discovery, optional route use, heatmaps and pacing. Human test users with no designer guidance; compare intended route and real behavior. Use results to revise layout rather than force the player through signage.
- On release: all authored mandatory levels and required endings completed through real input. For endless modes verify loop, generation and recovery under a documented finite sample and long session. Test dynamic obstacles and save/load during transitions.
