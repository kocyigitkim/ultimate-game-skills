# Rendering, shaders and optimization

Domain reference IDs: S08, S23, S29, S30 in [source registry](sources.md). Read [algorithm discovery](algorithm-discovery.md) before implementation. Select only applicable methods. For each chosen method define actual Unity version, data, edge cases, complexity and performance budget, acceptance tolerances and fallback. These are original implementation summaries and candidate test strategies, not pre-tested code.

## ALG-09-01 — PBR metallic-roughness
- **Select:** Consistent lit materials.
- **Apply:** Use Unity Lit shader and correctly imported color/linear maps; verify channel convention.
- **Verify:** Reference lighting, metal/dielectric and roughness extremes.

## ALG-09-02 — Normal mapping
- **Select:** Surface detail.
- **Apply:** Import tangent-space normal map correctly; ensure tangent handedness/UV.
- **Verify:** Light rotation, mirrored UV, no seams or inverted normals.

## ALG-09-03 — Forward/deferred rendering choice
- **Select:** Render pipeline performance.
- **Apply:** Use supported URP/HDRP path based on light count, device and measured bandwidth; no custom renderer by default.
- **Verify:** Same representative scene benchmark CPU/GPU and compatibility.

## ALG-09-04 — Shadow mapping/cascades
- **Select:** Dynamic shadows.
- **Apply:** Tune resolution, distance, bias and cascades with actual camera and geometry.
- **Verify:** Acne, peter-panning, cascade transitions and GPU cost.

## ALG-09-05 — Baked lightmaps
- **Select:** Static illumination.
- **Apply:** Mark static contributors appropriately, generate valid UV2, bake and inspect texel budget.
- **Verify:** Bleeding, seams, dynamic object response, scene load.

## ALG-09-06 — Light probes/reflection probes
- **Select:** Indirect lighting for dynamic objects.
- **Apply:** Place probes covering movement and reflective zones; bake/update per policy.
- **Verify:** Moving object lighting continuity and probe boundary.

## ALG-09-07 — Frustum culling
- **Select:** Off-screen object cost.
- **Apply:** Use Unity renderer culling; custom bounds only where needed; maintain accurate bounds.
- **Verify:** No visible object disappears; camera sweep and render count.

## ALG-09-08 — Occlusion culling
- **Select:** Blocked geometry.
- **Apply:** Bake/enable appropriate occlusion data; tune occluders and dynamic policies.
- **Verify:** Behind walls, portals, camera edges; no incorrect cull.

## ALG-09-09 — LOD selection
- **Select:** Distance/size geometry reduction.
- **Apply:** Use LODGroup screen-relative thresholds, optional crossfade and hysteresis where needed.
- **Verify:** Camera approach/retreat, silhouette error, GPU/CPU gain.

## ALG-09-10 — GPU instancing
- **Select:** Repeated identical assets.
- **Apply:** Share mesh/material and compatible per-instance data; enable supported instancing path.
- **Verify:** Appearance variation, draw calls, target GPU benchmark.

## ALG-09-11 — SRP Batcher
- **Select:** Reduce shader setup overhead.
- **Apply:** Use compatible shader layouts and renderer configuration; measure batching stats.
- **Verify:** No shader regression, CPU render thread change.

## ALG-09-12 — Mesh simplification
- **Select:** Reduce geometry.
- **Apply:** Use approved simplifier or authored LOD; preserve UV/seams and important silhouette.
- **Verify:** Triangle budget, silhouette distance, normals and rig deformation.

## ALG-09-13 — Texture atlas
- **Select:** Batch sprites/materials.
- **Apply:** Pack with padding, UV remap, compatible sampling and compression.
- **Verify:** Mip bleed, padding, rotation, memory and draw calls.

## ALG-09-14 — Mipmapping / anisotropic filtering
- **Select:** Texture stability.
- **Apply:** Choose texture import settings and filtering per texture usage; avoid mipmaps for suitable pixel UI.
- **Verify:** Distant shimmer, oblique surfaces, memory and UI sharpness.

## ALG-09-15 — Screen-space ambient occlusion
- **Select:** Contact shading.
- **Apply:** Use supported effect with tuned radius/intensity and quality setting.
- **Verify:** Haloing, temporal stability, GPU cost and readability.

## ALG-09-16 — Tone mapping and exposure
- **Select:** HDR color presentation.
- **Apply:** Use appropriate volume/color grading and exposure policy; calibrate lighting.
- **Verify:** Dark/bright scenes, UI contrast, no clipped important cues.

## ALG-09-17 — Temporal anti-aliasing
- **Select:** Reduce temporal shimmer.
- **Apply:** Use supported pipeline AA, motion vectors and reset on camera cuts; tune ghosting.
- **Verify:** Motion edges, disocclusion, camera cuts and cost.

## ALG-09-18 — Dynamic resolution
- **Select:** GPU budget adaptation.
- **Apply:** Adjust render scale based on stable frame-time controller; clamp and hysteresis.
- **Verify:** Visual legibility, no oscillation, target frame budget.

