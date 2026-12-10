# Stage contracts

Read [autonomy](autonomy.md). Use this table as the ordered dependency graph. A stage may be revisited. Asset planning begins during design; prototypes can use explicitly labelled placeholders. Full asset production follows prototype feasibility and golden asset validation. Each stage has an exit oracle. For partial tasks run only the relevant stages plus their prerequisite checks. Record `NOT_APPLICABLE` with reason for unused stages.

| Stage | Execute | Output / exit oracle |
|---|---|---|
| 00 Preflight | Inventory tools, project, rights, budgets, target; check Unity license and version | Actual capability manifest; no mandatory unknown tool assumed |
| 01 Research | Research games, reviews, market gaps, technology, sources and rights | Evidence-linked opportunity/constraint report; dated facts vs hypotheses |
| 02 Concept lab | Generate distinct ideas, score feasibility and experience, choose candidate or compare prototypes | Concept brief with differentiator, scope, cost assumptions, rejected alternatives |
| 03 Design | Define pillars, loops, rules, objectives, input, progression, loss/recovery, UX, genre, experience hypothesis | Traceable requirements; no contradictory core rules or missing terminal states |
| 04 Technical planning | Select Unity version, packages, render pipeline, platform, algorithm choices, data ownership, budgets and tests | ADRs and risk spikes; version compatibility verified |
| 05 Project setup | Create/reconcile project, source control, scenes, input, test assemblies, diagnostics, deterministic seed handling | Baseline compilation and startup smoke; existing user files preserved |
| 06 Prototype | Build smallest playable core loop and metrics gym; tune game feel | Real player-interface run; core win/loss/retry states reached; known risks recorded |
| 07 Prototype evaluation | Compare variants, inspect controls, collect telemetry; recruit human test if available | Prototype evidence and provisional fun assessment; reject/iterate weak loop |
| 08 Asset planning | Define art DNA and complete asset BOM, formats, triangle/texture/animation budgets, rights; follow [asset discovery](asset-discovery.md) | Required assets linked to features; missing assets tracked |
| 09 Asset acquisition | Reuse/search/produce via [asset generation](asset-generation.md); validate a golden asset per key category before batches; apply [asset acceptance](asset-acceptance.md) | Verified provenance, cost, source, import and visual/functional evidence |
| 10 Level blockout | Metrics gym, flow graph, whitebox, traversal and encounter tests | Level metrics, player route videos, lock/key state tests, safe spawn proof |
| 11 Vertical slice | Integrate representative final visuals, gameplay, sound, HUD, persistence as needed | Polished representative slice passes all applicable quality dimensions; no full production without this for Indie+ |
| 12 Production | Build increments, assets, levels, narrative, UI, audio, VFX, progression; integrate continuously | Mandatory requirements implemented, content catalog complete, no final placeholders |
| 13 Alpha | Connect all systems and start-to-end flows; audit references and dependencies | Full required flow playable; saves and transitions verified |
| 14 QA | EditMode/PlayMode/build tests, black-box playthrough, state-aware exploration, replay, mutation where applicable | Test matrix, coverage, bug reports and reproducible evidence |
| 15 Balance/experience | Experiment on parameters, run fixed and held-out scenarios, assess readability, pacing and user experience | Measured balance and experience results with uncertainties; human results separate |
| 16 Polish | Visual camera sweeps, animation, audio mix, controls, accessibility and optimization | Before/after captures and benchmark on same workload; no regressions |
| 17 Beta | Full regression, device compatibility, stress/soak, edge conditions and independent audit | No release-blocking defects; known limitations with approval if required |
| 18 Candidate | Create exact non-development build, clean install/run, validate data paths and compliance | Build checksum, settings, logs, packaged smoke results |
| 19 Delivery | Collect source, assets, licenses, reproducible commands, candidate and evidence; report separately technical/experience/platform status | Requested deliverables exist; verified gate status; no unsupported certification |
| 20 Post-release | Only if requested: monitor authorized telemetry, regressions, crash reports and patches | Version-specific evidence and change impact; no autonomous publication |

## Work item loop

Use requirement -> algorithm decision -> fixture/oracle -> implementation -> compile -> run -> observe -> compare -> repair -> independent review -> checkpoint. Evidence must refer to exact commit/build/settings and target environment. Re-run tests after changed code, scene, packages, assets, data, test or platform. Generate only the records needed for the selected profile. A gate with incomplete evidence stays BLOCKED or NOT_RUN.
