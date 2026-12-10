# Advanced level construction and solvability

Domain reference IDs: S39, S51, S52 in [source registry](sources.md). Use [algorithm discovery](algorithm-discovery.md) to verify the exact method before implementation. These are original summaries and candidate tests, not pre-tested code. Use Unity-native solutions first. Define concrete numerical tolerances, complexity and target budgets before production.

## ALG-22-01 — Lock-and-key dependency DAG
- **Select:** Progression-gated level.
- **Apply:** Model locks, keys and prerequisites; topologically order mandatory dependencies and solve inventory-aware state graph.
- **Verify:** Detect cycles, keys behind their own lock, optional branches and softlocks.

## ALG-22-02 — Answer set programming
- **Select:** Declarative procedural level constraints.
- **Apply:** Encode rooms, adjacency, objectives and constraints in ASP; sample feasible models with bounded solve time.
- **Verify:** Check all hard constraints and unsatisfiable fixture; playtest generated outputs.

## ALG-22-03 — SAT/SMT level solving
- **Select:** Discrete or numeric puzzle constraints.
- **Apply:** Encode tile, reachability or resource conditions; solve small bounded cases and extract witness.
- **Verify:** Validate witness independently in Unity; report timeout as unknown, not unsolvable.

## ALG-22-04 — AC-3 constraint propagation
- **Select:** Tile or object placement.
- **Apply:** Maintain arcs, prune unsupported values and enqueue neighbors; backtrack on empty domains.
- **Verify:** Compare against exhaustive tiny CSP; test contradictions and retry bounds.

## ALG-22-05 — Exact cover with Algorithm X
- **Select:** Tiling or placement puzzle.
- **Apply:** Represent legal placements as rows and required cells as columns; recursively select smallest constraint.
- **Verify:** Check exact cover, no overlap and multiple-solution fixtures.

## ALG-22-06 — Wilson loop-erased maze
- **Select:** Uniform spanning-tree maze.
- **Apply:** Perform random walks erasing loops until joining tree; add path to maze.
- **Verify:** Check connectivity, N-1 edges and seeded distribution on small grids.

## ALG-22-07 — Aldous-Broder maze
- **Select:** Uniform tree alternative.
- **Apply:** Walk randomly and add edge when first visiting each cell; use offline due to variable runtime.
- **Verify:** Check tree property, bounded runtime policy and reproducibility.

## ALG-22-08 — Growing-tree maze
- **Select:** Controllable maze texture.
- **Apply:** Maintain active cell list and choose newest/random mix; carve unvisited neighbors.
- **Verify:** Measure corridor length and branching distribution for parameter sweep.

## ALG-22-09 — Braided maze
- **Select:** Alternative maze paths.
- **Apply:** Start from tree maze and remove selected dead-end walls subject to constraints.
- **Verify:** Verify connectivity and cycle count; ensure gated progression not bypassed.

## ALG-22-10 — Rectangular subdivision
- **Select:** Modular interior blockout.
- **Apply:** Split floor area by minimum room dimensions and aspect ratio; place compatible doors.
- **Verify:** Check dimensions, adjacency, corridor reachability and collision.

## ALG-22-11 — Socket-based modular assembly
- **Select:** Handcrafted room modules.
- **Apply:** Join compatible oriented sockets using bounded backtracking; reject overlaps and incompatible connector dimensions.
- **Verify:** Test cap, incompatible sockets, loops, navmesh and full run.

## ALG-22-12 — Port graph embedding
- **Select:** Mission graph mapped to geometry.
- **Apply:** Place nodes and route edges under spatial constraints; validate graph semantics and physical connections separately.
- **Verify:** Compare intended versus actual adjacency and required route traversal.

## ALG-22-13 — Betweenness centrality
- **Select:** Chokepoint and traffic analysis.
- **Apply:** Compute shortest-path participation across representative origin/destination pairs.
- **Verify:** Validate on corridor and loop fixtures; compare playtest heatmaps.

## ALG-22-14 — Dominator analysis
- **Select:** Mandatory checkpoint or objective.
- **Apply:** Compute nodes dominating target in directed flow graph; identify forced progression points.
- **Verify:** Test bypass and branching fixtures; confirm mandatory gates not accidentally optional.

## ALG-22-15 — Difficulty curve segmentation
- **Select:** Pacing authored levels.
- **Apply:** Divide playthrough into encounter/rest beats; compare measured challenge and recovery times to intended curve.
- **Verify:** Review early/late failure concentrations by skill profile; validate actual runs.

## ALG-22-16 — Quality-diversity descriptor binning
- **Select:** Diverse generated levels.
- **Apply:** Choose independent descriptors such as length, branching and challenge; record quality, coverage and control separately.
- **Verify:** Use held-out seeds, measure duplicate levels and avoid claiming fun from descriptor coverage.

## ALG-22-17 — Reachability repair
- **Select:** Disconnected generated layout.
- **Apply:** Identify components and connect feasible nearest boundary pairs without violating gates; re-run state solver.
- **Verify:** Test isolated rooms and locked regions; ensure repairs do not create unintended bypass.
