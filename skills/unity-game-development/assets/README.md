# Templates

Copy only applicable files into project-local `.agdl/` and populate them from observed results. Empty values and initial statuses are not successful evidence. `project-state.json`, `requirements.json`, `asset-manifest.json`, `test-plan.json`, `release-report.json`, `quality-policy.json`, `algorithm-decision.json`, `experience-report.json`, `defects.json`, `experiments.json` are examples of record formats, not rigid schemas. `game-design.md` provides a compact design brief. `algorithm-catalog.json` is the searchable built-in reference catalog (do not overwrite with project results). Use `../references/state-evidence.md` for identity and invalidation rules.

Additional v1.1 templates: `asset-bom.json`, `asset-candidates.json`, `generation-ledger.json`, `work-queue.json`, `game-intake.json`. Fill with measured or sourced data; unknown values remain null or NOT_RUN.


V2 reference catalogs: `master-workflow.json`, `subgenres.json`, `mechanic-recipes.json`, `asset-recipes.json`, `platform-profiles.json`, `design-patterns.json`. Use `composed-game-profile.json` as a project-local initial record. Do not mark reference templates as evidence.

Alpha.2: `subgenre-playbooks.json` maps every subgenre to a family production playbook, candidate mechanic/asset IDs, algorithm domains and acceptance. IDs refer to catalog records, not proof of implementation.
