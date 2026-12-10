<p align="center">
  <img src="docs/assets/readme-cover.jpg" width="940" alt="A graphite and limestone game-design model with a race track, jumping platforms, sliding puzzle, tactical hexes, and an RPG gateway.">
</p>

# Ultimate Game Skills

**Give your coding agent a Unity task. Get back the change and a report of what ran.**

Ultimate Game Skills is an Agent Skill from **Hellfury Games** for building, fixing, and playtesting games in **Unity and C#**. It tells the agent to inspect the project first, define what must pass, and verify the result in the Editor or Player when those tools are available.

**Unity only · `v2.0.0-alpha.2` · [Static validation only](#release-status)**

[Quick start](#quick-start) · [Example requests](#example-requests) · [Workflow](#workflow) · [Catalog](#catalog) · [Release status](#release-status)

## Quick start

From the Unity project root, the folder with `Assets/` and `ProjectSettings/`:

```bash
npx skills add kocyigitkim/ultimate-game-skills --skill unity-game-development
```

Select your agent when prompted, then open a session in the same project. To run Unity checks, the agent needs project file and shell access, a licensed Unity Editor that matches the project version, and the required target modules. Visual checks also need access to a graphical Unity session. The skill installs into the agent, not into Unity’s Package Manager.

<details>
<summary>Install manually or check where the skill lives</summary>

Copy the entire [`unity-game-development` folder](skills/unity-game-development/README.md) into the directory for your agent. Keep its references and templates alongside `SKILL.md`.

| Agent | Project skill directory | Invocation |
| --- | --- | --- |
| [Codex](https://developers.openai.com/api/reference/cli) | `.agents/skills/unity-game-development/` | Ask it to use `unity-game-development`. |
| [Claude Code](https://code.claude.com/docs/en/skills) | `.claude/skills/unity-game-development/` | Type `/unity-game-development` followed by the task. |

If it does not appear, check that `SKILL.md` is directly inside that folder and reopen the agent from the project root. The [skills CLI](https://github.com/vercel-labs/skills) is only needed for the command above.

</details>

### Try a one-lap prototype

![Top-down illustration of a coastal circuit with one car, two checkpoint bands, and a finish line.](docs/assets/readme-quick-start.jpg)

```text
Use the unity-game-development skill. Build a one-lap arcade time trial
in a new Unity scene. Use one car, primitive track geometry, ordered
checkpoints, and a reset control.

Count the lap only when all checkpoints are crossed in order.
Skipping a checkpoint must not count. Reset must clear lap progress.
Use normal player controls. Report what ran and where to find the evidence.
```

This prompt is a starting point, not a bundled demo. The artwork throughout this README illustrates the examples; it is not Unity capture or test evidence.

## Example requests

| Goal | Ask for | Expect back |
| --- | --- | --- |
| **Build** | “Prototype a seeded puzzle with reset and a reachable solution.” | A playable scene, the test seed, and recorded win and reset checks. |
| **Fix** | “A third jump is possible after walking off a ledge. Reproduce and fix it.” | A targeted change and regression checks for both allowed and extra jumps. |
| **Optimize** | “Find what causes frame spikes when entering this scene.” | A baseline and, if a fix is in scope, the same benchmark after the change. |
| **Audit** | “Play the tutorial through normal controls. Report progression blockers without editing the project.” | Findings, reproduction steps, and the conditions under which they were observed. |

## Workflow

![A cobalt blueprint evolves from a wireframe sketch into a moving platform and a highlighted landing target.](docs/assets/readme-workflow.jpg)

1. **Inspect.** Read the project’s Unity version, packages, scenes, and existing tests. Preserve unrelated work and asset IDs.
2. **Set acceptance criteria.** Decide what the player must be able to do and what must not happen. Choose the smallest relevant playbook.
3. **Build and verify.** Implement a playable increment, compile, and run applicable checks. If a check fails, fix and rerun the affected work. If it cannot run, report the blocker.
4. **Hand off.** Separate passed, failed, blocked, and not-run checks. Link the changed files and available evidence. [Project-local checkpoints](skills/unity-game-development/references/state-evidence.md) in `.agdl/` help the next session resume from the actual project state.

See the [production sequence](skills/unity-game-development/references/master-workflow.md) for task order and [quality gates](skills/unity-game-development/references/quality-gates.md) for what must pass before work is called ready.

## Catalog

![A purple pixel-art atlas connects a terraced farm, rhythm platforms, and a tactical terrain grid.](docs/assets/readme-catalog.jpg)

The alpha contains **26 genre playbooks**, **140 subgenre routes**, and **590 reference algorithms and methods**. The agent uses only the references that apply to the task.

| Find | Start here |
| --- | --- |
| Agent rules and execution scope | [Skill entry point](skills/unity-game-development/SKILL.md) · [Package guide](skills/unity-game-development/README.md) |
| A first playable slice | [Genre playbooks](skills/unity-game-development/references/genre-playbooks/index.md) · [Racing playbook](skills/unity-game-development/references/genre-playbooks/racing.md) |
| Unity APIs and implementation trade-offs | [Unity API guide](skills/unity-game-development/references/unity-api-selection.md) · [Algorithm index](skills/unity-game-development/references/algorithm-index.md) |
| Art and reference code | [Asset production](skills/unity-game-development/references/asset-production-deepening.md) · [C# examples](skills/unity-game-development/examples/unity-reference/README.md) |

Asset generation is optional. The workflow checks for reusable assets first. If the task needs new assets, it can use authorized OpenAI image generation or Meshy for raster art, and Meshy for generated 3D models.

## Release status

**`v2.0.0-alpha.2` is a documentation release.** The [validation report](skills/unity-game-development/evals/validation-report.json) records **46 passing static checks**. It does not establish that the reference code compiles or that any example runs in Unity.

| Check | Status |
| --- | --- |
| Package structure, links, catalogs, and reference file presence | Passed static checks |
| C# compilation and live Unity execution | Not run |
| Provider calls, agent evaluations, benchmarks, and human playtests | Not run |

[Changelog](skills/unity-game-development/CHANGELOG.md) · [Evaluation plan](skills/unity-game-development/evals/README.md) · [Report an issue](https://github.com/kocyigitkim/ultimate-game-skills/issues)

When reporting an issue, include the Unity and agent versions, the prompt, what you expected, and what actually happened. Remove credentials and private project data from any logs.
