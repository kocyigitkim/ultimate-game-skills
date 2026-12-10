# RPG development playbook

Use after [profile composition](../genre-composition.md). The family plan is a candidate workflow, not a mandate to add all mechanics. For hybrid genres merge only requirements that are needed. Preserve user constraints, use Unity and C#, ask only essential creative questions, and use the [master sequence](../master-workflow.md). Use [Unity API selection](../unity-api-selection.md), [mechanic recipes](../mechanic-recipes.md), [asset recipes](../asset-recipes.md), [QA](../verification.md) and [quality gates](../quality-gates.md).

## 1. Prototype objective

Fight or resolve a quest, gain an item and save progress. Establish an explicit measurable success condition and build a small graybox. Do not scale content or buy/generate bulk assets until core interaction and baseline quality have been tested.

## 2. Implementation sequence

1. Implement and verify **Character or party rules**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
2. Implement and verify **combat**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
3. Implement and verify **inventory and stats**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
4. Implement and verify **quest graph**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
5. Implement and verify **dialogue**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
6. Implement and verify **rewards**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
7. Implement and verify **save migration**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.
8. Implement and verify **world and content**. Record relevant mechanic IDs, dependency, acceptance oracle and test evidence before proceeding to dependent work.

## 3. Unity integration

Evaluate ScriptableObject data, Animator, Unity UI, scene loading, AI Navigation when needed. Check installed version, packages and target support; use the simplest valid option. Bind normal player inputs to gameplay state and expose observability only in development/test build. Do not use debug shortcuts to validate normal play.

## 4. Verification and risk fixtures

- Test: Verify stat formulas, item conservation, branching quest reachability, save/load and progression pace.
- Negative and adversarial fixtures: Infinite currency; quest softlock; missing reward; duplicate unique item; irreversible choice without warning.
- Build a dedicated fixture: Town, vendor, branching quest and encounter with checkpoint. Run known-answer, boundary, invalid input, retry/reset and target-platform scenarios. Run normal-input full sessions and capture states, video and performance. Human experience is unverified until real player evidence exists.

## 5. Subgenre-specific routes

### GEN-032 — Action RPG

**Core loop:** Fight, collect, level, explore.

**Algorithm candidates:** combat stats, loot, quest graph. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, combat-interaction, level-design, narrative-social, network-save, progression-balance, specialized-gameplay.

**Mechanic candidates:** MEC-027 Health and damage, MEC-038 Slot and stack inventory, MEC-040 Equipment, MEC-044 Experience and levels, MEC-047 Quest, MEC-037 Dialogue, MEC-096 Save and load, MEC-133 Run meta progression, MEC-131 Branching narrative. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** characters, weapons, worlds, inventory. Candidate recipes: AST-001 Humanoid player, AST-005 Portrait and dialogue, AST-024 Pickup item, AST-037 Inventory and cards, AST-041 Voice. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** stat invariants, quest completion, loot. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-033 — JRPG

**Core loop:** Explore, battle, advance story.

**Algorithm candidates:** turn scheduler, party stats, dialogue graph. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, combat-interaction, level-design, narrative-social, network-save, progression-balance, specialized-gameplay.

**Mechanic candidates:** MEC-027 Health and damage, MEC-038 Slot and stack inventory, MEC-040 Equipment, MEC-044 Experience and levels, MEC-047 Quest, MEC-037 Dialogue, MEC-096 Save and load, MEC-133 Run meta progression, MEC-131 Branching narrative. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** party sprites/rigs, UI, locations. Candidate recipes: AST-001 Humanoid player, AST-005 Portrait and dialogue, AST-024 Pickup item, AST-037 Inventory and cards, AST-041 Voice. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** turn order, status, endings. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-034 — CRPG

**Core loop:** Choose dialogue, explore, tactical combat.

**Algorithm candidates:** skill checks, branching graph, pathfinding. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, combat-interaction, level-design, narrative-social, network-save, progression-balance, specialized-gameplay.

**Mechanic candidates:** MEC-027 Health and damage, MEC-038 Slot and stack inventory, MEC-040 Equipment, MEC-044 Experience and levels, MEC-047 Quest, MEC-037 Dialogue, MEC-096 Save and load, MEC-133 Run meta progression, MEC-131 Branching narrative. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** portraits, maps, items. Candidate recipes: AST-001 Humanoid player, AST-005 Portrait and dialogue, AST-024 Pickup item, AST-037 Inventory and cards, AST-041 Voice. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** branch consistency, party states, quests. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-035 — Tactical RPG

