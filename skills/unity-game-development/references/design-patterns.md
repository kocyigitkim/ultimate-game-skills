# Game design patterns

Use only patterns that support the game vision. Treat design hypotheses as hypotheses, not proven fun. Verify through actual gameplay and target-human research where available. Do not add manipulative monetization or unnecessary mechanics to satisfy a checklist. For programming patterns use the simplest component or function, and consult [Game Programming Patterns](https://gameprogrammingpatterns.com/) as a discovery reference; do not assume every pattern is required.

| ID | Pattern | Purpose | Verification |
|---|---|---|---|
| PAT-001 | Risk and reward | Meaningful stakes and reward | Compare safe/risky options; ensure risk is telegraphed and choices are viable |
| PAT-002 | Push your luck | Decide whether to continue or secure reward | Check stopping and continuing are both meaningful under representative states |
| PAT-003 | Meaningful choice | Different consequences, not cosmetic alternatives | Map choices to reachable outcomes; test tradeoffs with players |
| PAT-004 | Counterplay | Opponent strategies have understandable counters | Test dominant strategy and availability/readability of counters |
| PAT-005 | Mastery curve | Skill improvement changes outcome | Compare novice and experienced behavior, avoid artificial gates |
| PAT-006 | Progression | Unlock capabilities or content through achievement | Test pacing, prerequisite reachability and rewards once |
| PAT-007 | Exploration reward | Discover paths, secrets, story or resources | Map optional discovery routes and observe human curiosity |
| PAT-008 | Resource scarcity | Constrain planning with limited resources | Simulate resource supply and recovery; no mandatory unreachable state |
| PAT-009 | Synergy | Abilities or items interact constructively | Test combinations, bounded stacking and dominant exploits |
| PAT-010 | Specialization | Distinct builds favor different strategies | Check viability and meaningful tradeoffs for target difficulty |
| PAT-011 | Combo | Chain actions for timing and reward | Check legal transitions, timing and feedback |
| PAT-012 | Asymmetry | Distinct roles, information or capabilities | Test each side's objectives, agency and fairness |
| PAT-013 | Dynamic difficulty | Adjust challenge to observed behavior when appropriate | Bound changes, test stability, offer appropriate player controls |
| PAT-014 | Pacing beats | Alternate intensity and recovery | Map tension over time; confirm actual player perception |
| PAT-015 | Foreshadowing | Prepare player for upcoming danger or narrative | Test readability and comprehension before reveal |
| PAT-016 | Environmental storytelling | Communicate through world details | Test clue visibility and narrative consistency |
| PAT-017 | Emergent play | System interactions create unscripted solutions | Test invariant violations and unintended softlocks |
| PAT-018 | Optional objectives | Give alternate activities beyond required path | Test independence and avoid making optional requirements mandatory |
| PAT-019 | Checkpoint safety | Preserve progress without trivializing challenge | Test save/recovery, spawn safety and retry time |
| PAT-020 | Feedback clarity | Make action and consequence legible | Measure timing and accessibility of visual/audio/haptic cues |
| PAT-021 | Agency | Let player pursue meaningful plans | Test alternative valid routes and decision consequences |
| PAT-022 | Collection | Collect distinct meaningful objects | Test completion, duplicates, discoverability and retention separately |
| PAT-023 | Social cooperation | Roles encourage coordinated actions | Test communication, role loss, solo/coop constraints |
| PAT-024 | Competitive fairness | Rules and information are consistent | Test spawn, equipment, network and scoring symmetry where intended |
| PAT-025 | Replay variation | Different sessions expose new decisions | Measure diversity, validity and holdout scenarios |
| PAT-026 | Hidden information | Keep unknowns meaningful without leakage | Test UI/network information boundaries and fair revelation |
| PAT-027 | Tutorial through play | Teach by simple actions and feedback | Observe first-time players; detect confusion and skipped instructions |
| PAT-028 | Resource sinks | Remove excess resources through meaningful costs | Simulate long-run accumulation and avoid forced grind |
| PAT-029 | Recovery loop | Provide clear re-entry after failure | Test reset, retry, checkpoint and state restoration |
| PAT-030 | Rubber banding | Adjust competitive pressure where justified | Test transparency, player skill impact and perceived fairness |
