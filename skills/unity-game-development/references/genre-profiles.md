# Genre profiles

Select all applicable profiles. Define specific numeric thresholds from target player and platform before implementation; no universal physics constants or difficulty targets. For each row choose matching algorithms from the index, then run real gameplay plus independent fixture tests.

| Genre | Core production focus | Mandatory representative validation |
|---|---|---|
| FPS/TPS | capsule motor, aiming, camera, virtual hits, enemy perception, feedback | movement gym, aim response, occlusion, reload/state timing, all critical encounters, readable cues |
| Racing | WheelCollider or justified arcade motor, pure pursuit, track spline, lap rules | acceleration/braking/slalom, grip surfaces, rollover recovery, full race/checkpoints, AI finish and camera/audio sync |
| Platformer | measured jump motor, coyote/buffer, reachable graph, camera | all mandatory jumps from real input, edge cases, moving platforms, respawn, no softlock |
| RPG/action RPG | state graph, combat windows, inventory/economy, dialogue, progression | quest dependencies, all required paths, item conservation, save/load, reward once, balance by build |
| RTS | selection, flow fields, A*, influence, economy, state-aware AI | large groups, blocked paths, resource consistency, win/loss, scale benchmark |
| Survival/crafting | resource sinks, crafting, procedural map, persistence | reachable resources, survival loop, safe spawn, crafting atomicity, long-run simulation |
| Horror | spatial audio, atmosphere, wayfinding, encounter pacing | visibility/readability, controlled tension, actual human experience, accessibility and motion options |
| Puzzle | state-space solver, constraints, authored progression | exact known answers, unsolvable rejected, alternative valid solutions, undo/reset, hint accuracy |
| Roguelike | seeded generation, state search, weighted loot, diversity | fixed and held-out seeds, solvability, bounded generation, death/restart, economy and difficulty tails |
| Open world | chunk streaming, terrain LOD, navigation and quest graphs | travel routes, streaming seams, fast travel, long-run memory, save/load, dynamic obstacles |
| Simulation | fixed step, constraints, domain model, feedback | analytic/reference cases, invariants, stability, calibration, target scale |
| Fighting | tick-based input, state/animation, hitbox, combos, rollback if online | frame windows, priority/interrupt, simultaneous hit, combo boundaries, latency and replay |
| Sports | team AI, scoring, rules, physical ball/object | legal/illegal scoring, restarts, team strategies, edge collisions and timing |
| Tower defense | flow fields, waves, economy and range targeting | all legal wave routes, blocked placement, resource conservation, representative strategies |
| Strategy/turn-based | state machine, legal moves, minimax/MCTS/utility | exact rules, turn/undo, no illegal actions, AI budget, win/loss/draw |
| Rhythm | audio clock, input timestamp, beat mapping | timing windows, device latency calibration, drift, pause and resync |
| Narrative/visual novel | dialogue graphs, flags, localization, saves | required branches/endings, choice persistence, skip/rewind, text fit |
| Multiplayer | authority, replication, session lifecycle | independent clients, loss/jitter, reconnect, invalid commands, ownership, load and fairness |
| VR/AR | real device tracking, interaction, comfort, frame pacing | physical device test, locomotion comfort, boundaries, input and target frame budget |
| Mobile casual | touch UX, session loop, lifecycle, energy/memory | safe areas, touch gestures, suspend/resume, interruptions, physical device performance |
| Endless/arcade | stable loop, escalation, scoring, resets | bounded representative cycles and long soak; no claim of completing infinite content |
