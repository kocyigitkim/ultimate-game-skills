# Mesh processing and game-ready geometry

Domain reference IDs: S47, S48, S49, S50 in [source registry](sources.md). Use [algorithm discovery](algorithm-discovery.md) to verify the exact method before implementation. These are original summaries and candidate tests, not pre-tested code. Use Unity-native solutions first. Define concrete numerical tolerances, complexity and target budgets before production.

## ALG-20-01 — Quadric error metric decimation
- **Select:** LOD creation.
- **Apply:** Collapse edges by quadric approximation error while protecting seams, material boundaries and landmarks.
- **Verify:** Compare silhouette, surface deviation, UV, skin and collider at target screen sizes.

## ALG-20-02 — Vertex cache reordering
- **Select:** Static indexed meshes.
- **Apply:** Reorder triangles for post-transform vertex cache locality using a verified tool.
- **Verify:** Compare triangle equivalence and benchmark vertex shader invocations.

## ALG-20-03 — Vertex fetch optimization
- **Select:** Bandwidth-bound mesh.
- **Apply:** Reorder vertices to match index access locality and update all vertex streams.
- **Verify:** Verify identical attributes per triangle and compare runtime bandwidth.

## ALG-20-04 — Meshlet clustering
- **Select:** Custom GPU-driven geometry.
- **Apply:** Group adjacent triangles within vertex and triangle limits and compute bounds; only with supported Unity render path.
- **Verify:** Check coverage, valid indices, culling bounds and GPU benchmark; otherwise use native rendering.

## ALG-20-05 — LSCM UV parameterization
- **Select:** Unwrap organic surfaces.
- **Apply:** Cut suitable seams and solve least-squares conformal coordinates; pack charts with padding.
- **Verify:** Measure stretch, overlap and texel density; inspect checkerboard in Unity.

## ALG-20-06 — UV chart packing
- **Select:** Multiple material islands.
- **Apply:** Pack charts with rotation and margins at target texture resolution; preserve intended mirrored UVs.
- **Verify:** Check non-overlap where required, utilization and mip bleed.

## ALG-20-07 — MikkTSpace tangent basis
- **Select:** Baked tangent-space normals.
- **Apply:** Match tangent generation between baker and Unity importer; preserve handedness at mirrored UVs.
- **Verify:** Render normal-map seam fixtures and compare against high-poly reference.

## ALG-20-08 — Angle-weighted normals
- **Select:** Irregular triangulation.
- **Apply:** Accumulate adjacent face normals weighted by vertex corner angle; preserve sharp edges.
- **Verify:** Test planar quad triangulations and hard-edge cube.

## ALG-20-09 — Connected component mesh separation
- **Select:** Generated articulated objects.
- **Apply:** Build face adjacency; identify shells; combine with semantic part inspection; split and name movable parts.
- **Verify:** Verify wheels/doors independently movable with preserved transform and no missing faces.

## ALG-20-10 — Degenerate triangle removal
- **Select:** Malformed generated geometry.
- **Apply:** Reject zero-area or repeated-index faces; remap indices safely and preserve valid attributes.
- **Verify:** Test intentional thin surfaces separately; compare counts and rendered silhouette.

## ALG-20-11 — Non-manifold edge inspection
- **Select:** Closed volume requirement.
- **Apply:** Count incident faces per edge; classify open boundaries separately from non-manifold edges.
- **Verify:** Known closed mesh, intentional plane and branching-edge fixtures.

## ALG-20-12 — Surface deviation sampling
- **Select:** Validate remesh against source.
- **Apply:** Sample both meshes by area; estimate bidirectional nearest-surface distance and percentiles.
- **Verify:** Use identical and known-offset fixtures; inspect thin features not captured by samples.

## ALG-20-13 — Texel density normalization
- **Select:** Consistent world materials.
- **Apply:** Estimate UV area to world surface area and rescale charts to target pixels per metre.
- **Verify:** Measure density on varied object sizes; protect intentional detail exceptions.

## ALG-20-14 — MaxRects atlas packing
- **Select:** Sprite or texture atlas.
- **Apply:** Maintain free rectangles; place by best short-side fit and split/prune overlaps; add gutters.
- **Verify:** Test non-overlap, padding, deterministic order and atlas utilization.

## ALG-20-15 — Texture edge dilation
- **Select:** Mipmapped atlas sprites.
- **Apply:** Extend nearest valid texels into gutters while retaining correct alpha semantics.
- **Verify:** Render at distant mip levels and inspect adjacent sprite contamination.

## ALG-20-16 — High-to-low normal baking
- **Select:** Detailed 3D asset.
- **Apply:** Project high-poly normals onto low-poly UV using cage and compatible tangent basis.
- **Verify:** Check ray misses, seams, hard edges and silhouette at target LOD.

## ALG-20-17 — Convex decomposition
- **Select:** Dynamic irregular collider.
- **Apply:** Partition geometry into bounded convex pieces with error and piece limits; use supported collider cooking.
- **Verify:** Compare overlaps, penetration, cost and stable physics; avoid excessive pieces.

## ALG-20-18 — Skin influence pruning
- **Select:** Mobile or constrained rig.
- **Apply:** Keep top supported weights per vertex and renormalize; preserve essential joints.
- **Verify:** Check sum, zero weights and deformation error at extreme poses.

## ALG-20-19 — Rig rest-pose alignment
- **Select:** Humanoid retargeting.
- **Apply:** Map semantic bones, normalize reference pose and inspect local axes before retargeting.
- **Verify:** Validate avatar, mirrored limbs, twists, root motion and contact poses.
