# Genre-specific verification and generation

Domain references: S63 in [source registry](sources.md). These are candidate methods, not tested implementations. Verify the exact primary method and installed Unity version with [algorithm discovery](algorithm-discovery.md). Use the simplest applicable method.

## ALG-33-01 — PCG quality metric decomposition
- **Select:** Procedural content evaluation
- **Apply:** Define separate hard validity, quality, diversity and controllability metrics before running generator
- **Verify:** Reject invalid outputs regardless of diversity; compare fixed seeds and holdout data

## ALG-33-02 — Generator parameter controllability test
- **Select:** Adjustable procedural difficulty
- **Apply:** Vary one declared control parameter across bounded values and measure actual content descriptor
- **Verify:** Measure trend, variance and failures; compare independent seeds

## ALG-33-03 — Expressive range histogram
- **Select:** PCG diversity
- **Apply:** Bin generated valid outputs along selected content descriptors; report density and coverage
- **Verify:** Detect duplicate output, empty bins and invalid samples; avoid equating diversity with quality

## ALG-33-04 — Constructive plus repair generation
- **Select:** Guaranteed basic level validity
- **Apply:** Construct valid skeleton first; place details under constraints; repair only bounded local defects
- **Verify:** Test hard constraints before and after repair, termination, diversity and reachability

## ALG-33-05 — Playable content novelty distance
- **Select:** Reduce repetitive procedural levels
- **Apply:** Compute meaningful structural descriptor distance; reject near duplicates within bounded retry budget
- **Verify:** Compare known duplicates and intentionally different layouts; check solvability independently

## ALG-33-06 — Constraint-first mission graph
- **Select:** Quest and level generation
- **Apply:** Build prerequisite graph before decoration; verify entry and goal reachability under flags and inventory
- **Verify:** Search augmented state, test missing key and cycle, verify real runtime completion

## ALG-33-07 — Content reachability witness
- **Select:** Generated level certification
- **Apply:** Record a valid action/path sequence for required objective; replay it against actual controller
- **Verify:** Witness reaches objective with legal actions; stale witness invalidated by changed level

## ALG-33-08 — Pacing descriptor sampling
- **Select:** Encounter and narrative pacing
- **Apply:** Measure distance/time between encounters, safe zones and rewards under representative traversal
- **Verify:** Compare declared pacing targets and real session observation; human perception remains separate

## ALG-33-09 — Failure-state recovery graph
- **Select:** Softlock and progression QA
- **Apply:** Enumerate representative failure states and legal recovery transitions to playable state or terminal reset
- **Verify:** Inject blocked paths, failed tasks and exhausted resources; detect unreachable recovery

## ALG-33-10 — Held-out content acceptance corpus
- **Select:** Prevent overfitting generator to known seeds
- **Apply:** Freeze independent test seeds and parameters before tuning; measure failures and tails separately
- **Verify:** Verify tuning does not use holdout; record seed set, outcomes and confidence limits
