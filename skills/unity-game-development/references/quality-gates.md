# Quality gates and completion policy

Configure thresholds before work based on genre, target, scope and risk; record source and approval. Do not use generic numeric thresholds as universal standards. Require observable evidence for each gate. `PASS` requires all mandatory applicable checks; `FAIL` for violated criteria; `BLOCKED` for missing prerequisites; `NOT_RUN` for not attempted; `NOT_APPLICABLE` with rationale only. No aggregate score overrides hard gates.

| Gate | Hard requirement |
|---|---|
| G00 Environment | Valid installed Unity, project integrity and relevant tool capabilities |
| G01 Concept/design | Clear scope, goals, win/loss or loop, traceable requirements, design and experience hypothesis |
| G02 Technical | Compatible architecture, critical technical spikes verified, performance budgets and tests |
| G03 Prototype | Real input completes representative core loop; movement/interaction metrics validated |
| G04 Experience candidate | Actual prototype observations support intended experience; human evidence status explicit |
| G05 Assets | All required assets accounted for, golden assets passed, rights and import/functional validation |
| G06 Level/slice | Mandatory traversal and state reachability, visual representative quality, playable slice |
| G07 Feature/content | All mandatory requirements implemented, no hidden placeholders or missing content |
| G08 QA | Required tests run and pass; regressions/coverage audited; no critical or unapproved major defects |
| G09 Performance | Actual target Player meets declared frame/memory/load budgets; no unaccepted regression |
| G10 Experience | Human target-player study supports declared experience criteria, otherwise BLOCKED (not needed for purely technical tasks) |
| G11 Security/rights | Verified licenses, permissions, no secrets, scoped security and accessibility checks |
| G12 Candidate | Exact packaged artifact built and tested in clean target environment; hash and config recorded |
| G13 Delivery | Deliverables, build instructions, source/rights/evidence and limitations complete |

For technical readiness require all relevant gates except human experience and final store approval. For full release-ready claim require all applicable gates including human experience for the promised experience-validated game and actual platform-specific checks. If user requests a technically ready build without human data, deliver it labeled `TECHNICALLY_READY` or `RELEASE_CANDIDATE`, not `RELEASE_READY`. Store approval and publication are separate and require external platform process/authorization. For offline/blocked tools, continue unrelated stages and report exact missing capabilities.
