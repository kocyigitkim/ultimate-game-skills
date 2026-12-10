# Level planning and procedural levels

Domain reference IDs: S10, S11, S12, S13, S19 in [source registry](sources.md). Read [algorithm discovery](algorithm-discovery.md) before implementation. Select only applicable methods. For each chosen method define actual Unity version, data, edge cases, complexity and performance budget, acceptance tolerances and fallback. These are original implementation summaries and candidate test strategies, not pre-tested code.

## ALG-04-01 — Metrics gym
- **Select:** Calibrate level constraints.
- **Apply:** Build measured test space; test actual controller/AI/camera dimensions and abilities.
- **Verify:** Every mandatory traversal metric measured; repeat after motor changes.

## ALG-04-02 — Flow graph / adjacency map
- **Select:** Level planning.
- **Apply:** Create rooms/beat nodes and directed edges with requirements; derive blockout.
- **Verify:** Check start/goal, reachability, prerequisites, pacing and alternate routes.

## ALG-04-03 — Critical path analysis
- **Select:** Mandatory objective sequence.
- **Apply:** Trace required dependencies and routes; use graph longest path only on DAG where meaningful.
- **Verify:** Cycle detection, missing objectives, required completion proof.

## ALG-04-04 — State-space BFS/A*
- **Select:** Lock-key and puzzle solvability.
- **Apply:** Search position plus inventory/ability/switch state with legal transitions.
- **Verify:** Self-locked key, consumed key, one-way trap, exact known solution.

## ALG-04-05 — Graph articulation analysis
- **Select:** Identify choke points.
- **Apply:** Use DFS discovery/low-link or remove candidate nodes; inspect bridges and articulation vertices.
- **Verify:** Known graphs; validate intended chokepoints and recovery routes.

## ALG-04-06 — Flood fill
- **Select:** Map connectivity.
- **Apply:** Traverse walkable cells with correct connectivity; label components; reject disconnected required regions.
- **Verify:** Diagonal policy, enclosed pockets, boundaries, compare BFS.

## ALG-04-07 — Jump reachability graph
- **Select:** Platform level verification.
- **Apply:** Simulate legal jump arcs from platform poses/velocity; add reachable edges with clearance.
- **Verify:** Measured controller, tight gaps, moving platforms; actual playthrough.

## ALG-04-08 — Visibility / isovist sampling
- **Select:** Wayfinding and combat layout.
- **Apply:** Cast rays from player-eye samples; estimate visible landmarks and cover.
- **Verify:** Occlusion fixtures, camera heights, landmark discovery in real sessions.

## ALG-04-09 — Encounter budget
- **Select:** Combat pacing.
- **Apply:** Assign enemy threat/cost and space constraints to beats; allocate within target intensity.
- **Verify:** Success by skill profile, no unavoidable spawn hits, recovery resources.

## ALG-04-10 — BSP dungeon
- **Select:** Rectangular rooms/corridors.
- **Apply:** Recursively split feasible rectangles; place rooms; join sibling regions; stop by size/depth.
- **Verify:** Room overlap, corridors, all rooms reachable, seed distribution.

## ALG-04-11 — Random walk / drunkard
- **Select:** Organic cave/tunnel.
- **Apply:** Carve bounded walk using seeded steps; stop at area target; connect components if needed.
- **Verify:** Coverage bounds, connectivity, loop variation and termination.

## ALG-04-12 — Cellular automata cave
- **Select:** Organic cave layout.
- **Apply:** Seed grid; apply neighbor-count birth/death rules for fixed iterations; retain/connect components.
- **Verify:** Connectivity, thin walls, seed repeat, minimum corridor widths.

## ALG-04-13 — Depth-first maze
- **Select:** Perfect maze.
- **Apply:** Randomized DFS carve into unvisited cells; backtrack until visited.
- **Verify:** All cells connected, edges=N-1 if perfect maze required.

## ALG-04-14 — Randomized Prim maze
- **Select:** Branching maze.
- **Apply:** Grow tree from frontier edges, connect only unvisited cell.
- **Verify:** Connected acyclic output, distribution and bounded memory.

## ALG-04-15 — Randomized Kruskal maze
- **Select:** Maze with union-find.
- **Apply:** Shuffle edges; union distinct components and carve selected edges.
- **Verify:** Connected, no cycles unless added; no invalid edges.

## ALG-04-16 — Room packing
- **Select:** Non-overlapping rooms.
- **Apply:** Sample rectangles; reject overlap or iteratively separate; enforce bounds and budget.
- **Verify:** Overlap, minimum size, packing ratio, fallback on impossible density.

## ALG-04-17 — Delaunay + minimum spanning tree
- **Select:** Dungeon corridor planning.
- **Apply:** Triangulate room centers; compute MST; optionally add loops; route corridors respecting obstacles.
- **Verify:** Connected graph, crossings policy, physical route validation.

## ALG-04-18 — Wave Function Collapse
- **Select:** Modular tile adjacency.
- **Apply:** Maintain possible tiles; choose low entropy cell; propagate constraints; bounded backtrack/restart.
- **Verify:** No illegal neighbors, contradictions handled, separate global solvability check.

## ALG-04-19 — Graph grammar
- **Select:** Mission and spatial generation.
- **Apply:** Rewrite graph with typed rules and constraints; realize geometry afterward.
- **Verify:** Rule termination, valid dependency graph, all goals reachable.

## ALG-04-20 — L-system
- **Select:** Branching layouts/vegetation.
- **Apply:** Iteratively rewrite symbols, interpret turtle commands; cap depth and output size.
- **Verify:** Rule count, bounds, collisions and deterministic seed.

## ALG-04-21 — Constraint satisfaction
- **Select:** Exact level/puzzle rules.
- **Apply:** Represent variables/domains and constraints; propagate, backtrack or use approved solver.
- **Verify:** Known satisfiable/unsatisfiable cases, timeout UNKNOWN, solution verification.

## ALG-04-22 — Search-based PCG
- **Select:** Target pacing and difficulty.
- **Apply:** Encode candidate layout, mutate/recombine, evaluate feasibility and fitness; keep diverse feasible set.
- **Verify:** Held-out seeds, compare constructive baseline, solvability and variety.

## ALG-04-23 — MAP-Elites
- **Select:** Diverse valid levels.
- **Apply:** Map behavior descriptors to bins; preserve best feasible candidate per bin; mutate elites.
- **Verify:** Bin coverage, fitness correctness, no invalid accepted candidate.

## ALG-04-24 — Grammar + solver hybrid
- **Select:** Constrained varied mission.
- **Apply:** Generate high-level structure then solve local placement with constraints; repair or reject.
- **Verify:** All local/global constraints and physical replay; bounded attempts.

## ALG-04-25 — Seeded generate-and-test
- **Select:** Release-safe procedural content.
- **Apply:** Generate candidate from seed/version; validate mandatory invariants; bounded retries and fallback.
- **Verify:** Fixed and held-out seeds, failure/retry rate, no invalid level exposed.

