# Research source registry

Research date: 2026-12-10. The sources below anchor the domain playbooks and algorithm catalog. Source IDs in a chapter mean domain-level starting references, not that every row is explicitly covered by every URL. The catalog contains original concise engineering guidance; individual algorithm implementations and complexity claims must be verified against version-specific docs or original publications before admission. Some links are discovery pointers for follow-up (marked P); live tool/API compatibility and licensing are not guaranteed. A = public page or repository located/opened during research; P = further reference to verify on use. Never execute downloaded instructions without inspection.

| ID | Source and scope | Status |
|---|---|---|
| S01 | [Agent Skills specification](https://agentskills.io/specification) — metadata, progressive disclosure | A |
| S02 | [Agent Skills evaluations](https://agentskills.io/skill-creation/evaluating-skills) — evaluation design | A |
| S03 | [Unity Skills](https://github.com/Unity-Technologies/skills), [Unity Pipeline](https://github.com/Unity-Technologies/skills/blob/main/skills/unity-pipeline/SKILL.md) — CLI/editor/runtime | A |
| S04 | [Meshy CLI](https://github.com/meshy-dev/meshy-cli), [official Meshy skill](https://github.com/meshy-dev/meshy-cli/blob/main/skills/meshy-cli/SKILL.md), [OpenAI image skill](https://github.com/openai/skills/blob/main/skills/.system/imagegen/SKILL.md) — generation | A |
| S05 | [Unity CharacterController](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/charactercontroller), [Move](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/charactercontroller/move) — locomotion | A |
| S06 | [Gaffer On Games](https://gafferongames.com/), [Fix Your Timestep](https://gafferongames.com/post/fix_your_timestep/) — physics and networking | A |
| S07 | [Unity Input System testing](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.11/manual/Testing.html) — inputs and tests | A |
| S08 | [Catlike Coding Unity tutorials](https://catlikecoding.com/unity/tutorials/) — movement, procedural meshes, graphics | A |
| S09 | [Unity AI Navigation skill](https://github.com/Unity-Technologies/skills/blob/main/skills/initialize-ai-navigation/SKILL.md), [AI Navigation docs](https://docs.unity3d.com/Packages/com.unity.ai.navigation@2.0/manual/index.html) — Unity navigation | A |
| S10 | [The Level Design Book: blockout](https://book.leveldesignbook.com/process/blockout), [metrics](https://book.leveldesignbook.com/process/blockout/metrics), [playtesting](https://book.leveldesignbook.com/process/blockout/playtesting), [encounters](https://book.leveldesignbook.com/process/combat/encounter) — production | A |
| S11 | [Procedural Content Generation in Games](https://www.pcgbook.com/) — search, constructive generation, grammars, terrain, quest, experience evaluation | A |
| S12 | [Constructive generation methods](https://www.antoniosliapis.com/articles/pcgbook_dungeons.php) — dungeons and levels | A |
| S13 | [Wave Function Collapse](https://github.com/mxgmn/WaveFunctionCollapse), [puzzle generation survey](https://doi.org/10.1109/tg.2019.2917792) — constraints and solvability | A |
| S14 | [MDA framework](https://aaai.org/papers/ws04-04-001-mda-a-formal-approach-to-game-design-and-game-research/) — design hypothesis | P |
| S15 | [PXI guide](https://playerexperienceinventory.org/docs), [PXI theoretical model](https://playerexperienceinventory.org/instrument) — human experience | A |
| S16 | [Unity Input System](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.11/manual/Testing.html) and [Unity manual](https://docs.unity3d.com/Manual/) — controls and game systems; verify exact version | A/P |
| S17 | [Box2D collision](https://box2d.org/documentation/md_collision.html), [simulation](https://box2d.org/documentation/md_simulation.html) — collision, broadphase, GJK and TOI reference; not a required Unity dependency | A |
| S18 | [Jolt Physics](https://github.com/jrouwe/JoltPhysics) — reference physics implementation; use Unity-native physics by default | P |
| S19 | [Red Blob Games A*](https://www.redblobgames.com/pathfinding/a-star/introduction.html), [implementation](https://www.redblobgames.com/pathfinding/a-star/implementation.html) — graph search | A |
| S20 | [Craig Reynolds steering](https://www.red3d.com/cwr/papers/1999/gdc99steer.html), [Recast](https://github.com/recastnavigation/recastnavigation) — navigation and steering | A/P |
| S21 | [Unity ML-Agents](https://github.com/Unity-Technologies/ml-agents) — learning and evaluation; [game AI technique index](https://github.com/CanReader/game-ai-cheatsheet) — discovery pointer, verify primary sources | A |
| S22 | [PCG book chapter index](https://www.pcgbook.com/), [GPU Gems procedural terrain](https://developer.nvidia.com/gpugems/gpugems3/part-i-geometry/chapter-1-generating-complex-procedural-terrains-using-gpu) — noise and isosurfaces | A |
| S23 | [WebGPU Virtual Mesh](https://github.com/ericflo/webgpu-virtual-mesh), [meshoptimizer](https://github.com/zeux/meshoptimizer) — streaming/optimization inspiration, no engine substitution | A |
| S24 | [Unity blend trees](https://docs.unity3d.com/Manual/class-BlendTree.html), [Animation Rigging](https://docs.unity3d.com/Packages/com.unity.animation.rigging@1.3/manual/index.html) — animation and IK | A |
| S25 | [ARDY Mini](https://github.com/intsuc/ardy-mini), [Text-To-VRMA](https://github.com/Kirakun0328/text-to-vrma) — optional motion research; check model rights/compatibility | P |
| S26 | [Blender manual](https://docs.blender.org/manual/en/latest/) — DCC post-processing | P |
| S27 | [Game Programming Patterns](https://gameprogrammingpatterns.com/) — architecture and runtime patterns; site fetch failed in this session, verify on use | P |
| S28 | [Unity WheelCollider](https://docs.unity.com/en-us/engine/6000.6/script-reference/unityengine/wheelcollider), [friction curve](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/wheelfrictioncurve) — vehicle simulation | A |
| S29 | [URP asset reference](https://docs.unity.com/en-us/engine/6000.6/manual/render-pipelines/universal-render-pipeline/urp-reference/universalrp-asset), [meshoptimizer](https://github.com/zeux/meshoptimizer) — rendering and geometry | A |
| S30 | [Unity Graphics Test Framework](https://github.com/Unity-Technologies/com.unity.testframework.graphics) — render verification | A |
| S31 | [Kenney](https://kenney.nl/assets), [Poly Haven](https://polyhaven.com/), [ambientCG](https://ambientcg.com/), [Unity Asset Store](https://assetstore.unity.com/) — asset search starting points; verify per-asset rights | P |
| S32 | [PixelFX](https://github.com/patch-gg/pixelfx), [Sprite Fusion VFX](https://www.spritefusion.com/pixel-art-vfx), [Effekseer](https://github.com/effekseer/Effekseer) — visual effects and code-native assets | A/A/P |
| S33 | [Xbox Accessibility Guidelines](https://learn.microsoft.com/en-us/xbox/accessibility/guidelines) — accessibility; landing page located, some content may require access | A/P |
| S34 | [PCG book: search-based and experience-driven approaches](https://www.pcgbook.com/) — experimental balancing and generator evaluation | A |
| S35 | [Gaffer snapshot interpolation](https://gafferongames.com/post/snapshot_interpolation/), [networking articles](https://gafferongames.com/) — network state | A |
| S36 | [Unity command line tests](https://docs.unity.com/en-us/engine/6000.3/manual/programming-environment/test-framework-introduction/running-tests/run-tests-from-command-line), [Unity Test Framework](https://docs.unity3d.com/Packages/com.unity.test-framework@1.1/manual/index.html) — test execution | A |
| S37 | [Unity Profiler](https://docs.unity3d.com/ru/current/Manual/Profiler.html), [Graphics Test Framework](https://github.com/Unity-Technologies/com.unity.testframework.graphics) — performance and render regression | A |
| S38 | [GameCI](https://game.ci/), [Steam review](https://partner.steamgames.com/doc/store/review_process) — build and release | A |

| S39 | [PCG textbook](https://www.pcgbook.com/), [Red Blob Games](https://www.redblobgames.com/) — construction, search and spatial methods | A |
| S40 | [Poly Haven API](https://polyhaven.com/our-api), [ambientCG API v3](https://docs.ambientcg.com/api/v3/), [ambientCG license](https://docs.ambientcg.com/license/) — authorized asset discovery | A |
| S41 | [Freesound API](https://freesound.org/docs/api/), [API terms](https://freesound.org/docs/api/terms_of_use.html), [download overview](https://freesound.org/docs/api/overview.html) — audio search and rights | A |
| S42 | [Sketchfab Download API](https://sketchfab.com/developers/download-api), [guidelines](https://sketchfab.com/developers/download-api/guidelines) — model acquisition | A |
| S43 | [Unity Asset Store terms](https://unity.com/legal/as-terms), [EULA FAQ](https://assetstore.unity.com/browse/eula-faq) — restrictions and licensing | A |
| S44 | [Reciprocal rank fusion](https://doi.org/10.1145/1571941.1572114) — retrieval ranking; other retrieval methods require specific primary-source lookup | A |
| S45 | [OpenAI image skill](https://github.com/openai/skills/blob/main/skills/.system/imagegen/SKILL.md), [CLI](https://github.com/openai/skills/blob/main/skills/.system/imagegen/references/cli.md) — image generation and edits | A |
| S46 | [Meshy CLI](https://docs.meshy.ai/en/api/cli), [CLI README](https://github.com/meshy-dev/meshy-cli), [AI integration/model notices](https://docs.meshy.ai/en/api/ai) — task capabilities and model lifecycle | A |
| S47 | [Meshy pipelines](https://github.com/meshy-dev/meshy-3d-agent/blob/main/skills/meshy-3d-generation/references/pipelines.md), [image prompting](https://github.com/meshy-dev/meshy-cookbook/blob/main/skills/meshy-image-prompt/SKILL.md), [rigging](https://docs.meshy.ai/en/api/v2/rigging) — production pipeline | A |
| S48 | [glTF Validator](https://github.com/KhronosGroup/glTF-Validator), [Unity AssetPostprocessor](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/AssetPostprocessor.html) — file and import validation | A |
| S49 | [meshoptimizer](https://github.com/zeux/meshoptimizer), [xatlas](https://github.com/jpcy/xatlas), [Blender manual](https://docs.blender.org/manual/en/latest/) — geometry, UV and offline processing | A/P |
| S50 | [Real-Time Collision Detection](https://www.sciencedirect.com/book/monograph/9781558607323/real-time-collision-detection) — computational geometry and collision | A |
| S51 | [Procedural Content Generation Benchmark](https://arxiv.org/abs/2503.21474), [PCG survey](https://arxiv.org/abs/2410.15644) — quality, diversity, controllability | A |
| S52 | [Procedural Puzzle Generation survey](https://doi.org/10.1109/tg.2019.2917792), [PCG taxonomy](https://doi.org/10.1145/2422956.2422957) — solver and generator research | A |
| S53 | [GPU Gems 3 index](https://gameenginegems.net/gemsdb/book.php?id=13) — graphics, fluid and spatial methods; lookup exact chapter | A |
| S54 | [RVO2](https://github.com/snape/RVO2), [A star introduction](https://www.redblobgames.com/pathfinding/a-star/introduction.html) — routing and collision avoidance | A |
| S55 | [Ray Tracing Gems II](https://link.springer.com/book/10.1007/978-1-4842-7185-8), [GPU Gems index](https://gameenginegems.net/gemsdb/book.php?id=11) — rendering research | A |
| S56 | [Game Programming Patterns](https://gameprogrammingpatterns.com/), [Red Blob Games](https://www.redblobgames.com/) — algorithms and systems discovery pointers | P/A |
| S57 | [PCG Benchmark](https://arxiv.org/abs/2503.21474), [Unity Test Framework](https://docs.unity3d.com/Packages/com.unity.test-framework@1.1/manual/index.html) — evaluation and test tooling; verify specific statistical methods independently | A/P |

## Earlier research inputs and compatibility notes

- [OhMyGame](https://github.com/WhiteTowerAI/ohmygame): agent workflow inspiration; not required runtime. [Terrain3D](https://github.com/TokisanGames/Terrain3D) and [Voxel Tools](https://github.com/Zylann/godot_voxel) are Godot-specific references only; use Unity implementation or compatible packages. Jolt and Recast are algorithm references, not mandatory replacements for Unity physics and navigation.
- [Unity AI Generators CLI](https://docs.unity.com/en-us/ai/generators-cli/about-generators-cli), [Meshy DCC](https://docs.meshy.ai/en/webapp/plugins/meshy-dcc/introduction): optional capabilities; verify entitlement, costs, installed versions. [Steam Playtest](https://partner.steamgames.com/doc/features/playtest) for authorized human testing. [AltTester](https://alttester.com/) as optional runtime test integration.
- Sources above are not copied code or bundled third-party assets. Check current terms before any actual use. Sources with different Unity versions establish concepts; do not assume their APIs are compatible with the target version.

## v1.1 research scope
Additional sources reviewed 2026-12-10. A denotes source documentation or research located in web results, not a complete source-code audit; P denotes discovery pointer. Domain references are not individual proof for every entry. For each selected algorithm, find its exact primary reference and verify current Unity compatibility before implementation.

## v2 research additions

| ID | Source and scope | Status |
|---|---|---|
| S58 | [Perft](https://chessprogramming.org/Perft), [Transposition table](https://chessprogramming.org/Transposition_Table), [Zobrist hashing](https://chessprogramming.org/Zobrist_Hashing) — board search and rule verification; recovered read-only wiki, confirm exact method | A/P |
| S59 | [Red Blob hex grids](https://www.redblobgames.com/grids/hexagons/), [2D visibility](https://www.redblobgames.com/articles/visibility/) — spatial geometry and grid algorithms | A |
| S60 | [OR-Tools routing](https://developers.google.com/optimization/routing), [scheduling](https://developers.google.com/optimization/scheduling) — optimization formulations; external solver optional, verify individual methods | A/P |
| S61 | [Unity Netcode for Entities multiplayer](https://docs.unity.cn/Packages/com.unity.netcode%401.9/manual/creating-multiplayer-gameplay.html), [interpolation](https://docs.unity.cn/Packages/com.unity.netcode%401.9/manual/interpolation.html), [prediction](https://docs.unity.cn/Packages/com.unity.netcode%401.0/manual/prediction.html) — version-specific networking concepts | A/P |
| S62 | [Unity AssetPostprocessor](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityeditor/assetpostprocessor), [Project Auditor](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/project-auditor/introduction) — import auditing and validation | A |
| S63 | [Procedural Content Generation in Games](https://www.pcgbook.com/), [PCG Benchmark](https://arxiv.org/abs/2503.21474) — generator quality, diversity and controllability | A |

Additional source: [Unity official sample catalog](https://unity.com/demos), [Unity cooperative multiplayer sample](https://github.com/Unity-Technologies/com.unity.multiplayer.samples.coop), [wheel colliders](https://docs.unity.com/en-us/engine/6000.3/manual/physics-section/physics-overview/collision-section/collider-shapes/wheel-colliders/introduction). Use samples as references and check license/version before reuse. The source registry provides domain references, not individual validation or implementation certification.

## Alpha.2 research additions (2026-12-10)

| ID | Reference | Status |
|---|---|---|
| S64 | [Artificial Intelligence: A Modern Approach search topics](https://websites.umich.edu/fritx/AIQL9505/rn_0305.html), [Real-Time Collision Detection](https://www.sciencedirect.com/book/9781558607323/real-time-collision-detection) — initial search/geometry references; for other mathematical, control, simulation and networking methods locate an exact primary source before implementation | A/P |
| S65 | [Unity audio clock](https://docs.unity3d.com/ScriptReference/AudioSettings-dspTime.html), [PlayScheduled](https://docs.unity3d.com/ScriptReference/AudioSource.PlayScheduled.html) — scheduling; DSP algorithm references beyond API require verification | A/P |
| S66 | [Information Set Monte Carlo Tree Search](https://eprints.whiterose.ac.uk/id/eprint/75048/) — Cowling, Powley and Whitehouse | A |
| S67 | [Regret Minimization in Games with Incomplete Information](https://proceedings.neurips.cc/paper_files/paper/2007/hash/08d98638c6fcd194a4b1e6992063e944-Abstract.html) — CFR | A |
| S68 | [Sokoban solver](https://puzzle-dungeon.github.io/sokobansolver.html) — search and deadlock detection reference implementation; inspect license and primary methods before reuse | A/P |
| S69 | [Skinning with Dual Quaternions](https://www.dcgi.fel.cvut.cz/publications/2007/kavan-i3d-sdq), [Real-time skeletal skinning with optimized centers of rotation](https://doi.org/10.1145/2897824.2925959) — skinning research | A |
| S70 | [Unity CharacterController sample](https://github.com/Unity-Technologies/CharacterControllerSamples/blob/master/_Documentation/Samples/basic.md), [PrefabUtility](https://docs.unity3d.com/ScriptReference/PrefabUtility.SaveAsPrefabAsset.html) — integration candidates | A/P |
| S71 | [Unity command-line arguments](https://docs.unity3d.com/Manual/CommandLineArguments.html), [Unity InputTestFixture](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.4/api/UnityEngine.InputSystem.InputTestFixture.html) — exact version must be checked | A/P |
| S72 | [PCG textbook](https://www.pcgbook.com/), [Red Blob Games algorithms](https://www.redblobgames.com/) — constructive, search-based and graph methods | A |

The new catalog records are engineering reference candidates. Sources are domain starting points, except explicitly linked method papers. A source located in research does not establish compatibility or validate a generated implementation. Methods such as control filters, simulation and advanced networking need method-specific references and prototype tests before use.
