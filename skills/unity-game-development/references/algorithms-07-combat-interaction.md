# Combat, interaction and gameplay systems

Domain reference IDs: S08, S16, S19, S27 in [source registry](sources.md). Read [algorithm discovery](algorithm-discovery.md) before implementation. Select only applicable methods. For each chosen method define actual Unity version, data, edge cases, complexity and performance budget, acceptance tolerances and fallback. These are original implementation summaries and candidate test strategies, not pre-tested code.

## ALG-07-01 — Interaction query
- **Select:** Usable objects.
- **Apply:** Filter candidates by range, facing and LOS; select priority with stable tie break; validate action state.
- **Verify:** Multiple nearby objects, occlusion, out-of-range and duplicate interaction.

## ALG-07-02 — Cooldown timer
- **Select:** Ability timing.
- **Apply:** Store next eligible simulation time or ticks; reject before boundary; reset policy.
- **Verify:** Exact boundary, pause, rate changes and rapid input.

## ALG-07-03 — Hitbox/hurtbox window
- **Select:** Melee or fighting mechanics.
- **Apply:** Activate configured volume during active state, collect distinct targets, apply once per attack ID.
- **Verify:** Windup/recovery no hit, multiple colliders, interrupt and fast motion.

## ALG-07-04 — Damage pipeline
- **Select:** Health and modifiers.
- **Apply:** Validate hit, apply ordered modifiers/armor, clamp health, trigger death once.
- **Verify:** Zero/negative/overkill, simultaneous damage, invalid target and healing.

## ALG-07-05 — Status effect stack
- **Select:** Buffs and debuffs.
- **Apply:** Define refresh/add/max/exclusive policy, tick timing and source; remove on expiry.
- **Verify:** Stacks cap, expiry, source removal, pause and save/load.

## ALG-07-06 — Combo input buffer
- **Select:** Chained attacks.
- **Apply:** Store action sequence and windows; consume legal transition with priority and timeout.
- **Verify:** Early/late input, interruption, wrong order and repeats.

## ALG-07-07 — Parry/dodge window
- **Select:** Timing-based defense.
- **Apply:** Define explicit active ticks and immunity policy; resolve simultaneous actions consistently.
- **Verify:** Boundary ticks, repeated inputs, latency if multiplayer.

## ALG-07-08 — Object pool
- **Select:** Frequent projectiles/VFX.
- **Apply:** Acquire inactive item, reset complete state, release once, bound capacity/fallback.
- **Verify:** Repeated reuse, double release, stale subscriptions and memory plateau.

## ALG-07-09 — Inventory slot/stack algorithm
- **Select:** Item management.
- **Apply:** Validate item ID, stack max, capacity; atomically transfer quantities; handle remainder.
- **Verify:** Conservation, full inventory, split/merge, invalid quantity.

## ALG-07-10 — Crafting recipe matching
- **Select:** Resource transformation.
- **Apply:** Match normalized ingredient multiset or grid; verify resources and output capacity before commit.
- **Verify:** Missing ingredient, ambiguous recipes, rollback, duplicate craft.

## ALG-07-11 — Quest state graph
- **Select:** Objectives and narrative.
- **Apply:** Represent preconditions and transition guards; store completed events idempotently.
- **Verify:** Cycles, branch conflicts, save/load, rewards once and reset.

## ALG-07-12 — Checkpoint recovery
- **Select:** Respawn.
- **Apply:** Store valid state/pose and world reset policy; restore atomic checkpoint without duplicate rewards.
- **Verify:** Death mid-transition, corrupt checkpoint, enemy reset and resource policy.

## ALG-07-13 — Weighted loot sampling
- **Select:** Reward distribution.
- **Apply:** Normalize nonnegative weights; cumulative selection or alias table; seed and pity rules explicit.
- **Verify:** Zero weights, invalid table, statistical frequencies and duplicate policy.

## ALG-07-14 — Shuffle bag
- **Select:** Bounded random variety.
- **Apply:** Shuffle eligible items, draw until exhausted, rebuild on eligibility change with documented rules.
- **Verify:** All items once per bag, boundary duplicates policy, seed repeat.

