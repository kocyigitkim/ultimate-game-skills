# Subgenre production catalog

Each row defines a starting production recipe. Resolve real rules and scope during design; select algorithms with the [algorithm index](algorithm-index.md), use [mechanic recipes](mechanic-recipes.md), derive the full BOM with [asset recipes](asset-recipes.md), and define actual thresholds and tests before coding. A profile is a reference candidate, not a complete ready-made game. Compose multiple profiles for hybrids.

| ID | Family | Subgenre | Core loop | Algorithm candidates | Initial asset BOM | Required genre-specific verification |
|---|---|---|---|---|---|---|
| GEN-001 | Action | Hack and slash | Move, attack, chain, evade, reward | combo, hitbox, animation cancel, targeting | characters, weapons, arenas, impact VFX | hit windows, combo legality, recovery, encounter clear |
| GEN-002 | Action | Beat em up | Advance, crowd control, defeat waves | lane movement, crowd steering, encounter gates | fighters, street kits, enemies, VFX | all waves clear, knockback, co-op camera |
| GEN-003 | Action | Character action | Learn enemy tells, chain style moves | combo graph, score multiplier, lock-on | hero rigs, enemy rigs, arena | style scoring, cancel rules, boss phase reachability |
| GEN-004 | Action | Soulslike | Explore, commit attacks, recover, improve | stamina, invulnerability windows, checkpoint, boss FSM | world kits, bosses, weapons, armor | telegraphs, stamina boundaries, death recovery |
| GEN-005 | Action | Monster hunting | Track, prepare, hunt, craft | part damage, behavior tree, loot table | creatures, habitats, equipment | part break, phase changes, crafting conservation |
| GEN-006 | Action | Musou | Traverse battlefield, defeat formations | spatial partition, crowd AI, pooled attacks | troops, battlefield, effects | crowd load, objective transitions, targeting |
| GEN-007 | Shooter | FPS | Aim, move, fire, reload, win | raycast/projectile, recoil, hitbox, AI cover | weapon rigs, maps, audio | hit accuracy, reload, aim latency, complete match |
| GEN-008 | Shooter | TPS | Move, aim, use cover, defeat | camera collision, aim alignment, cover graph | characters, weapons, cover kits | occlusion, crosshair alignment, shoulder swap |
| GEN-009 | Shooter | Tactical shooter | Plan, coordinate, execute rounds | sound propagation, navigation, server authority | maps, equipment, footsteps | round state, visibility, fair spawn, latency |
| GEN-010 | Shooter | Arena shooter | Acquire pickups, fight, respawn | spawn scoring, movement, projectile, item timer | arena, weapons, pickup icons | spawn safety, item timing, score rules |
| GEN-011 | Shooter | Boomer shooter | Explore, shoot, collect keys, exit | sector graph, hitscan, enemy FSM | retro sprites/models, modular maps | key reachability, secret routes, ammo budget |
| GEN-012 | Shooter | Extraction shooter | Enter, loot, survive, extract | inventory, extraction state, authority, persistence | map, equipment, loot, UI | extraction atomicity, disconnect, item duplication |
| GEN-013 | Shooter | Battle royale | Land, loot, survive shrinking area | spatial interest, zone scheduling, matchmaking | large map, weapons, characters | last survivor, zone timing, server load |
| GEN-014 | Shooter | Bullet hell | Read pattern, dodge, shoot, survive | object pool, parametric trajectories, collision | bullet sprites, bosses, VFX | pattern solvability, dense projectile load |
| GEN-015 | Shooter | Twin stick | Move and aim independently, clear waves | independent input, wave FSM, steering | top-down sprites/models, arenas | dual input, wave progression, crowd load |
| GEN-016 | Shooter | Rail shooter | Track along route, aim, score | spline movement, spawn timeline, targeting | scenes, targets, camera rail | timeline reachability, missed shots, scoring |
| GEN-017 | Shooter | Looter shooter | Fight, loot, equip, repeat | weighted loot, rarity constraints, stat stacking | guns, gear, inventory UI | drop distribution, inventory, progression |
| GEN-018 | Racing | Arcade racing | Accelerate, steer, boost, finish | slip approximation, spline path, checkpoints | cars, tracks, HUD, engine audio | lap ordering, control feel, recover from crashes |
| GEN-019 | Racing | Simulation racing | Drive, manage grip, brake, race | tire slip, suspension, drivetrain, racing line | separate wheel/body rigs, tracks, gauges | traction curves, braking, shift state, AI lap |
| GEN-020 | Racing | Kart racing | Race, use items, avoid hazards | drift boost, item weighting, AI path | karts, cartoon tracks, pickups | item rules, boost timing, race finish |
| GEN-021 | Racing | Rally | Read route, manage surfaces, finish stages | surface friction, pace note, spline, timing | rally cars, varied terrain, audio | stage timing, surface transitions, recovery |
| GEN-022 | Racing | Drag racing | Launch, shift, finish straight | gear ratios, torque curve, reaction timing | cars, strip, tachometer | launch false start, shift timing, winner |
| GEN-023 | Racing | Drift | Initiate slip, sustain line, score | slip angle, yaw control, score accumulation | cars, smoke, drift circuits | score gating, contact, drift transition |
| GEN-024 | Racing | Open world racing | Explore, trigger events, race, upgrade | streaming, traffic AI, route graph | city road kit, cars, landmarks | seamless route, events, traffic, persistence |
| GEN-025 | Racing | Futuristic racing | Race high-speed routes, boost, evade | spline orientation, collision sweep, AI lookahead | hover vehicles, neon tracks | high-speed tunneling, camera, checkpoint |
| GEN-026 | Platformer | 2D platformer | Jump, traverse, collect, finish | 2D controller, coyote time, reachability | tilesets, sprites, platforms | jump metrics, gaps, respawn, complete levels |
| GEN-027 | Platformer | 3D platformer | Move camera, jump, collect, explore | capsule sweep, camera occlusion, platform attachment | hero, modular worlds, collectibles | moving platforms, camera, ledge reach |
| GEN-028 | Platformer | Precision platformer | Attempt challenge, fail, retry | input buffer, fixed tick, trajectory solver | clear hazard tiles, effects | frame consistency, restart speed, required jump |
| GEN-029 | Platformer | Puzzle platformer | Observe, manipulate, traverse | state graph, physics puzzle, switches | mechanisms, movable props, tiles | solver, reset, no softlock |
| GEN-030 | Platformer | Cinematic platformer | Traverse authored scenes, reveal story | animation state, camera rail, scripted events | scene kit, cinematic characters | event order, skip, checkpoint |
| GEN-031 | Platformer | Metroidvania | Explore, unlock abilities, revisit | ability-gated graph, map, save | biomes, enemies, doors, icons | lock-key reachability, backtracking, map state |
| GEN-032 | RPG | Action RPG | Fight, collect, level, explore | combat stats, loot, quest graph | characters, weapons, worlds, inventory | stat invariants, quest completion, loot |
| GEN-033 | RPG | JRPG | Explore, battle, advance story | turn scheduler, party stats, dialogue graph | party sprites/rigs, UI, locations | turn order, status, endings |
| GEN-034 | RPG | CRPG | Choose dialogue, explore, tactical combat | skill checks, branching graph, pathfinding | portraits, maps, items | branch consistency, party states, quests |
| GEN-035 | RPG | Tactical RPG | Position units, attack, resolve turns | grid, A*, line of sight, action points | units, battle maps, icons | legal moves, initiative, victory |
| GEN-036 | RPG | Dungeon crawler | Explore rooms, combat, upgrade | dungeon graph, loot, encounter budget | dungeon kits, monsters, equipment | seed reachability, resources, return path |
| GEN-037 | RPG | MMORPG | Quest, socialize, trade, raid | replication, persistence, interest management | large world, avatars, UI | server load, transactions, recovery |
| GEN-038 | RPG | Creature collector | Explore, collect, train, battle | capture probability, evolution graph, turn combat | creatures, habitats, icons | capture constraints, evolution, team limits |
| GEN-039 | Strategy | RTS | Gather, build, command, win | flow fields, formation, resource graph | units, structures, maps | unit pathing, build legality, AI strategy |
| GEN-040 | Strategy | Turn based strategy | Plan moves, resolve actions, end turn | grid search, turn FSM, influence map | units, tiles, UI | legal actions, AI completion, end conditions |
| GEN-041 | Strategy | Grand strategy | Manage states, diplomacy, war | graph, influence, agent simulation | maps, flags, dashboards | long simulation, resource conservation |
| GEN-042 | Strategy | 4X | Explore, expand, exploit, compete | procedural map, research DAG, diplomacy | tiles, units, cities, tech icons | map fairness, victory paths, AI turns |
| GEN-043 | Strategy | Auto battler | Buy, position, combine, simulate | shop sampling, combat resolution, matchmaking | units, board, shop UI | synergies, combat deterministic oracle, economy |
| GEN-044 | Strategy | MOBA | Choose hero, farm, team fight, objectives | lanes, minion AI, ability FSM, netcode | heroes, map, spells, HUD | ability timing, objective rules, network fairness |
| GEN-045 | Strategy | Tower defense | Build towers, survive waves | path validation, target priority, wave economy | towers, enemies, tracks, effects | route remains valid, damage, wave completion |
| GEN-046 | Strategy | Wargame | Plan movement, resolve engagements | hex graph, LOS, combat tables | map, unit markers, UI | rules, supply, legal movement |
| GEN-047 | Strategy | Real time tactics | Command squads, capture objectives | formation, influence, cover, behavior tree | squads, arenas, cover | objective logic, formation, pathfinding |
| GEN-048 | Simulation | Life simulator | Manage needs, relationships, time | utility AI, scheduler, relationship graph | avatars, homes, objects | need bounds, schedules, save |
| GEN-049 | Simulation | Vehicle simulator | Operate vehicle realistically | physics, drivetrain, controls, instrumentation | vehicle model, cockpit, environment | measured handling, controls, state recovery |
| GEN-050 | Simulation | Flight simulator | Taxi, take off, navigate, land | lift/drag, quaternion, PID | aircraft parts, cockpit, airports | stall response, landing, controller mapping |
| GEN-051 | Simulation | Train simulator | Drive timetable, signal, stop | rail graph, braking, signal FSM | trains, tracks, stations | signal rules, stop distance, schedule |
| GEN-052 | Simulation | Ship simulator | Navigate, steer, dock | buoyancy, drag, current, PID | ships, water, ports | stability, docking, collision |
| GEN-053 | Simulation | Farming simulator | Plant, grow, harvest, sell | calendar, growth state, weather, economy | crops, farm tools, land | growth, inventory, season transitions |
| GEN-054 | Simulation | Business simulator | Invest, operate, manage revenue | discrete event, demand, accounting | business props, dashboards | ledger, pricing, long-run balance |
| GEN-055 | Simulation | Physics sandbox | Place objects, simulate, experiment | rigidbody, constraints, CCD | physics props, tools | stable constraints, reset, save |
| GEN-056 | Simulation | Construction simulator | Operate equipment, build tasks | IK, hydraulics approximation, task graph | machinery, construction kit | tool interaction, task order, collision |
| GEN-057 | Simulation | Space simulator | Fly, orbit, dock, trade | orbital integration, quaternion, docking | ships, stations, space environment | orbit error, docking, navigation |
| GEN-058 | Simulation | Medical training | Practice defined procedure in simulation | task graph, state validation, feedback | licensed educational props, UI | procedure reviewed by domain expert; no clinical accuracy claim without evidence |
| GEN-059 | Management | City builder | Zone, build, service, grow | road graph, traffic, demand, agent model | roads, buildings, UI | routing, service coverage, long-run economy |
| GEN-060 | Management | Colony simulator | Assign tasks, survive, expand | job scheduler, utility AI, resources | colonists, structures, terrain | task starvation, survival, saves |
| GEN-061 | Management | Factory automation | Design production chains, optimize throughput | flow network, queues, discrete event | machines, conveyors, resources | mass conservation, throughput, deadlock |
| GEN-062 | Management | Tycoon | Build business, serve customers, reinvest | queueing, demand, budget model | facility, customers, UI | cash ledger, service, scaling |
| GEN-063 | Management | Hospital management | Assign staff, patients, resources | queues, scheduling, priority | rooms, staff, icons | patient flow, queue starvation, financial ledger |
| GEN-064 | Management | Restaurant management | Prepare orders, serve, upgrade | job DAG, queue, scheduling | food, kitchen, diners | order completion, resource count, queue |
| GEN-065 | Management | Logistics management | Route freight, assign vehicles, fulfill | VRP, shortest path, inventory | vehicles, depots, maps | capacity, delivery constraints, inventory conservation |
| GEN-066 | Management | Theme park management | Build attractions, manage guests | queueing, graph, utility AI | rides, paths, guests | queue, connectivity, budgets |
| GEN-067 | Survival | Survival crafting | Gather, craft, eat, shelter | resource graph, inventory, needs | tools, resources, environment | recipe legality, resource flow, survival |
| GEN-068 | Survival | Open world survival | Explore, gather, build, endure | streaming, weather, survival stats | biomes, structures, creatures | world seams, persistence, resource availability |
| GEN-069 | Survival | Base defense | Build, upgrade, survive assaults | placement grid, wave schedule, pathfinding | walls, turrets, enemies | placement, attack route, repair |
| GEN-070 | Survival | Cooperative survival | Share resources, build, survive | authority, inventory transactions, team state | avatars, tools, base kit | disconnect, shared state, duplication |
| GEN-071 | Sandbox | Voxel sandbox | Mine, build, explore | greedy meshing, chunk streaming, voxel raycast | block materials, tools, icons | chunk seams, edit persistence, physics |
| GEN-072 | Sandbox | Destruction sandbox | Interact, break, observe | fracture, constraint break, debris pooling | destructible meshes, effects | fragment budget, collisions, replay |
| GEN-073 | Sandbox | Building sandbox | Place, snap, connect, save | spatial hash, support graph, placement constraints | modular construction kit | snap accuracy, overlap, save |
| GEN-074 | Sandbox | God game | Modify world, watch agents evolve | agent simulation, diffusion, resource graph | terrain, inhabitants, effects | simulation invariants, scaling |
| GEN-075 | Adventure | Point and click | Explore scenes, combine clues, solve | interaction graph, inventory, puzzle state | backgrounds, props, portraits | all clues reachable, reset, endings |
| GEN-076 | Adventure | Action adventure | Explore, solve, fight, progress | quest graph, movement, combat, puzzles | characters, maps, interactables | objective reachability, combat, save |
| GEN-077 | Adventure | Exploration | Discover landmarks, learn, navigate | landmark placement, route graph, discovery state | environment, map, audio | wayfinding, exploration coverage, exits |
| GEN-078 | Adventure | Interactive story | Choose, observe consequences, progress | branching graph, flags, storylet | portraits, scenes, dialogue | branch integrity, ending reachability |
| GEN-079 | Horror | Psychological horror | Explore, uncover, sustain tension | tension curve, encounter scheduling, audio | atmospheric environments, props | pacing, navigation, triggers |
| GEN-080 | Horror | Survival horror | Manage resources, evade or fight, escape | scarcity economy, stealth, gated graph | enemies, interior kits, items | resource sufficiency, save, escape |
| GEN-081 | Horror | Stealth horror | Hide, observe, evade | perception, LOS, noise, search FSM | enemy, hiding spots, sound | detection consistency, escape routes |
| GEN-082 | Horror | Multiplayer horror | Cooperate or hunt, complete objectives | asymmetric roles, authority, matchmaking | characters, maps, effects | role balance, reconnect, win states |
| GEN-083 | Puzzle | Match 3 | Swap, match, cascade, score | flood fill, board scan, dead board detection | gem sprites, board, effects | legal swaps, cascades terminate, solvability |
| GEN-084 | Puzzle | Sliding puzzle | Slide tiles, reach target | parity, A*/IDA*, heuristic | tile sprites, board | solvable permutations, legal moves |
| GEN-085 | Puzzle | Sokoban | Push crates to goals | reverse search, deadlock, IDA* | grid tiles, crate, player | solvability, undo, deadlock |
| GEN-086 | Puzzle | Logic puzzle | Deduce rules, select solution | constraint propagation, SAT, backtracking | symbols, UI, board | unique/allowed solutions, feedback |
| GEN-087 | Puzzle | Physics puzzle | Manipulate objects to reach goal | rigidbody, constraint, trajectory | props, mechanisms, levels | solution, reset, stable physics |
| GEN-088 | Puzzle | Escape room | Find clues, unlock, escape | dependency graph, state search | room, props, locks | clue reachability, no circular lock |
| GEN-089 | Puzzle | Word puzzle | Form words, solve challenges | trie, graph search, lexicon filtering | letters, typography, UI | dictionary rights, locale, valid words |
| GEN-090 | Puzzle | Nonogram | Infer grid from clues | line propagation, backtracking | grid, markers, UI | uniqueness, undo, clue consistency |
| GEN-091 | Puzzle | Sudoku | Fill grid under constraints | exact cover, constraint search | board, numbers, UI | valid unique puzzles, notes, undo |
| GEN-092 | Fighting | 2D fighter | Space, attack, defend, win rounds | frame data, hitbox, cancel graph, rollback | fighters, arenas, VFX | frame windows, combo legality, round reset |
| GEN-093 | Fighting | 3D fighter | Move in arena, attack, defend | 3D targeting, frame data, collision | rigs, arenas, effects | orientation, sidestep, hit detection |
| GEN-094 | Fighting | Arena fighter | Navigate, target, use moves | lock-on, movement, cooldown | fighters, arenas, HUD | camera, target swap, match results |
| GEN-095 | Fighting | Platform fighter | Jump, knockback, recover | knockback, blast zones, platform controller | fighters, platforms, effects | stocks, recovery, stage hazards |
| GEN-096 | Sports | Football | Pass, dribble, shoot, defend | formation, interception, ball physics | players, pitch, ball, HUD | scoring, rule state, possession |
| GEN-097 | Sports | Basketball | Pass, shoot, defend, score | ballistic trajectory, team AI, possession FSM | players, court, ball | shot clock, scoring, out of bounds |
| GEN-098 | Sports | Tennis | Serve, rally, win points | ball bounce, interception, scoring FSM | players, court, rackets | serve, faults, point rules |
| GEN-099 | Sports | Golf | Aim, strike, reach hole | ballistic, rolling friction, wind | course, clubs, ball | stroke count, terrain, cup detection |
| GEN-100 | Sports | Bowling | Aim, release, score | rigidbody collision, scoring state | lane, pins, ball | pin count, frame rules, spare/strike |
| GEN-101 | Sports | Boxing | Move, strike, guard | hit windows, stamina, scoring | fighters, ring, audio | rounds, knockdown, recovery |
| GEN-102 | Sports | Billiards | Aim, strike, pocket | collision impulse, spin, rules FSM | table, balls, cue | legal shots, pockets, fouls |
| GEN-103 | Sports | Skateboarding | Move, trick, land, score | surface contact, angular motion, combo | skater, boards, park | landing, grind, scoring |
| GEN-104 | Roguelike | Traditional roguelike | Explore turns, fight, die, restart | grid FOV, dungeon generation, turn state | tiles, sprites, items | seed solvability, turn order, permadeath |
| GEN-105 | Roguelike | Roguelite | Fight, choose upgrades, repeat runs | procedural graph, weighted choices, meta progression | biomes, enemies, upgrades | run loop, upgrade effects, saved progress |
| GEN-106 | Roguelike | Deckbuilding roguelike | Draw, play, choose rewards, repeat | deck shuffle, encounter graph, state solver | cards, enemies, UI | card legality, draw/exhaust, encounter reach |
| GEN-107 | Roguelike | Bullet heaven | Move, survive waves, choose upgrades | pooling, spatial query, spawn schedule | enemies, projectiles, VFX | performance under swarm, timer, upgrade rules |
| GEN-108 | Card-board | Trading card game | Build deck, play turns, win | rules engine, legal actions, seeded shuffle | card art, board, UI | rule oracle, deck limits, hidden info |
| GEN-109 | Card-board | Deckbuilder | Acquire cards, build synergies, win | draw/discard state, cost economy | cards, UI, opponents | deck cycle, legal play, economy |
| GEN-110 | Card-board | Chess | Select legal moves, checkmate | minimax, alpha-beta, Zobrist | board, pieces, UI | perft, castling, en passant, draw |
| GEN-111 | Card-board | Checkers | Move, capture, win | minimax, forced-capture rules | board, pieces | legal capture, promotion, endgame |
| GEN-112 | Card-board | Tactical board game | Place and move pieces, score | grid graph, turn state, scoring | board, tokens, UI | legal moves, scoring, victory |
| GEN-113 | Casual | Hypercasual | Learn one action, repeat, score | simple state, procedural variation | minimal art, feedback | first action, restart, score |
| GEN-114 | Casual | Hybrid casual | Play short rounds, upgrade, return | core loop, progression, economy | levels, upgrades, UI | loop clarity, save, economy |
| GEN-115 | Casual | Idle | Accumulate, upgrade, automate | rate integration, offline time bounds | icons, panels, effects | offline progress, overflow, clock changes |
| GEN-116 | Casual | Incremental | Produce, reinvest, scale | growth curves, big number arithmetic | UI, upgrade icons | numeric stability, progression, save |
| GEN-117 | Casual | Clicker | Click, gain, upgrade | event counters, rate limiting | icons, feedback, UI | click and automation, persistence |
| GEN-118 | Casual | Endless runner | Move, dodge, collect, repeat | chunk generator, object pool, reachability | track chunks, obstacles, character | reachable lanes, difficulty, long run |
| GEN-119 | Rhythm | Rhythm action | Hit beat inputs, score combos | DSP clock, timing windows, input calibration | licensed music, charts, effects | latency, sync, accuracy, score |
| GEN-120 | Rhythm | Music game | Perform notes, finish song | beat map, timing, score state | music, notes, UI | pause/resume sync, chart legality |
| GEN-121 | Rhythm | Dance game | Follow motion patterns, score | pose or input scoring, timing | avatar, tracks, choreography | device accuracy, timing, accessibility |
| GEN-122 | Stealth | Tactical stealth | Observe, infiltrate, avoid detection | LOS, noise propagation, patrol FSM | guards, facility, hiding spots | detection and recovery, path reach |
| GEN-123 | Stealth | Social stealth | Blend in, disguise, complete objectives | suspicion state, crowd behavior | crowds, costumes, environment | suspicion consistency, disguise rules |
| GEN-124 | Stealth | Immersive sim | Use systemic tools, solve objectives | interaction graph, physics, AI, state model | modular spaces, tools, NPCs | multiple solution paths, emergent softlocks |
| GEN-125 | Narrative | Visual novel | Read, choose, reach ending | dialogue graph, flags, save | portraits, backgrounds, music | branch and save consistency |
| GEN-126 | Narrative | Interactive fiction | Read, choose, explore state | parser or choice graph, state flags | text, UI, audio | all valid choices, state recovery |
| GEN-127 | Narrative | Detective | Gather clues, infer, accuse | clue DAG, hypothesis constraints | clues, scenes, portraits | evidence sufficiency, contradictory solutions |
| GEN-128 | Party | Local co-op | Coordinate, finish shared goal | multi input, shared camera, team state | characters, arenas, UI | join/leave, camera, team victory |
| GEN-129 | Party | Social deduction | Gather info, vote, survive | hidden roles, voting FSM, authority | avatars, rooms, UI | role privacy, voting ties, reconnect |
| GEN-130 | Party | Mini-game collection | Rotate short games, score | mode registry, score aggregation | varied assets, UI | transition, scoring, input reset |
| GEN-131 | Educational | Serious game | Practice, receive feedback, improve | learning objectives, adaptive difficulty | licensed content, accessible UI | expert validation, learning assessment |
| GEN-132 | Educational | Training simulation | Perform tasks in scenarios | procedure graph, feedback, telemetry | domain assets, simulation controls | domain validation, task sequence, recovery |
| GEN-133 | Educational | Educational puzzle | Solve concept tasks, learn | constraint solver, hint policy | symbols, UI, instructional assets | correctness, hint progression, accessibility |
| GEN-134 | XR | VR interaction | Navigate and interact comfortably | tracked poses, grab, teleport, spatial UI | VR objects, world, hands | actual headset, comfort, frame timing |
| GEN-135 | XR | AR experience | Scan, anchor, interact | plane detection, tracking, anchor state | AR models, UI | actual device, tracking loss, scale |
| GEN-136 | XR | Mixed reality | Interact with virtual and physical context | spatial mapping, occlusion, anchors | 3D assets, spatial controls | boundary, tracking, comfort |
| GEN-137 | Online | Persistent sandbox | Build and trade in shared world | authority, persistence, streaming | world assets, avatars, tools | concurrent edits, durability, scale |
| GEN-138 | Online | Social world | Meet, chat, customize | presence, interest, moderation | avatars, hubs, UI | privacy, reconnect, moderation flow |
| GEN-139 | Automation | Programming game | Write commands, simulate, solve | interpreter, sandbox, task graph | code UI, bots, worlds | termination, sandbox, solution validity |
| GEN-140 | Automation | Engineering puzzle | Design machine, simulate, optimize | graph, physics, constraints | components, tools, UI | physical constraints, solution, reset |


For per-family implementation sequences and subgenre acceptance, read [genre playbooks](genre-playbooks/index.md).
