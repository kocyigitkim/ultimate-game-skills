# Unity API selection and integration contracts

Apply this guide after capability preflight. Use the installed Editor documentation for the exact version; resolve package compatibility from the package registry and project manifest. Do not install optional packages just because the table names them. Confirm their licenses and existing project conventions. Use the [source registry](sources.md) and the [original C# candidates](../examples/unity-reference/README.md).

| Task | First choice / alternatives | Integration contract and verification |
|---|---|---|
| Frame lifecycle | `Update`, `FixedUpdate`, `LateUpdate` | Read/queue player inputs according to configured update mode; apply Rigidbody physics on fixed ticks; move camera after target. Compare at different frame/fixed tick rates. |
| Input | Input System action maps and bindings; existing legacy input only if project requires it | Use semantic actions; device ownership, rebinding, focus loss, pause and disconnect. Test simulated action events and real device. |
| 3D character | `CharacterController.Move` for controlled capsule; Rigidbody for force-based motion; Entities character package only when justified | Explicit gravity, slope/step settings, grounded state after move, collision layers, camera. Never mix competing position writers. Run locomotion gym. |
| 2D character | `Rigidbody2D`, Collider2D, Physics2D queries | Fixed-tick movement; preserve axes; grounded cast; collision with moving platform, thin geometry, slopes. |
| Dynamic physics | Rigidbody, Collider, joints; Physics2D equivalents | Explicit mass, scale, layers, trigger rules, interpolation and CCD according to need. Verify collision, stability, tunneling and recovery. |
| Queries | Raycast, SphereCast, CapsuleCast, overlap | Specify mask, trigger policy, origin, distance and initial-overlap handling. Avoid self hit; detect full nonalloc buffer. |
| Navigation | AI Navigation/NavMeshSurface, NavMeshAgent; custom grid/graph for discrete movement | Bake/refresh only required surfaces, agent radius and obstacle policy; verify complete path and arrival; handle partial path and unreachable target. |
| Animation | Animator, blend trees, Avatar, Animation Rigging where needed | One motion authority, validate rig and contacts, transition conditions and interruption; actual clips not just state names. |
| Camera | Cinemachine if compatible, custom camera for simple game | Follow/aim, damping, obstruction, cut/recenter, comfort options; inspect rendered frames in real scene. |
| World | SceneManager additive loading; Terrain/Tilemap; Addressables if asset lifetime demands it | Declare ownership, load/unload completion, stable IDs, cross-boundary dependencies and cancellation; test repeated traversal and memory. |
| Splines | Unity Splines or project-local curve data | Keep parameter vs distance distinct; rebuild cached arc length after changes; verify endpoints, spacing and closed-loop seam. |
| Rendering | URP for broad targets, HDRP only justified high-end requirements, 2D Renderer for suitable 2D | Verify pipeline compatibility before import, shader variant and target graphics API; compare frame timings and actual screenshots. |
| VFX | ParticleSystem, TrailRenderer; VFX Graph when justified | Bound live particles, pool lifecycle, render and gameplay timing; no effect hides required cues. |
| Audio | AudioSource, AudioMixer, AudioSettings.dspTime/PlayScheduled | Schedule rhythm/music on DSP clock; validate loop seams, clipping, pause, calibration, device change and real audio. |
| UI | uGUI or UI Toolkit according to project and runtime support | Native controls for text/layout, safe area, focus, device-specific glyphs, localization; verify screenshots and interactions. |
| Data | ScriptableObject for authored configuration, pure C# state for runtime | Do not mutate shared authored definitions as save state. Stable IDs, bounded data, schema migrations and invalid-data fixtures. |
| Saves | Application.persistentDataPath and versioned serialization | Atomic replacement where supported; previous backup; recovery on partial write; no secrets in plain settings. Test actual filesystem. |
| Online | Netcode for GameObjects or Entities based on measured model; dedicated server if warranted | One authority per state, explicit replication ownership and hidden state, reconnect and late join. Test at least two distinct clients and adverse network. |
| XR | OpenXR/XR Interaction Toolkit, AR Foundation on supported devices | Device capability, tracked origin, locomotion comfort, anchor lifecycle, real device evidence. |
| Editor import | AssetDatabase, AssetPostprocessor, ModelImporter, TextureImporter, AudioImporter | Scope to project-owned paths; deterministic import; preserve GUID; do not reimport recursively. Check repeated import hash/settings. |
| Prefabs | PrefabUtility, SerializedObject/SerializedProperty, Undo for interactive operations | Work on correct asset/instance, preserve references and local IDs; save and reload; check missing scripts/required fields. |
| Scenes | EditorSceneManager, SerializedObject, scene dependencies | Preserve dirty scenes and user changes; use scratch scenes for tests; save/reopen and validate exact build scene list. |
| Tests | Unity Test Framework EditMode and PlayMode; InputTestFixture for input; graphics and performance tests when available | Capture XML/logs, reject zero test count and skipped mandatory tests; require runtime screenshots for visual checks. |
| Profiling | Profiler, FrameTimingManager, Memory Profiler, Profile Analyzer, Frame Debugger | Baseline and after on same candidate, scene and hardware; real Player timing; report variance and platform limits. |
| Build | BuildPipeline.BuildPlayer and BuildReport, command-line batch mode | Verify modules and license, scene/target/options; fail on unsuccessful result, collect logs and artifact SHA; smoke test exact build. |

## Ordered Editor and test execution

1. Inspect `ProjectSettings/ProjectVersion.txt`, `Packages/manifest.json`, package lock, editor version and available modules. Record graphics availability, license and actual command paths without secrets.
2. Read the exact installed API documentation and compile a minimal adapter in an isolated project or branch if risk is high.
3. Capture baseline scene/prefab state and GUIDs. Use Editor APIs for serialized data. Do not overwrite scenes from outside the Editor while they are being edited.
4. Implement only the required functionality; attach components and assign serialized fields in scene/prefab. Save/reopen and inspect missing references.
5. Run EditMode and PlayMode suites with the project's Unity Test Framework. Example shell commands below are candidates; verify CLI switches for the installed version and package. Do not run two Editor instances against the same project. Test runner exit and timeout behavior vary by version; parse XML and logs in addition to process status.

```bash
"$UNITY_EDITOR" -batchmode -projectPath "$PROJECT" -runTests -testPlatform EditMode -testResults "$EVIDENCE/editmode.xml" -logFile "$EVIDENCE/editmode.log"
"$UNITY_EDITOR" -batchmode -projectPath "$PROJECT" -runTests -testPlatform PlayMode -testResults "$EVIDENCE/playmode.xml" -logFile "$EVIDENCE/playmode.log"
```

6. For visual QA use a graphical runtime (do not use `-nographics` to claim rendered visuals). Verify frame progression, simulate normal inputs, capture sequence and state. Test built player independently; a headless server cannot prove client visuals.
7. Build from a pinned scene/target config; collect `BuildReport`, output hashes and exact toolchain. Open the packaged game from a clean environment and complete applicable user scenarios.
8. Record evidence, failing cases, environment limits and test counts. A compile does not pass a gameplay gate; a PlayMode test does not pass human experience validation.

Sources: [Unity CharacterController sample](https://github.com/Unity-Technologies/CharacterControllerSamples/blob/master/_Documentation/Samples/basic.md), [PrefabUtility](https://docs.unity3d.com/ScriptReference/PrefabUtility.SaveAsPrefabAsset.html), [AudioSettings.dspTime](https://docs.unity3d.com/ScriptReference/AudioSettings-dspTime.html), [AudioSource.PlayScheduled](https://docs.unity3d.com/ScriptReference/AudioSource.PlayScheduled.html), [Unity command line](https://docs.unity3d.com/Manual/CommandLineArguments.html), and S03/S05/S07/S09/S16/S24/S28/S29/S57/S61/S62. Verify exact versions rather than assume all links apply.
