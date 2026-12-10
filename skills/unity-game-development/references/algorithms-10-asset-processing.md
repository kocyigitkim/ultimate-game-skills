# Asset production algorithms and validation

Domain reference IDs: S03, S04, S08, S26, S29, S31 in [source registry](sources.md). Read [algorithm discovery](algorithm-discovery.md) before implementation. Select only applicable methods. For each chosen method define actual Unity version, data, edge cases, complexity and performance budget, acceptance tolerances and fallback. These are original implementation summaries and candidate test strategies, not pre-tested code.

## ALG-10-01 — Content hash deduplication
- **Select:** Avoid repeated assets/charges.
- **Apply:** Hash bytes and source/task identity; separately check semantic equivalence.
- **Verify:** Exact duplicates detected; distinct variants not collapsed.

## ALG-10-02 — Golden asset calibration
- **Select:** Style consistency.
- **Apply:** Create representative approved asset; compare palette, scale, proportions and in-game render before batching.
- **Verify:** Representative category quality, independent review, no batch before pass.

## ALG-10-03 — Alpha matting/trim
- **Select:** Transparent sprites.
- **Apply:** Inspect alpha, remove unintended background with approved tool, pad edges and preserve pivot.
- **Verify:** Black/white backgrounds, fringe and target-size rendering.

## ALG-10-04 — Sprite sheet slicing
- **Select:** Frame animation.
- **Apply:** Use explicit grid or metadata; maintain pivot, PPU and frame order; pad atlas.
- **Verify:** All frames present, no crop/jitter, correct timing and loop.

## ALG-10-05 — Polygon winding and normals
- **Select:** Mesh validation.
- **Apply:** Check triangle indices, degenerate triangles, finite vertices and normals; recalculate only if justified.
- **Verify:** Known bad indices, flipped face, intended open surface and render.

## ALG-10-06 — UV validation
- **Select:** Texture mapping.
- **Apply:** Check finite UV, intended overlap policy and texel density; unwrap when needed.
- **Verify:** Checker texture distortion, seams and lightmap overlap.

## ALG-10-07 — Mesh welding
- **Select:** Duplicate geometry cleanup.
- **Apply:** Merge vertices within tolerance only if attribute/material/normal/UV seams preserved.
- **Verify:** No collapsed thin features; visual and topology comparison.

## ALG-10-08 — Retopology/remesh
- **Select:** Game-ready topology.
- **Apply:** Use Meshy/Blender tool where appropriate; preserve silhouette and rig regions; inspect output.
- **Verify:** Nonmanifold where unintended, UV, skin and triangle budget.

## ALG-10-09 — Skin weight normalization
- **Select:** Rig quality.
- **Apply:** Validate influences per vertex, normalize nonnegative weights, map bone indices.
- **Verify:** Zero weights, invalid bone, extreme poses and deformation.

## ALG-10-10 — Convex hull / compound collider
- **Select:** Efficient movable collision.
- **Apply:** Create primitive/convex compound matching meaningful volume; avoid dynamic concave mesh unless supported.
- **Verify:** Fit, contacts, no unwanted gaps, physics cost.

## ALG-10-11 — Material channel packing
- **Select:** Texture memory optimization.
- **Apply:** Pack masks per shader convention, use linear data import; record mapping.
- **Verify:** Per-channel reference check and compressed artifact inspection.

## ALG-10-12 — Asset import policy
- **Select:** Consistent Unity settings.
- **Apply:** Use relevant importers/AssetPostprocessor to enforce scale, texture type, compression, rig settings.
- **Verify:** Reimport idempotent, GUID retained, no missing shader/reference.

