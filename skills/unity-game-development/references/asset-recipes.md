# Asset production recipes

Select only applicable records. These are reference recipes, not executed test results. Use the corresponding JSON catalog and the stage-specific [master workflow](master-workflow.md).

Use [asset discovery](asset-discovery.md), [generation](asset-generation.md), [acceptance](asset-acceptance.md) and [batch production](asset-production-deepening.md). Use OpenAI/Meshy for new raster images and Meshy for generated 3D models; source eligible existing assets first.

## Characters

| id | family | name | production | acceptance |
|---|---|---|---|---|
| AST-001 | Characters | Humanoid player | Concept and turnaround; Meshy 3D; retopology; humanoid rig; skin; animations; prefab | Multi-angle silhouette, bone mapping, deformation, foot and hand contacts, real controller test |
| AST-002 | Characters | Humanoid NPC | Reuse approved modular rig or Meshy variants; attach clothing; shared animation set | Variation consistency, skin clipping, navigation and animation transitions |
| AST-003 | Characters | Creature / quadruped | Meshy model; generic rig; author limb contact and locomotion; collider layout | Anatomical continuity, foot contacts, turn/idle, slope and collision tests |
| AST-004 | Characters | Robot / mechanical | Meshy model or modular parts; separate articulated joints; hierarchy and pivots | Joint limits, no clipping through body, attachment transforms, interaction |
| AST-005 | Characters | Portrait and dialogue | OpenAI/Meshy images from licensed reference; expressions; standardized crop | Identity consistency, readable expression, alpha and UI fit |
| AST-006 | Characters | 2D character | Generate consistent sprites; align frame grid; cleanup alpha; animation clips | Foot/pivot stability, frame readability, no unintended blur, runtime animation |
| AST-048 | Characters | First-person arms | Generate consistent reference art with OpenAI/Meshy, use Meshy for 3D arms and authorized rig, align hands and camera | No camera clipping, grip anchors, correct skeleton, animation and actual weapon interaction |
| AST-049 | Characters | Crowd archetype variants | Use golden character and variation plan; acquire or generate only distinct silhouettes; shared rigs when valid | No obvious duplicates in test crowd, LOD and draw budget, rig integrity |
| AST-050 | Characters | Modular armor set | Specify attachment sockets and character bounds before Meshy generation; post-process each item separately | Fits reference poses, no clipping in representative animations, independent equip/unequip |
| AST-051 | Characters | Hair and accessory set | Generate or source approved reference; Meshy models for new 3D, test alpha/material and bone attachment | No transparency sorting artifacts, stable movement, budget and compatible rig |

## Vehicles

| id | family | name | production | acceptance |
|---|---|---|---|---|
| AST-007 | Vehicles | Road car | Meshy concept-to-model; separate wheels and body; pivot, suspension, collision and material pass | Wheel alignment and radius, chassis scale, suspension travel, steering and real driving |
| AST-008 | Vehicles | Motorcycle | Meshy model; split wheels, fork and frame; rider anchors; rig | Lean angles, wheel contacts, rider hand/foot anchors, physics stability |
| AST-009 | Vehicles | Aircraft | Meshy model; split control surfaces; cockpit and hardpoints; UV/material | Control surface axes, scale, lift model separately validated, camera and animation |
| AST-010 | Vehicles | Ship | Meshy hull and deck parts; buoyancy proxy; rig and attachments | Waterline, collider, buoyancy sample positions, docking |
| AST-011 | Vehicles | Train | Meshy body and cars; couplers, bogies, rail alignment | Coupler offsets, track clearance, doors, train path |
| AST-052 | Vehicles | Vehicle interior | Generate separate controls, dashboard and seat geometry from owned references via Meshy; align to vehicle scale | Driver eye line, steering wheel/pedal animation, collider and camera clearance |
| AST-053 | Vehicles | Vehicle damage parts | Generate separable parts via Meshy or authorized existing model; prepare pivots, rigidbody and damage state variants | No disappearing functional geometry, stable fragment budget and correct reset |

## Environment

