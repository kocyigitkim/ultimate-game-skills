# Spatial simulation and terrain extensions

Domain reference IDs: S39, S50, S53 in [source registry](sources.md). Use [algorithm discovery](algorithm-discovery.md) to verify the exact method before implementation. These are original summaries and candidate tests, not pre-tested code. Use Unity-native solutions first. Define concrete numerical tolerances, complexity and target budgets before production.

## ALG-23-01 — Diamond-square terrain
- **Select:** Fractal heightfield.
- **Apply:** Recursively average diamond and square neighbors with decreasing seeded perturbation.
- **Verify:** Check boundary continuity, roughness distribution and seed reproducibility.

## ALG-23-02 — Midpoint displacement
- **Select:** Procedural elevation profiles.
- **Apply:** Subdivide segments and perturb midpoint by scale-dependent amplitude.
- **Verify:** Compare endpoints, scale continuity and repeatability.

## ALG-23-03 — Worley noise
- **Select:** Cellular biome or material patterns.
- **Apply:** Compute nearest and second-nearest feature distances using spatial cells.
- **Verify:** Compare brute-force small sample and tile seam continuity.

## ALG-23-04 — Blue-noise placement
- **Select:** Natural object scatter.
- **Apply:** Generate evenly spaced stochastic samples with bounded rejection or precomputed blue-noise pattern.
- **Verify:** Check minimum separation and density variation against target mask.

## ALG-23-05 — Weighted Voronoi power diagram
- **Select:** Biomes with varied territory size.
- **Apply:** Assign by squared distance minus site weight; clamp invalid regions.
- **Verify:** Check deterministic partitions and intended region size distribution.

## ALG-23-06 — River flow accumulation
- **Select:** Terrain drainage.
- **Apply:** Compute downhill receivers, accumulate upstream area, handle sinks, extract channels by threshold.
- **Verify:** Check no uphill flow, cycles and boundary outflow; visually validate terrain.

## ALG-23-07 — Priority-flood depression fill
- **Select:** Hydrologic terrain preprocessing.
- **Apply:** Use priority queue from boundary to fill depressions or identify basins.
- **Verify:** Compare known basin spill elevations and preserved intended lakes.

## ALG-23-08 — Clipmap terrain streaming
- **Select:** Large continuous heightfield.
- **Apply:** Maintain nested grids around camera with incremental update and morph boundaries.
- **Verify:** Test camera teleport, seam stability, CPU/GPU budget and memory cap.

## ALG-23-09 — Octree spatial partition
- **Select:** 3D broad spatial lookup.
- **Apply:** Recursively subdivide bounded space by object capacity; query intersecting cells; handle moving objects.
- **Verify:** Compare results with brute force and stress dense clusters.

## ALG-23-10 — Transvoxel transition stitching
- **Select:** Mixed-resolution voxel chunks.
- **Apply:** Generate transition cells at resolution boundaries using verified lookup tables.
- **Verify:** Inspect cracks at all face orientations and compare collision meshes.

## ALG-23-11 — Signed distance field CSG
- **Select:** Procedural volumetric shapes.
- **Apply:** Combine distance fields with min/max and subtraction; extract mesh at chosen resolution.
- **Verify:** Test analytic sphere/box unions, thin features and gradient normals.

## ALG-23-12 — Ecosystem agent simulation
- **Select:** Emergent world population.
- **Apply:** Update local growth, consumption and reproduction on bounded simulation ticks; cap population.
- **Verify:** Check conservation rules, equilibrium ranges and extreme parameter stability.
