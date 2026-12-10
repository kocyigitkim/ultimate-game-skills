# Unity Game Development Master Skill

Version: 2.0.0-alpha.2. A documentation-based, evidence-driven autonomous game studio Skill for Unity and C#. Use OpenAI Image Generation or Meshy for new raster assets; Meshy for generated 3D models. The agent finds and verifies eligible assets before unnecessary generation, and asks the user only essential game information; permissions and spending restrictions still apply.

## Install

Copy the entire `unity-game-development` directory into the Skills directory supported by your agent (e.g. `~/.claude/skills/` or `~/.agents/skills/` when supported). Verify discovery and activation in the installed agent; a Skill is not a persistent service. Request `Use the unity-game-development skill. Build ...` and grant only the tools/permissions needed. Unity Editor with a valid license, target modules, graphical runtime, shell/filesystem and authorized generation tools are required for applicable execution. Preserve the existing Unity project and never commit secrets.

## Read first

- [SKILL.md](SKILL.md) — activation and mandatory execution policy.
- [Master workflow](references/master-workflow.md) — 21 phases, 60 ordered tasks and gates.
- [Genre playbooks](references/genre-playbooks/index.md) — 26 family-specific sequences and 140 subgenre routes.
- [Algorithm index](references/algorithm-index.md), [mechanic recipes](references/mechanic-recipes.md), [asset recipes](references/asset-recipes.md) — searchable references and candidate tests.
- [Unity API selection](references/unity-api-selection.md), [original C# candidates](examples/unity-reference/README.md) — implementation and test fixtures, NOT_COMPILED.
- [Asset production](references/asset-production-deepening.md) — batch planning, rights, provider reconciliation, import and validation.
- [Completion plan](references/v2-completion-plan.md) and [evaluation suite](evals/README.md).

## Catalog inventory

- algorithms: 590
- algorithmDomains: 41
- sourceGroups: 72
- subgenres: 140
- genreFamilies: 26
- mechanics: 167
- assetRecipes: 83
- platforms: 14
- designPatterns: 30
- phases: 21
- tasks: 60
- evals: 96
- benchmarks: 32
- csharpReferenceCandidates: 13

## Evidence status

Documentation and static checks only. C# examples, Unity runtime, provider calls, agent behavior, human playtests and benchmark games are **NOT_RUN**. Algorithms are reference candidates, not production implementations. Candidate profile mappings are filtered against real project scope. Do not interpret catalog size as universal correctness. Review the generated `evals/validation-report.json` for exact static results. Version remains alpha; publication is not release certification.