| id | family | name | production | acceptance |
|---|---|---|---|---|
| AST-012 | Environment | Modular building kit | Define grid, socket conventions and dimensions; Meshy individual modules; collision and LOD | Snap gaps, sockets, door dimensions, player and NPC reachability |
| AST-013 | Environment | Interior room | Plan functional rooms and path; search/generate furniture and materials; modular assembly | Clearance, interaction, navigation, lighting, readability |
| AST-014 | Environment | Road kit | Build spline and cross section; Meshy roadside assets; material and decal kit | Seams, lane width, grade, collisions, tire surfaces |
| AST-015 | Environment | Natural terrain | Generate heightmaps and biome rules; find or create foliage/rocks; Unity Terrain | Slope and traversal, terrain seams, scale, culling, performance |
| AST-016 | Environment | Foliage | Search or Meshy 3D; alpha textures, billboards, LOD and wind | Silhouette, alpha artifacts, LOD transitions, density and frame budget |
| AST-017 | Environment | Rock and cliff | Meshy model variants or licensed set; UV, collider proxies and LOD | Grounding, intersection, scale, silhouette, rendering budget |
| AST-018 | Environment | Dungeon kit | Specify room grid, sockets, floor and wall thickness; Meshy modules; bake navigation | Door width, connectivity, roof/camera, collision, no inaccessible routes |
| AST-019 | Environment | Voxel block materials | Generate texture tile sets, palette and material atlas; procedural geometry | Tile seams, consistent scale, face occlusion, chunk seams |
| AST-020 | Environment | Water surface | Shader and material; normal textures; procedural foam; Unity integration | Wave continuity, transparency, reflections, physics surface alignment |
| AST-021 | Environment | Sky and atmosphere | Licensed HDRI or OpenAI/Meshy art converted to correct projection; lighting tuning | Seams, exposure, horizon, tone mapping, orientation |
| AST-054 | Environment | Procedural city landmarks | Create modular planning footprint, Meshy landmark models, OpenAI/Meshy visual references and material variants | Navigable approach, silhouette readable, collision, distance LOD and world scale |
| AST-055 | Environment | Bridge and tunnel kit | Create modular segments with declared cross-section, sockets, slope and clearance; Meshy generation or existing asset | No gap, correct wheel/player clearance, colliders and NavMesh |
| AST-056 | Environment | Cave and rock modular set | Define entrance and tunnel sockets; Meshy rock variants plus authorized seamless surfaces | No visible seam, reachable paths, collision and lighting |
| AST-057 | Environment | Indoor lighting kit | Source or generate lamps and meshes, configure Unity lights and bake/real-time policy | No missing materials, consistent exposure, light bounds and GPU budget |
| AST-058 | Environment | Water shoreline kit | Generate or source rock/sand/foam art, author Unity water/shore materials and geometry | No visible seams, correct depth transition, physics/render agreement |

## Props

| id | family | name | production | acceptance |
|---|---|---|---|---|
| AST-022 | Props | Static decoration | Search compatible asset or Meshy; optimize mesh and LOD; simple collider if needed | Scale, pivot, material, surface contact, no invisible obstruction |
| AST-023 | Props | Interactable door | Meshy door and frame separately; hinge pivot, animation/collider, state component | Swing clearance, locked/unlocked state, collision sync and persistence |
| AST-024 | Props | Pickup item | Meshy 3D or OpenAI/Meshy sprite; icon from same approved design; trigger prefab | Visual identity, size, pickup range and item data association |
| AST-025 | Props | Destructible prop | Meshy source model; fracture into licensed derivative fragments; debris proxies | Fragments, mass budget, collision, pooled cleanup, visual continuity |
| AST-026 | Props | Tools and equipment | Generate Meshy model; hand sockets, attachment points, variant textures | Grip alignment, usable orientation, animation and equip/unequip |
| AST-027 | Props | Building pieces | Generate modular Meshy pieces to predefined dimensions; snap anchors and support metadata | All rotations, structural connections, no intersections, placement test |
| AST-059 | Props | Modular weapon parts | Meshy for new 3D models from consistent references; separate animation components and sockets | Grip/aim alignment, collision and animation, no missing pieces |
| AST-060 | Props | Puzzle interactable set | Generate visual language with OpenAI/Meshy; prepare distinct states and tactile/audio feedback | Every state distinguishable, correct target, color-independent feedback |
| AST-061 | Props | Sports equipment | Specify rule-critical dimensions, source or Meshy model, separate visual collider and mass targets | Calibrated bounce/size, visible ball at camera distance, valid scoring collision |
| AST-062 | Props | Building machinery | Generate Meshy components with typed ports, movement pivots and modular dimensions | Ports align, animation/collision matches state, runtime interactions |

