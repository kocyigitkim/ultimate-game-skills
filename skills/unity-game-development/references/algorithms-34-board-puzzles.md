# Board and puzzle solving

All entries are reference candidates. Verify the method-specific primary source and installed Unity APIs before implementation. Use only when the game requires the capability. See [research sources](sources.md).

## ALG-34-01 — IDA star

**Use when:** Memory-bounded optimal puzzle search.

**Method:** Iterate admissible f-cost threshold; prune cycles on current path; increase threshold to smallest exceeded f.

**Verification:** Compare optimal distances against BFS on small boards; unsolvable termination and budget.

**Research anchors:** S19, S64. **Status:** REFERENCE_CANDIDATE.

## ALG-34-02 — Bidirectional BFS

**Use when:** Known start and goal with reversible unit edges.

**Method:** Expand smaller frontier, store parent maps, join at shortest meeting layer.

**Verification:** Compare paths with BFS; directed edges require correct reverse adjacency.

**Research anchors:** S19, S64. **Status:** REFERENCE_CANDIDATE.

## ALG-34-03 — Pattern database heuristic

**Use when:** Repeated optimal search on combinatorial puzzles.

**Method:** Precompute exact abstract-state distances; combine only admissible abstractions.

**Verification:** Check never exceeds exact small-board distance; measure memory.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-34-04 — Sokoban reverse-push dead-square marking

**Use when:** Crate puzzle generation and search.

**Method:** Reverse legal pushes from goals including standing square; mark nonreachable crate cells.

**Verification:** Known corners and narrow corridors; avoid claiming all deadlocks detected.

**Research anchors:** S68. **Status:** REFERENCE_CANDIDATE.

## ALG-34-05 — Parity solvability invariant

**Use when:** Sliding puzzles with permutation constraints.

**Method:** Count inversions and blank row parity for chosen board width and goal arrangement.

**Verification:** Enumerate small boards; compare against reachable BFS states.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-34-06 — MRV variable ordering

**Use when:** Sudoku/nonogram constraint search.

**Method:** Pick unassigned variable with smallest legal domain; backtrack on contradiction.

**Verification:** Compare solution sets with exhaustive solver; contradictory clues terminate.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-34-07 — Forward checking

**Use when:** Constraint puzzle construction.

**Method:** Remove values inconsistent with assignment; restore removed values on backtrack.

**Verification:** No legal solution lost; compare tiny enumerated cases.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-34-08 — Nonogram line dynamic programming

**Use when:** Row and column clue feasibility.

**Method:** Track run index, cell index and length; propagate forced cells; branch remaining ambiguity.

**Verification:** Check empty/full lines, contradictions, exhaustive short lines.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-34-09 — Information set MCTS

**Use when:** Card games with hidden state.

**Method:** Sample states consistent with player observations; search information sets; evaluate only legal observations.

**Verification:** Bots never read opponent hidden data; compare randomized policies.

**Research anchors:** S66. **Status:** REFERENCE_CANDIDATE.

## ALG-34-10 — Expectimax

**Use when:** Stochastic turn-based games.

**Method:** Alternate decision maximization and probability-weighted chance outcomes.

**Verification:** Compare exact small trees and nonuniform probabilities.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-34-11 — Counterfactual regret minimization

**Use when:** Small imperfect information competitive games.

**Method:** Accumulate counterfactual action regret and average strategy under information sets.

**Verification:** Kuhn poker reference or tiny toy game; exploitability estimates not win-rate alone.

**Research anchors:** S67. **Status:** REFERENCE_CANDIDATE.

## ALG-34-12 — Match-3 potential move enumeration

**Use when:** Match boards after cascades.

**Method:** Check adjacent swaps only, simulate local lines, exclude illegal or unchanged swaps.

**Verification:** Compare against brute-force board swaps; detect dead board.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-34-13 — Stable column compaction

**Use when:** Gravity-based match board.

**Method:** Scan survivors in stable order, write to lowest free slot, spawn remaining cells.

**Verification:** Preserve survivor order and count; full/empty columns; no duplicate spawn.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-34-14 — Bag randomizer

**Use when:** Falling block or shuffled content variety.

**Method:** Shuffle a finite bag with independent RNG, consume all entries before refill.

**Verification:** Each bag has required multiplicity; seed replay; boundary sequence.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-34-15 — Super rotation wall-kick table

**Use when:** Grid block rotation near obstacles.

**Method:** Try ordered offsets for piece and transition from versioned rules.

**Verification:** Test walls, floor, blocked rotation, inverse rotation and exact rules.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.
