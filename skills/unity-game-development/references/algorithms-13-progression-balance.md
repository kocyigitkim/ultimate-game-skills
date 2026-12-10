# Progression, economy and experimental optimization

Domain reference IDs: S11, S14, S15, S27, S34 in [source registry](sources.md). Read [algorithm discovery](algorithm-discovery.md) before implementation. Select only applicable methods. For each chosen method define actual Unity version, data, edge cases, complexity and performance budget, acceptance tolerances and fallback. These are original implementation summaries and candidate test strategies, not pre-tested code.

## ALG-13-01 — Linear/exponential progression
- **Select:** XP and stat growth.
- **Apply:** Choose monotonic bounded progression formula; document caps and pacing; evaluate cumulative time.
- **Verify:** Monotonicity, max level, overflow, time-to-level distribution.

## ALG-13-02 — Economy source/sink model
- **Select:** Resource balance.
- **Apply:** Track all inflows/outflows and initial stocks per session; simulate player profiles.
- **Verify:** Conservation, no unintended infinite gain, bottleneck and inflation.

## ALG-13-03 — Expected value analysis
- **Select:** Random rewards.
- **Apply:** Compute weighted outcome values and variance; compare simulation; constrain fairness.
- **Verify:** Known distribution, probability sum, tails and empirical samples.

## ALG-13-04 — Dynamic difficulty adjustment
- **Select:** Adaptive challenge.
- **Apply:** Estimate skill from recent performance with smoothing; adjust bounded difficulty with hysteresis; respect player choice.
- **Verify:** No oscillation, failure recovery, profile fairness and human review.

## ALG-13-05 — Elo / skill rating
- **Select:** Competitive matchmaking.
- **Apply:** Update rating based on expected outcome and observed result; choose K by policy.
- **Verify:** Symmetry, ties, calibration, abuse and sparse data.

## ALG-13-06 — Grid/random parameter search
- **Select:** Small balance experiments.
- **Apply:** Define bounds, baseline and metrics; sample candidates; evaluate fixed and held-out scenarios.
- **Verify:** Reproducibility, hard constraints, compare baseline and overfit check.

## ALG-13-07 — Bayesian optimization
- **Select:** Expensive tuning experiments.
- **Apply:** Fit surrogate from observations, choose acquisition-driven candidate, evaluate; cap budget.
- **Verify:** Held-out improvement, uncertainty, baseline vs random search.

## ALG-13-08 — Evolutionary optimization
- **Select:** Large nonlinear parameter space.
- **Apply:** Generate feasible population, score, select/mutate/crossover, retain elites; cap generations.
- **Verify:** Diversity, constraints, overfitting and reproducibility.

## ALG-13-09 — Pareto frontier
- **Select:** Multiple conflicting objectives.
- **Apply:** Discard dominated variants across metrics; select feasible tradeoff with declared priorities.
- **Verify:** Known dominated examples; preserve hard gates.

## ALG-13-10 — Monte Carlo simulation
- **Select:** Stochastic balance.
- **Apply:** Simulate many seeded sessions using different profiles; summarize distributions and tails.
- **Verify:** Compare known expectation, confidence, fixed/held-out seed results.

## ALG-13-11 — Factorial experiments
- **Select:** Interactions between mechanics.
- **Apply:** Vary selected factors jointly in planned design; analyze main/interaction effects.
- **Verify:** Balanced assignment, confounding control and sample uncertainty.

## ALG-13-12 — Randomized A/B experiment
- **Select:** Compare experience variants.
- **Apply:** Predeclare outcome, randomize/counterbalance real player exposure; analyze effect and uncertainty.
- **Verify:** Assignment integrity, sample bias, no fake retention from bots.