## 2D

| id | family | name | production | acceptance |
|---|---|---|---|---|
| AST-028 | 2D | Tileset | Generate or acquire consistent tile set; slice, edge cleanup, atlas and rule tile setup | Neighbor transitions, pixel density, collision outlines, tile seam |
| AST-029 | 2D | Parallax background | OpenAI/Meshy image layers with intentional depth; mask; repeat if required | Seams, aspect ratios, camera coverage, depth ordering |
| AST-030 | 2D | Sprite effect | Generate image or use procedural code; align frames, atlas and pivot | Timing, alpha, looping, readability, frame budget |
| AST-031 | 2D | Collectible icon | Generate at target style; crop with safe margin; alpha or consistent background | Readable at target pixel size, color-independent meaning, UI states |
| AST-063 | 2D | Isometric tileset | Create perspective/grid spec; generate via OpenAI/Meshy and post-process edges and masks | Grid alignment, seams, overlap priority, readability at target pixel size |
| AST-064 | 2D | Terrain autotile set | Specify adjacency masks and variants, generate style-matched sprites and atlas | Test every supported adjacency and edge combination, no gaps |
| AST-065 | 2D | Directional character sheet | Generate consistent approved views/poses, separate frames and register pelvis/feet | Direction changes, same proportions and palette, loop and sprite pivots |
| AST-066 | 2D | Board and card illustration | Produce illustrations with OpenAI/Meshy; render actual text separately in Unity | Text clarity, consistent style, no hidden info leakage, localization fit |

## Materials

| id | family | name | production | acceptance |
|---|---|---|---|---|
| AST-032 | Materials | PBR surface | Find compatible maps or generate; derive separate licensed maps; normalize channel conventions | Albedo, normal orientation, roughness/metallic mapping, tiling and lighting |
| AST-033 | Materials | Stylized surface | Palette, texture or procedural shader; align scale and lighting with art DNA | Color consistency, shader variants, readability across lighting |
| AST-034 | Materials | Decal | OpenAI/Meshy or licensed image; alpha mask; correct blend and placement | Edge artifacts, depth bias, visible order and overdraw |
| AST-070 | Materials | Trim sheet | Generate or source tileable bands; assign consistent UV density and material channels | No bleed at mip levels, aligned seams, correct metallic/roughness conversion |
| AST-071 | Materials | Terrain blend layers | Find or generate tileable soil, grass, rock and wet variations; configure terrain layers | Seamless transitions, color consistency, compression and material budget |
| AST-072 | Materials | Emission mask | Generate visual source, isolate emission channel and preserve underlying texture | No unintended glowing surfaces, HDR exposure, performance and flash safety |

## UI

| id | family | name | production | acceptance |
|---|---|---|---|---|
| AST-035 | UI | HUD and menu | Design component system; produce icons with OpenAI/Meshy; implement native text, layout and states | Keyboard/gamepad/touch, safe area, contrast, localization, live data |
| AST-036 | UI | Font | Find licensed fonts with required language glyph coverage; use TMP or supported text system | License, fallback glyphs, size, wrapping, dynamic layout |
| AST-037 | UI | Inventory and cards | Generate art and icons; use data-driven native layout and live values | Card identity, legibility, dragging, keyboard, responsive layout |
| AST-067 | UI | Controller glyph atlas | Source licensed icons or generate original generic ones; map actual bindings per device | Correct action display after remapping, readable sizes, platform-specific rules |
| AST-068 | UI | Responsive panel component | Generate panel decoration only where needed; build native layout, anchors, focus and state variants | Multiple aspect ratios, long translations, keyboard/gamepad navigation |
| AST-069 | UI | Minimap icons | Create silhouette and shape-based distinctions; map world position separately | Correct scale, rotation, markers and color-independent readability |

