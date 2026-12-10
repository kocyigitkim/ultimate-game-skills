<p align="center">
  <img src="docs/assets/ultimate-game-skills-banner.svg" width="940" alt="Ultimate Game Skills by Hellfury Games. Unity development workflows for AI coding agents.">
</p>

# Ultimate Game Skills

**Build a Unity feature, play it, and see what passed.** Give your coding agent a Unity project and a task. This skill guides it through implementation in C#, checks in the Editor or Player, and a handoff that shows what actually ran.

[![Unity only](https://img.shields.io/badge/engine-Unity-1e293b)](skills/unity-game-development/SKILL.md)
[![Alpha 2.0.0](https://img.shields.io/badge/version-2.0.0--alpha.2-475569)](skills/unity-game-development/CHANGELOG.md)
[![Static validation](https://img.shields.io/badge/validation-static%20only-46642b)](skills/unity-game-development/evals/validation-report.json)

[Quick start](#quick-start) · [Example requests](#example-requests) · [Workflow](#workflow) · [Catalog](#catalog) · [Release status](#release-status)

## Quick start

From your Unity project's root, where `Assets/` and `ProjectSettings/` live:

```bash
npx skills add kocyigitkim/ultimate-game-skills --skill unity-game-development
```

Choose your agent when prompted. Start a session from the same project and try:

```text
Use the unity-game-development skill. Build a one-lap arcade time trial
in a new Unity scene, with one car and a track made from primitives.
A lap counts only if checkpoints are crossed in order. Verify that
skipping a checkpoint does not count and that reset clears the lap state.
Use normal player controls and report which checks actually ran.
```

Use a licensed Unity Editor with the project’s version and target modules. The agent needs shell and project file access. To check visuals, it needs access to a graphical Unity session. No Unity package is installed by the skill.

<details>
<summary>Manual installation and invocation</summary>

Copy the full [`unity-game-development`](skills/unity-game-development/README.md) folder from the repository, including `SKILL.md`, `references/`, and `assets/`.

| Agent | Project location | Start a task |
| --- | --- | --- |
| [Codex](https://developers.openai.com/api/reference/cli) | `.agents/skills/unity-game-development/` | Ask it to use `unity-game-development`. |
| [Claude Code](https://code.claude.com/docs/en/skills) | `.claude/skills/unity-game-development/` | Run `/unity-game-development` followed by the task. |

If the skill is not listed, check that `SKILL.md` sits directly inside the named folder and reopen the agent from the project root. The [skills CLI](https://github.com/vercel-labs/skills) is only needed for the command above.

</details>

## Example requests

| Ask your agent to… | What you should get back |
| --- | --- |
| Build one timed lap with a single car. | A playable scene and results for lap completion, skipped checkpoints, and reset. |
| Fix double-jump in an existing platformer. | Reproduction steps, a scoped C# fix, and checks for allowed and extra jumps. |
| Find out why entering a scene causes frame spikes. | A measured baseline and, if a fix is in scope, a repeat of the same benchmark. |
| Play the tutorial and report where progression breaks. Do not edit it. | Reproduction steps and observations tied to normal player inputs. |

These are example tasks, not bundled demos or benchmark results.

## Workflow

**Inspect → set acceptance criteria → implement → playtest → hand off.**

The agent keeps the project’s Unity version, conventions, and asset IDs. It chooses the smallest workflow that fits the request. For a new game, the [genre playbook](skills/unity-game-development/references/genre-playbooks/index.md) helps define a playable first slice; for a fix, the agent starts with a reproduction and tests the affected behavior.

When a check fails, the agent can fix and rerun it within scope. When a check cannot run, it reports the blocker. Project-local [`.agdl/` checkpoints](skills/unity-game-development/references/state-evidence.md) keep results, evidence paths, and unfinished work available for the next session.

## Catalog

| Open | Use it for |
| --- | --- |
| [Skill entry point](skills/unity-game-development/SKILL.md) · [Production workflow](skills/unity-game-development/references/master-workflow.md) | Start here for execution rules and the 60-task production sequence. |
| [Genre playbooks](skills/unity-game-development/references/genre-playbooks/index.md) · [Racing example](skills/unity-game-development/references/genre-playbooks/racing.md) | Scope prototypes across 26 genre families and 140 subgenre routes. |
| [Unity API selection](skills/unity-game-development/references/unity-api-selection.md) · [Algorithm index](skills/unity-game-development/references/algorithm-index.md) | Choose Unity APIs and evaluate 590 reference algorithms and methods. |
| [Asset production](skills/unity-game-development/references/asset-production-deepening.md) · [C# examples](skills/unity-game-development/examples/unity-reference/README.md) | Plan asset batches, check rights and imports, and inspect uncompiled reference code. |

Asset generation is optional. If the task needs it, the skill can use authorized OpenAI image generation or Meshy for raster art, and Meshy for generated 3D assets. It checks reuse before requesting generation.

## Release status

**`v2.0.0-alpha.2` is a documentation release.** The [validation report](skills/unity-game-development/evals/validation-report.json) records 46 passing static checks. It does not report Unity runtime results.

| Verification | Status |
| --- | --- |
| Package structure, links, catalogs, and reference files | Static checks passed |
| C# compilation and live Unity execution | Not run |
| Provider calls, agent evaluations, benchmarks, and human playtests | Not run |

[Changelog](skills/unity-game-development/CHANGELOG.md) · [Package guide](skills/unity-game-development/README.md)
