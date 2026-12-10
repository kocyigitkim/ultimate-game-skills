# Board games and discrete search

Domain references: S58 in [source registry](sources.md). These are candidate methods, not tested implementations. Verify the exact primary method and installed Unity version with [algorithm discovery](algorithm-discovery.md). Use the simplest applicable method.

## ALG-28-01 — Zobrist hashing
- **Select:** Board state cache
- **Apply:** XOR a seeded random key per piece-square plus turn and rule flags; update incrementally
- **Verify:** Compare incremental and full hashes after make/unmake; include rule state; do not treat hashes as collision-free

## ALG-28-02 — Transposition table
- **Select:** Repeated search states
- **Apply:** Cache depth, score, bound type and best action keyed by full state hash; handle collisions and replacement
- **Verify:** Compare search result with cache off; test different depths, stale entries and collisions

## ALG-28-03 — Perft move enumeration
- **Select:** Legal move engine
- **Apply:** Recursively enumerate legal actions to exact depth; count leaves and break counts down by root move
- **Verify:** Compare known reference node counts and make/unmake state equality; separately test draw and terminal rules

## ALG-28-04 — Iterative deepening
- **Select:** Time-bounded board AI
- **Apply:** Search increasing depth; retain best completed result, prioritize previous principal action
- **Verify:** Test deadlines, legality, exact small positions and interruption recovery

## ALG-28-05 — Quiescence search
- **Select:** Tactical horizon artifacts
- **Apply:** Extend leaf search over selected tactical moves using bounded depth and proper terminal checks
- **Verify:** Compare tactical positions against deeper exact search; detect excessive nodes

## ALG-28-06 — Principal variation search
- **Select:** Ordered adversarial search
- **Apply:** Search first candidate with full window, others with narrow window and re-search when needed
- **Verify:** Compare score and legal action with full alpha-beta at fixed depth

## ALG-28-07 — Bitboard occupancy
- **Select:** Small discrete board
- **Apply:** Represent occupied squares with bitsets; apply masks/shifts for candidate moves, validate legal rules separately
- **Verify:** Compare all generated moves against slow array reference including board edges

## ALG-28-08 — Negamax
- **Select:** Zero-sum alternating games
- **Apply:** Represent utility from side to move and negate recursive child scores; stop at terminal or depth
- **Verify:** Compare with minimax on known game trees and draws

## ALG-28-09 — Move ordering
- **Select:** Alpha-beta efficiency
- **Apply:** Order legal actions using prior best, tactical score and history without pruning valid candidates
- **Verify:** Check same exact search value; compare expanded nodes on fixed fixtures

## ALG-28-10 — Reversible move application
- **Select:** Board solver search
- **Apply:** Store minimal undo record of changed pieces and rule flags; restore on every recursion exit
- **Verify:** Hash and serialize state before and after every move/undo; test special moves