## Audio

| id | family | name | production | acceptance |
|---|---|---|---|---|
| AST-038 | Audio | One shot SFX | Search authorized source or approved generator; edit, normalize and import | Clipping, trigger timing, repetition, spatialization |
| AST-039 | Audio | Loop ambience | Source or generate within rights; edit loop and blend transitions | Seam, loudness, spatial context, repeated play |
| AST-040 | Audio | Music and stems | Authorized licensed tracks or generation; BPM metadata and transition points | Rights, beat sync, loop seams, mixer balance |
| AST-041 | Audio | Voice | Authorized recorded/generated voice; pronunciation and subtitle alignment | Rights/consent, intelligibility, subtitle accuracy, correct triggers |
| AST-077 | Audio | UI feedback palette | Find or generate authorized sound effects with consistent loudness and short durations | No excessive repetition or clipping, settings and input feedback |
| AST-078 | Audio | Engine loop layers | Use licensed or authorized audio, align RPM bands and crossfade layers | No abrupt seam, consistent RPM response, no clipping at combined gain |
| AST-079 | Audio | Rhythm timing chart assets | Use authorized original music and annotate beat timestamps; schedule DSP playback | Beat alignment, rights, pause/resume, calibrated input and no false timing claims |

## Animation

| id | family | name | production | acceptance |
|---|---|---|---|---|
| AST-042 | Animation | Locomotion clips | Meshy motion when available; retarget rig; adjust root motion and transitions | Stride, foot slip, pelvis, start/stop/turn, real movement alignment |
| AST-043 | Animation | Interaction clips | Generate compatible motion; align hand/prop using IK and animation events | Exact contact time, reach, object attachment, interruption recovery |
| AST-044 | Animation | Facial and lip sync | Rig blendshapes or bones; viseme mapping to authorized audio | Mouth timing, deformation, expression transitions, accessibility |
| AST-073 | Animation | Quadruped locomotion | Use approved rig; source or Meshy animation where supported; correct foot phase via IK | Ground contact, gait transition, slopes and root motion alignment |
| AST-074 | Animation | Weapon reload clip | Create or acquire rig-compatible clip, align magazine/hand anchors and gameplay commit marker | No ammo/animation mismatch, interruptions, hand contacts and camera view |
| AST-075 | Animation | Vehicle entry and exit | Coordinate door, character rig and seat anchors; use authored or authorized retargeted clips | Door collision, seat alignment, safe exit and cancel transition |
| AST-076 | Animation | Combat reaction suite | Retarget or generate compatible clips, choose deterministic direction/state rules | Correct impact direction, recovery, interrupted animation and no permanent stun |

## VFX

| id | family | name | production | acceptance |
|---|---|---|---|---|
| AST-045 | VFX | Combat particles | Unity particle system/VFX Graph; sprite generated via OpenAI/Meshy or licensed procedural source | Hit event sync, overdraw, no distracting or excessive flash |
| AST-046 | VFX | Weather and atmosphere | Unity particles or shaders; bounded spawn and near-camera volumes | Long-session performance, transitions, visibility, accessibility |
| AST-080 | VFX | Trail and slash | Use Unity trails or procedural mesh; generated source textures only when necessary | Contact alignment, frame-independent emission, bounds and accessibility |
| AST-081 | VFX | Destruction debris | Prepare pooled physics or particle effects with clear lifetime and budget | No runaway objects, collider cleanup, effect not obscuring gameplay |
| AST-082 | VFX | Weather transition layers | Author Unity weather parameters and particle fields; use generated textures if needed | Smooth state transitions, indoor exclusion, frame time and photosensitivity |

## Marketing

| id | family | name | production | acceptance |
|---|---|---|---|---|
| AST-047 | Marketing | Key art and store images | OpenAI/Meshy art and authentic captured gameplay; compose to store specifications | No misleading gameplay claims, branding, rights, store dimensions |
| AST-083 | Marketing | Gameplay capture set | Capture real final candidate footage and screenshots; compose authorized generated art separately | No misleading rendering, correct build, aspect ratio, branding rights |
