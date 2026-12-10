# Genre and profile composition

Select one or more compatible subgenres from [subgenres](subgenres.md). Do not assume that an unfamiliar genre is unsupported: decompose it into mechanics, research missing methods, and create a project-local profile. Select the dominant core loop, then merge the additional profiles by requirement identity, not name similarity alone.

| Dimension | Choices / resolution |
|---|---|
| Game dimension | 2D, 2.5D, 3D, hybrid; choose from requested experience |
| World | Linear, branching, hub, arena, open world, procedural, persistent, instanced |
| Camera | First person, third person, side, top-down, isometric, fixed, orbit, split screen, XR |
| Player model | Solo, local co-op, online co-op, PvP, PvE, asynchronous, persistent multiplayer |
| Visual | Pixel art, hand-drawn, low poly, stylized, realistic, voxel, abstract, mixed |
| Platform | One or more [platform profiles](platform-profiles.md) |
| Scale | Micro, Indie, Professional, Enterprise; choose smallest adequate process |
| Content | Authored, procedural, hybrid; fixed or repeatable loop |
| Session | Finite campaign, round/match, endless, idle, persistent |
| Delivery | Prototype, vertical slice, full playable build, patch, audit, release candidate |

## Merge procedure

1. Extract stated creative requirements. Ask only essential missing game information that cannot be inferred or delegated.
2. Select genre IDs, world and camera, player model, platforms, style, scope, content and session. Preserve constraints from user and existing project.
3. Derive required mechanics from profile loops, gameplay rules and requested features. Match each to a [mechanic recipe](mechanic-recipes.md), or research and define a project-local recipe. Assign unique requirement IDs.
4. Resolve conflicts by explicit user intent first, then existing approved design, then evidence-backed compatible technical choices. Never silently drop a mandatory mechanic. For example, do not use an unbounded physics timestep for online rollback; research an appropriate deterministic simulation or authority model.
5. Map all mandatory mechanics to algorithm candidates, acceptance tests, asset BOM, scene/system ownership and performance budgets. Check platform constraints before production.
6. Build a playable prototype with the combined loop. Test integration seams, not just individual genre features. Then apply [master workflow](master-workflow.md).

Example: open-world survival racing co-op combines racing, survival crafting and cooperative profiles. It requires driving, track and road network, resource and crafting, enemy behavior, world streaming, network authority, shared inventory and persistence. Test full race, resource collection and craft, joint exploration, reconnect and simultaneous edits; test actual combined gameplay.

Do not force optional genre conventions (e.g. loot boxes, multiplayer, online accounts, an economy, live service) into a game without design need.


Read the selected [family playbooks](genre-playbooks/index.md) and [subgenre mappings](../assets/subgenre-playbooks.json) for prototype sequence, candidate IDs, fixtures and subgenre-specific acceptance. Filter candidate links; add missing requirements and never assume every family mechanic is mandatory.
