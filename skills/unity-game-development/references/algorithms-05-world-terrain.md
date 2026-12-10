# Terrain, procedural worlds and spatial generation

Domain reference IDs: S08, S11, S22, S23 in [source registry](sources.md). Read [algorithm discovery](algorithm-discovery.md) before implementation. Select only applicable methods. For each chosen method define actual Unity version, data, edge cases, complexity and performance budget, acceptance tolerances and fallback. These are original implementation summaries and candidate test strategies, not pre-tested code.

## ALG-05-01 — Perlin / gradient noise
- **Select:** Smooth terrain height variation.
- **Apply:** Sample coherent noise on world coordinates; scale amplitude/frequency; use stable seed offset.
- **Verify:** Chunk border continuity, reproducibility, amplitude bounds.

## ALG-05-02 — Simplex noise
- **Select:** Coherent procedural variation.
- **Apply:** Use validated implementation and seeded coordinates; choose scale and dimensions.
- **Verify:** Known values, continuity, benchmark vs alternative.

## ALG-05-03 — Fractal Brownian motion
- **Select:** Multi-scale terrain.
- **Apply:** Sum octaves with lacunarity and persistence; normalize range.
- **Verify:** Height distribution, octave aliasing and chunk seams.

## ALG-05-04 — Ridged multifractal
- **Select:** Mountain ridges.
- **Apply:** Transform noise by inverted absolute value and combine weighted octaves.
- **Verify:** Ridge shape, range, erosion compatibility.

## ALG-05-05 — Domain warping
- **Select:** Organic terrain patterns.
- **Apply:** Offset sample coordinates by secondary noise fields before main sampling.
- **Verify:** Continuity, no unintended extreme distortion or seam.

## ALG-05-06 — Thermal erosion
- **Select:** Slope relaxation.
- **Apply:** Transfer material downhill above talus threshold, conserve mass within boundaries.
- **Verify:** Mass conservation, slope distribution, iteration stability.

## ALG-05-07 — Hydraulic erosion
- **Select:** River-like terrain features.
- **Apply:** Simulate water flow/sediment deposition or bounded droplets; enforce numerical limits.
- **Verify:** Mass accounting, plausible drainage, repeatable seed and cost.

## ALG-05-08 — Voronoi partition
- **Select:** Biomes and territories.
- **Apply:** Assign cells/points nearest seeded sites; use distances and adjacency.
- **Verify:** Full coverage, deterministic ties, boundary transitions.

## ALG-05-09 — Poisson disk sampling
- **Select:** Natural prop distribution.
- **Apply:** Select active samples, propose within annulus; accept if min distance and constraints hold; grid acceleration.
- **Verify:** Minimum spacing, density, boundaries, seed and runtime.

## ALG-05-10 — Stratified sampling
- **Select:** Even scatter with variation.
- **Apply:** Partition into cells, jitter samples, filter terrain/biome conditions.
- **Verify:** Density per region, no forbidden placement, spacing where required.

## ALG-05-11 — Marching squares
- **Select:** 2D contour extraction.
- **Apply:** Classify cell corners by scalar threshold; interpolate crossings; resolve ambiguous cases consistently.
- **Verify:** Known field contours, no cracks, topology and winding.

## ALG-05-12 — Marching cubes
- **Select:** Voxel isosurface.
- **Apply:** Classify eight corners; use tested case table and interpolated edges; ensure boundary consistency.
- **Verify:** Sphere/plane fields, ambiguous topology, adjacent chunk seams.

## ALG-05-13 — Dual contouring
- **Select:** Sharp voxel features.
- **Apply:** Estimate Hermite samples/normals; solve bounded QEF for cell vertex; connect faces.
- **Verify:** Sharp features, nonmanifold checks, chunk seams and QEF degeneracy.

## ALG-05-14 — Greedy voxel meshing
- **Select:** Block world geometry.
- **Apply:** Merge coplanar adjacent faces with equal material/light properties; emit quads.
- **Verify:** Compare exposed surface to naive mesh, seams, UV and triangle count.

## ALG-05-15 — Quadtree terrain LOD
- **Select:** Large heightfield.
- **Apply:** Split by error/distance with hysteresis, enforce neighboring LOD compatibility or stitch.
- **Verify:** No cracks/pop beyond tolerance; camera sweep and performance.

## ALG-05-16 — Chunk streaming
- **Select:** Large worlds.
- **Apply:** Map player position to chunks; async load prioritized radius; unload with hysteresis and handle lifecycle.
- **Verify:** Fast travel, memory plateau, missing asset, boundary and cancellation.

## ALG-05-17 — Floating origin
- **Select:** Very large worlds.
- **Apply:** Shift local coordinate origin at threshold; synchronize physics, particles, navigation and persisted global coords.
- **Verify:** Repeated shifts, precision, no visible teleport or save corruption.

## ALG-05-18 — Road spline generation
- **Select:** Roads and tracks.
- **Apply:** Sample spline by arc length, build mesh frames, widths and banks; validate grade/curvature.
- **Verify:** No gaps/self-overlap, drivable path, correct normals and collider.

