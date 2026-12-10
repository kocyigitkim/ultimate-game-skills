# Asset production: batch plans, contracts and recovery

Use [asset discovery](asset-discovery.md), [asset generation](asset-generation.md), [asset acceptance](asset-acceptance.md) and [asset recipes](asset-recipes.md). No routine question about assets. If a provider is unavailable, search eligible licensed assets or change implementation within the approved design. Do not silently replace required content with permanent placeholders or use unauthorized providers for new generated models.

## Plan before spending

For each BOM row, establish role, context, dimensions, visual reference IDs, coordinate system, game scale, format, material slots, animation/socket requirements, platform budget, dependencies, usage rights, and acceptance fixture. Assign unique IDs and a deduplication key built from requirement revision + reference hashes + provider + settings. Link to at least one mechanic, scene or UI requirement. Record whether source asset may be used as external AI input separately from whether it can be redistributed in the game.

1. Scan project and permitted local libraries; inspect actual contents and import status. Search rights-eligible candidates using keyword/facet/semantic search, then hard filter license, security, style, format, geometry/texture and budget.
2. Choose one candidate per requirement or a pack that meets multiple requirements without unwanted dependencies. Compare documented costs (including post-processing); prefer reusable components and already-approved assets when quality is equivalent.
3. Generate approved golden references before batching. For new raster art, use OpenAI Image Generation or Meshy Image. For new generated 3D meshes, use Meshy. Discover the actual commands, model capabilities and limits via installed help/current official docs. Record task IDs, output hashes, authorized budget, credit use and provider responses. Do not log credentials. Avoid sending confidential/unlicensed source art to third parties.
4. Construct prompt from role + style DNA + geometry + viewpoint + palette + forbidden artifacts + format expectations. Produce consistent multi-view references only when required; do not claim visual multi-view consistency based on prompt alone. Verify contact sheet and compare silhouettes/materials. Use targeted regeneration, not unlimited retries.
5. Keep a staging area outside final imported assets. Validate file type, size, path containment, archive extraction, malware indicators and checksums; reject scripts or executables from untrusted asset bundles unless independently approved and audited. Inspect models in Blender/Unity. Correct transforms, pivots, scale, normals, topology, UV, LOD, rig, weights, sockets, colliders and texture channels. Preserve original source and derivative rights history.
6. Import in scoped deterministic batches through Unity, generate prefab or sprite/atlas metadata and assign references. Check no missing scripts/shaders, project-specific budget and platform overrides. Repeat import with identical inputs; detect drift. Use a test scene for real interaction and capture views before integrating into production.
7. Validate runtime and release candidate: animation contacts, controller and collider, resolution, camera, lighting, gameplay context, memory and build inclusion. Test the golden asset plus representative variants. Re-run affected tests after change. Record asset-level evidence and final acceptance.

## Failure classification

| Failure | Automatic response |
|---|---|
| No eligible search result | Expand query, try another rights-eligible source, then authorized generation. |
| Unknown license / AI input rights | Quarantine; do not upload or distribute; seek a compatible alternative. |
| API task accepted but no output | Reconcile task ID and poll authorized endpoint with backoff; avoid duplicate spending. |
| API unauthorized or credits exhausted | Continue eligible local/free candidates and independent tasks; mark required asset blocked if no legal alternative. |
| Model bad topology or texture | Post-process if feasible; otherwise bounded targeted regeneration; compare golden criteria. |
| Model not separable as required | Generate distinct component meshes or split with post-processing if geometry supports it; verify socket alignment. |
| Rig fails deformation | Verify rest pose, bone maps, weights and clip compatibility; repair, retarget, regenerate if authorized. |
| Sprite atlas bleeding | Re-pad/trim, correct alpha and import settings, test actual camera and mip behavior. |
| Build missing asset | Trace dependency closure, addressable build/content config, stripping and scene references; rebuild exact candidate. |
| Runtime looks inconsistent | Revisit art DNA, compare captured views and lighting; revise or reject asset. |

Use explicit cost/quality limits and retry bounds. Preserve unfinished provider jobs so a new session can reconcile them rather than resubmit. Reuse accepted asset variants only if their requirement and rights still match.