**Core loop:** Position units, attack, resolve turns.

**Algorithm candidates:** grid, A*, line of sight, action points. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, combat-interaction, level-design, narrative-social, network-save, progression-balance, specialized-gameplay.

**Mechanic candidates:** MEC-027 Health and damage, MEC-038 Slot and stack inventory, MEC-040 Equipment, MEC-044 Experience and levels, MEC-047 Quest, MEC-037 Dialogue, MEC-096 Save and load, MEC-133 Run meta progression, MEC-131 Branching narrative. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** units, battle maps, icons. Candidate recipes: AST-001 Humanoid player, AST-005 Portrait and dialogue, AST-024 Pickup item, AST-037 Inventory and cards, AST-041 Voice. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** legal moves, initiative, victory. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-036 — Dungeon crawler

**Core loop:** Explore rooms, combat, upgrade.

**Algorithm candidates:** dungeon graph, loot, encounter budget. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, combat-interaction, level-design, narrative-social, network-save, progression-balance, specialized-gameplay.

**Mechanic candidates:** MEC-027 Health and damage, MEC-038 Slot and stack inventory, MEC-040 Equipment, MEC-044 Experience and levels, MEC-047 Quest, MEC-037 Dialogue, MEC-096 Save and load, MEC-146 Dungeon lock and key, MEC-133 Run meta progression, MEC-131 Branching narrative. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** dungeon kits, monsters, equipment. Candidate recipes: AST-001 Humanoid player, AST-005 Portrait and dialogue, AST-024 Pickup item, AST-037 Inventory and cards, AST-041 Voice. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** seed reachability, resources, return path. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-037 — MMORPG

**Core loop:** Quest, socialize, trade, raid.

**Algorithm candidates:** replication, persistence, interest management. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: advanced-levels, combat-interaction, level-design, narrative-social, network-runtime, network-save, network-security, progression-balance, specialized-gameplay.

**Mechanic candidates:** MEC-027 Health and damage, MEC-038 Slot and stack inventory, MEC-040 Equipment, MEC-044 Experience and levels, MEC-047 Quest, MEC-037 Dialogue, MEC-096 Save and load, MEC-133 Run meta progression, MEC-131 Branching narrative, MEC-161 Server action authority, MEC-162 Spectator and replay. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** large world, avatars, UI. Candidate recipes: AST-001 Humanoid player, AST-005 Portrait and dialogue, AST-024 Pickup item, AST-037 Inventory and cards, AST-041 Voice. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** server load, transactions, recovery. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

### GEN-038 — Creature collector

**Core loop:** Explore, collect, train, battle.

**Algorithm candidates:** capture probability, evolution graph, turn combat. Investigate exact methods using the [algorithm index](../algorithm-index.md). Candidate domains: combat-interaction, level-design, network-save, progression-balance, specialized-gameplay.

**Mechanic candidates:** MEC-027 Health and damage, MEC-038 Slot and stack inventory, MEC-040 Equipment, MEC-044 Experience and levels, MEC-047 Quest, MEC-037 Dialogue, MEC-096 Save and load. Filter against the design and add missing mechanics using discovery; do not force all family candidates.

**Asset BOM:** creatures, habitats, icons. Candidate recipes: AST-001 Humanoid player, AST-005 Portrait and dialogue, AST-024 Pickup item, AST-037 Inventory and cards, AST-041 Voice. Select only required items, derive counts and rights, and validate golden assets before production.

**Ordered specialization:** define rules for this loop → implement the minimum loop in the family fixture → test the subgenre acceptance below → build representative art/level/UI/audio → integrate required content → run exact normal-input session and regression.

**Acceptance:** capture constraints, evolution, team limits. Convert each item into positive, negative and boundary assertions and a runtime test. Store measured limits before implementation. If a test is not applicable, justify it; if unavailable, mark BLOCKED or NOT_RUN.

## 6. Exit contract

Require verified core-loop prototype, working vertical slice, all applicable feature/content acceptance tests, no release-blocking defects, exact build smoke, performance evidence and separate player-experience result. Report untested platforms and human fun status honestly.
