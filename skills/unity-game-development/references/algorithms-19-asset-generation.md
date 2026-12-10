# Generative asset planning and production

Domain reference IDs: S45, S46, S47, S48, S49 in [source registry](sources.md). Use [algorithm discovery](algorithm-discovery.md) to verify the exact method before implementation. These are original summaries and candidate tests, not pre-tested code. Use Unity-native solutions first. Define concrete numerical tolerances, complexity and target budgets before production.

## ALG-19-01 — Reference-sheet generation
- **Select:** Consistent model or character concept.
- **Apply:** Generate full-object views with neutral lighting and consistent scale and design; choose canonical reference before Meshy.
- **Verify:** Compare silhouette and landmarks across views; reject inconsistent topology cues.

## ALG-19-02 — Seeded prompt variants
- **Select:** Provider exposes reproducible seeds.
- **Apply:** Hold style and settings fixed; change one semantic attribute and save seed and task ID; do not assume deterministic provider output.
- **Verify:** Compare repeated and variant outputs; report differences and actual reproducibility.

## ALG-19-03 — Contact-sheet selection
- **Select:** Multiple authorized image candidates.
- **Apply:** Render thumbnails at target display size with same framing; rank against art DNA and requirements.
- **Verify:** Include wrong style and unreadable silhouette fixtures; verify rejection independent of beauty score.

## ALG-19-04 — Masked inpainting
- **Select:** Local raster defect.
- **Apply:** Use authorized provider edit with mask preserving surrounding design; compare unchanged areas.
- **Verify:** Measure outside-mask deviation and inspect edge artifacts at target scale.

## ALG-19-05 — Outpainting
- **Select:** Extend environment background.
- **Apply:** Extend canvas with protected existing region and consistent perspective and lighting.
- **Verify:** Check seam continuity, perspective and original content preservation.

## ALG-19-06 — Alpha edge decontamination
- **Select:** Cutout sprites.
- **Apply:** Estimate edge foreground color against original matte; clean fringe without eroding silhouette.
- **Verify:** Render on dark, bright and saturated backgrounds; detect halos and missing fine edges.

## ALG-19-07 — Signed distance field sprite outline
- **Select:** Scalable outline or icon.
- **Apply:** Compute signed distance transform and threshold in shader or raster; use appropriate padding.
- **Verify:** Check thin features and edge uniformity across resolutions; inspect atlas bleed.

## ALG-19-08 — Palette quantization
- **Select:** Pixel art or limited palette.
- **Apply:** Use fixed palette nearest color or median cut; evaluate dithering only if stylistically appropriate.
- **Verify:** Compare palette count, transparency, silhouette and temporal consistency.

## ALG-19-09 — Ordered dithering
- **Select:** Retro gradient rendering.
- **Apply:** Use tiled Bayer threshold to distribute quantization error predictably.
- **Verify:** Check repeating pattern at target resolution and no temporal crawl.

## ALG-19-10 — Floyd-Steinberg dithering
- **Select:** Offline limited-color raster.
- **Apply:** Diffuse quantization error to neighboring pixels; protect transparent pixels and edges.
- **Verify:** Measure palette constraint and inspect seams; avoid frame-to-frame flicker.

## ALG-19-11 — Seamless texture synthesis
- **Select:** Tiling materials.
- **Apply:** Use periodic generation or offset-and-edit tile seams; compare opposite borders and render repeated plane.
- **Verify:** Check normal, roughness and color tile continuity across mip levels.

## ALG-19-12 — Triplanar material preview
- **Select:** UV-independent environmental prototype.
- **Apply:** Blend axis projections by normalized surface normal weights; test scale and seams; use final material budgets.
- **Verify:** Rotate sample geometry and compare seam, projection and GPU cost.

## ALG-19-13 — Sprite frame registration
- **Select:** Generated animation frames drift.
- **Apply:** Align stable anchor or feature landmarks before atlas packing; preserve intended root translation separately.
- **Verify:** Check frame pivots, contact points and visual jitter on playback.

## ALG-19-14 — Prompt lineage and task reconciliation
- **Select:** Paid asynchronous generation.
- **Apply:** Hash normalized brief and provider settings; store task ID immediately; query existing task before any retry.
- **Verify:** Simulate timeout after create and crash after submission; verify no duplicate paid call.

## ALG-19-15 — Adaptive regeneration
- **Select:** Output fails quality gate.
- **Apply:** Classify defect into prompt, source, geometry, rig, import or runtime; revise only affected inputs and limit attempts.
- **Verify:** Inject each failure class; verify post-process preferred over redundant generation where feasible.
