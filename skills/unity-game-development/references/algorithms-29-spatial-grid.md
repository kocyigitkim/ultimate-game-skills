# Grid geometry and visibility

Domain references: S59 in [source registry](sources.md). These are candidate methods, not tested implementations. Verify the exact primary method and installed Unity version with [algorithm discovery](algorithm-discovery.md). Use the simplest applicable method.

## ALG-29-01 — Recursive shadowcasting
- **Select:** Roguelike field of view
- **Apply:** Scan octants with visible slope intervals; split at opaque cells; define wall visibility convention
- **Verify:** Compare hand-authored corners, symmetry and occlusion cases; test radius and bounds

## ALG-29-02 — Angular visibility sweep
- **Select:** Visibility polygon from segments
- **Apply:** Sort segment endpoint angles, maintain active intersections, emit nearest boundary when it changes
- **Verify:** Test convex and concave rooms, collinear endpoints and tiny gaps against ray samples

## ALG-29-03 — Bresenham line traversal
- **Select:** Discrete targeting or drawing
- **Apply:** Advance dominant axis with integer error accumulation; choose endpoint conventions
- **Verify:** Test all octants and reversal against declared cell coverage policy

## ALG-29-04 — Supercover line traversal
- **Select:** Grid collision and line of sight
- **Apply:** Enumerate all intersected cells including corner ties as required by rules
- **Verify:** Test diagonal corner blocking and compare exact segment-cell intersections

## ALG-29-05 — Cube-coordinate hex distance
- **Select:** Hex tactics movement budget
- **Apply:** Use cube-coordinate difference with components summing to zero; distance equals maximum absolute component
- **Verify:** Test neighbor distances and symmetry, compare with BFS on obstacle-free grid

## ALG-29-06 — Hex ring and spiral enumeration
- **Select:** Hex selection, spawning, effects
- **Apply:** Walk six direction segments at a fixed radius; concatenate rings in stable order
- **Verify:** Test 6r ring count for r>0, uniqueness and radius

## ALG-29-07 — Distance transform
- **Select:** Map influence and clearance
- **Apply:** Propagate minimum distance from obstacle or target cells using BFS or weighted distance rule
- **Verify:** Compare with brute-force small grids; check boundary and obstacle behavior

## ALG-29-08 — Multi-source Dijkstra map
- **Select:** Nearest objective or region assignment
- **Apply:** Seed all targets with zero; relax weighted edges; track owner and cost
- **Verify:** Compare distance with independent searches and deterministic tie policy

## ALG-29-09 — Grid line interpolation
- **Select:** Hex path previews
- **Apply:** Interpolate cube coordinates and round while preserving coordinate sum; use fixed tie policy
- **Verify:** Check adjacency and endpoint correctness; compare line reversal and boundary ties

## ALG-29-10 — Grid coordinate inverse mapping
- **Select:** Tile selection from world point
- **Apply:** Transform into grid-local frame; apply correct square/hex conversion and deterministic rounding
- **Verify:** Round-trip tile centers and test near boundaries and transformed grids
