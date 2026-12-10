# Rendering, lighting and runtime graphics

Domain reference IDs: S23, S50, S53, S55 in [source registry](sources.md). Use [algorithm discovery](algorithm-discovery.md) to verify the exact method before implementation. These are original summaries and candidate tests, not pre-tested code. Use Unity-native solutions first. Define concrete numerical tolerances, complexity and target budgets before production.

## ALG-25-01 — Hierarchical Z occlusion
- **Select:** GPU visibility optimization.
- **Apply:** Build conservative depth pyramid and query object bounds; use supported renderer features first.
- **Verify:** Compare with uncullled reference under motion and near-plane cases.

## ALG-25-02 — Clustered lighting
- **Select:** Many local lights.
- **Apply:** Partition view into spatial clusters and assign intersecting lights; prefer supported pipeline.
- **Verify:** Compare lighting against reference, overflow handling and GPU cost.

## ALG-25-03 — Percentage-closer filtering
- **Select:** Soft shadow edges.
- **Apply:** Sample multiple shadow-map comparisons using controlled kernel and bias.
- **Verify:** Test acne, peter-panning and aliasing across distances.

## ALG-25-04 — Variance shadow maps
- **Select:** Filterable shadow moments.
- **Apply:** Store depth moments and estimate visibility; control light bleeding.
- **Verify:** Compare occluder boundaries, leakage and precision with shadow baseline.

## ALG-25-05 — Parallax occlusion mapping
- **Select:** Apparent surface depth.
- **Apply:** Ray march height map in tangent space with bounded samples and grazing-angle policy.
- **Verify:** Check silhouettes limitations, texture seams and GPU time.

## ALG-25-06 — Signed distance field ray marching
- **Select:** Procedural implicit rendering.
- **Apply:** Step by conservative distance bound with epsilon and iteration cap.
- **Verify:** Compare analytic intersections, thin shapes and worst-case performance.

## ALG-25-07 — Screen-space reflection ray march
- **Select:** Reflective surfaces.
- **Apply:** Trace against depth buffer, refine hit, use probes for missing information.
- **Verify:** Test off-screen reflections, disocclusion and temporal artifacts.

## ALG-25-08 — Temporal reprojection history rejection
- **Select:** Stable temporal effects.
- **Apply:** Reproject previous samples by motion vectors; reject invalid depth or changed surfaces.
- **Verify:** Test camera cuts, disocclusion, moving objects and ghosting.

## ALG-25-09 — Bilateral blur
- **Select:** Edge-preserving post effects.
- **Apply:** Weight neighboring samples by spatial and depth/normal similarity.
- **Verify:** Compare edge preservation and noise reduction at fixed budget.

## ALG-25-10 — Weighted blended transparency
- **Select:** Many translucent layers.
- **Apply:** Accumulate weighted color and revealage with documented approximation.
- **Verify:** Test sorting cases, overlapping particles and color error.

## ALG-25-11 — Physically based BRDF GGX
- **Select:** Custom material shading.
- **Apply:** Use microfacet distribution, masking and Fresnel with consistent roughness convention.
- **Verify:** Check energy behavior, roughness endpoints and pipeline reference images.

## ALG-25-12 — Spherical harmonics irradiance
- **Select:** Low-frequency ambient lighting.
- **Apply:** Project environment lighting to low-order coefficients and evaluate per normal.
- **Verify:** Compare with known constant environment and rotated directional fixture.
