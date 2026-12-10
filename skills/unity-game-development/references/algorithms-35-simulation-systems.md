# Numerical simulation, operations and control

All entries are reference candidates. Verify the method-specific primary source and installed Unity APIs before implementation. Use only when the game requires the capability. See [research sources](sources.md).

## ALG-35-01 — Explicit Euler integrator

**Use when:** Low-cost educational integration baseline.

**Method:** Advance state with derivative at start of timestep.

**Verification:** Compare analytic trajectories; document numerical instability at large dt.

**Research anchors:** S06, S64. **Status:** REFERENCE_CANDIDATE.

## ALG-35-02 — Adaptive Runge-Kutta error control

**Use when:** Offline fidelity simulation with variable step.

**Method:** Estimate local truncation error using embedded pair and adapt dt within bounds.

**Verification:** Compare analytic solution and convergence; never use adaptive dt in required lockstep.

**Research anchors:** S06. **Status:** REFERENCE_CANDIDATE.

## ALG-35-03 — Tustin discretization

**Use when:** Discrete control model.

**Method:** Convert continuous transfer function using bilinear transform with declared sampling time.

**Verification:** Frequency response comparison and step response; avoid unmodeled saturation.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-35-04 — PID anti-windup

**Use when:** Actuator with output limit.

**Method:** Clamp or back-calculate integral while saturated; derivative filtered.

**Verification:** Step response, saturation recovery, no integral explosion.

**Research anchors:** S28, S64. **Status:** REFERENCE_CANDIDATE.

## ALG-35-05 — Kalman filter

**Use when:** Linear noisy state estimation.

**Method:** Predict state and covariance then update from measurement innovation.

**Verification:** Synthetic ground truth; covariance remains valid; missing measurements.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-35-06 — Complementary filter

**Use when:** Sensor fusion with low overhead.

**Method:** Blend high-frequency derivative integration and low-frequency reference.

**Verification:** Bias drift and noise step tests; sample rate sensitivity.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-35-07 — Discrete conservation ledger

**Use when:** Resource or inventory flow.

**Method:** Represent each event as explicit source, sink or transfer with bounded balance.

**Verification:** Sum invariant under transfer; rejected operation leaves ledger unchanged.

**Research anchors:** S60. **Status:** REFERENCE_CANDIDATE.

## ALG-35-08 — Little law consistency check

**Use when:** Queue simulation steady-state validation.

**Method:** Compare measured average population to throughput times average wait in stable interval.

**Verification:** Use warmup and stable regime; do not apply to transient overloaded queue.

**Research anchors:** S60. **Status:** REFERENCE_CANDIDATE.

## ALG-35-09 — Weighted fair queue scheduling

**Use when:** Competing service priorities.

**Method:** Assign virtual finish times using resource weight and select next eligible request.

**Verification:** Long-run shares, starvation, capacity and stable tie ordering.

**Research anchors:** S60. **Status:** REFERENCE_CANDIDATE.

## ALG-35-10 — Critical path method

**Use when:** Production task scheduling.

**Method:** Topologically compute earliest and latest finish and slack in acyclic graph.

**Verification:** Known DAG, cycle rejection, compare critical duration.

**Research anchors:** S60. **Status:** REFERENCE_CANDIDATE.

## ALG-35-11 — Inventory reorder point

**Use when:** Stock management simulation.

**Method:** Trigger restock using lead-time demand and safety stock model.

**Verification:** Stockout rate, delayed deliveries, zero demand and excess inventory.

**Research anchors:** S60. **Status:** REFERENCE_CANDIDATE.

## ALG-35-12 — Agent-based traffic cell model

**Use when:** Large simplified road traffic.

**Method:** Discretize lane cells, update speeds/gaps in staged ticks, enforce occupancy.

**Verification:** No overlapping cells, throughput and bottleneck tests.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-35-13 — Intelligent Driver Model

**Use when:** Continuous car-following traffic.

**Method:** Compute acceleration from desired speed, gap, relative speed and time headway.

**Verification:** Test stopped leader and stable following; clamp integration for collisions.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-35-14 — Cellular fire propagation

**Use when:** Stylized environmental fire simulation.

**Method:** Apply fuel, adjacency, ignition and decay per simultaneous cell tick.

**Verification:** Seeded reproducibility, no negative fuel, barriers stop spread when specified.

**Research anchors:** S11. **Status:** REFERENCE_CANDIDATE.

## ALG-35-15 — Logistic growth

**Use when:** Population or crop growth model.

**Method:** Advance growth toward carrying capacity with bounded rates.

**Verification:** Zero and saturation limits; compare analytic curve.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.
