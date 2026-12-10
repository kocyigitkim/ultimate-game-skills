# Original C# reference candidates (NOT_COMPILED)

Copy only the needed implementation into a scratch Unity project using a supported version and the Unity Test Framework. These examples are deliberately small, not production-complete prefabs. They are not installed automatically by the Skill. Use the existing project assembly layout, or create a runtime assembly and EditMode/PlayMode test assemblies through Unity's Test Runner UI and reference the runtime assembly. Copy `Editor/` into an editor-only assembly. Verify API availability against the installed Unity version. No Unity Editor or C# compiler was available during authoring, so every C# example and NUnit fixture is **NOT_RUN**.

| Reference | Intended use | Candidate checks | Important limit |
|---|---|---|---|
| JumpSpeed | Ballistic movement | Apex equation, invalid gravity | Numerical integration changes actual apex; measure runtime |
| TryTransfer | Economy ledger | Conservation, insufficient, overflow | Not a database transaction; serialize writes, forbid same-account aliases |
| ShortestUnitPath | Finite graph reachability | Path, unreachable, identical endpoints | Unit-weight static edges only; O(V+E) |
| TryTopologicalOrder | Prerequisite graph | DAG and cycle | Intentional state loops are not prerequisite cycles |
| Shuffle | Seeded deck | Repeatability, multiset | RNG version/platform contract must be verified |
| CompactColumn | Match board gravity | Stable order | Caller spawns and resolves cascades separately |
| SlidingPuzzleSolvable | Square sliding puzzle | Odd/even parity | Standard target only; not a solver |
| TimingGrade | Rhythm | Symmetric grade boundaries | Caller handles note identity, DSP mapping, latency |
| ApplyDamage | Health | Saturation and invalid inputs | No armor, team rules or effects |
| NextCheckpoint | Ordered lap | Skip and wrap | Direction, duplicate crossings, race state and time must be validated separately |
| PlanarCharacter | Minimal 3D character motor | Player moves and stops at wall | No coyote time, slope-specific logic, input adapter, camera or moving platform support |
| DspBeatClock | Scheduled audio timing | TimingGrade and device fixture | No pause, device change, clock-domain conversion or latency calibration implementation |
| PrefabAudit | Missing script scan | Deliberately damaged prefab fixture | Not a complete scene, reference or import audit |

Run positive, negative and boundary tests in the target project. Add an actual normal-input playthrough with graphics and captured evidence. Run mutation tests on a temporary branch. Never present these illustrative snippets as tested production systems. See [Unity API selection](../../references/unity-api-selection.md).
