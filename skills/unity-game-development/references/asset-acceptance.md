# Asset quality gates and acceptance

Define asset-specific numeric tolerances before production. Use project/device budgets rather than fixed global numbers. For each gate record expected value, measured value, tolerance, status, tool/version and evidence. Do not mark unavailable measurements PASS.

| Gate | Acceptance oracle | Negative fixture |
|---|---|---|
| BOM | Required roles have accepted assets or explicit pending/blocker | Missing collision proxy or required animation |
| Rights | Actual use, modification, build/source distribution and AI-input rights verified as applicable | NC-only or unknown license in commercial game |
| Acquisition | Allowed source, file integrity, safe archive, source hash and cost record | Truncated zip or traversal entry |
| Art | Golden asset match at target scale, consistent style and readable silhouette | Wrong palette, wrong angle, clipped object |
| Image | Valid dimensions, alpha, mip padding, correct color space | Matte halo, atlas bleed, unreadable icon |
| Mesh | Valid indices, no unwanted degenerates, expected bounds/pivot, topology budget, correct orientation | NaN vertex, inverted axis, mixed units |
| UV/material | Required map set and shader compatibility, seam/stretch tolerances | Missing map, flipped normal channel |
| Rig | Bone mapping, weights, rest pose, motion and deformation within bounds | Unweighted vertices, incorrect limb mapping |
| Animation | Contact timing, root trajectory, transitions, interruption, loop seam | Foot sliding or T-pose on transition |
| Prefab | Required components and references; instantiate and destroy cleanly | Missing script, collider or dependency |
| Runtime | Normal player interaction succeeds and target performance meets budget | Door cannot open or wheel is welded to body |
| Final build | Candidate contains required assets and legal notices; no debug data or unauthorized raw assets | Missing addressable bundle, source-only restricted asset |

Use automatic objective checks plus semantic visual review. A high composite score cannot override a hard failure. Keep a comparison manifest for candidates and rejection reasons. If an asset changes, invalidate dependent prefab, scene, material, visual and gameplay evidence. For packs evaluate representative elements and all required per-item technical checks. For human-like animation use motion capture evidence when available; no claim of human validation based on model review alone.
