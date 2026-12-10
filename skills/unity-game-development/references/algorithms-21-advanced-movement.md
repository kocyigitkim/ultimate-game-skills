# Advanced locomotion, traversal and control

Domain reference IDs: S05, S06, S07, S08, S16, S50 in [source registry](sources.md). Use [algorithm discovery](algorithm-discovery.md) to verify the exact method before implementation. These are original summaries and candidate tests, not pre-tested code. Use Unity-native solutions first. Define concrete numerical tolerances, complexity and target budgets before production.

## ALG-21-01 — Conservative advancement
- **Select:** Fast kinematic movement.
- **Apply:** Iteratively advance toward time of contact using distance and relative speed; cap iterations; prefer native casts.
- **Verify:** Test thin obstacles, glancing contact, moving blockers and zero velocity.

## ALG-21-02 — Multi-plane velocity clipping
- **Select:** Corner and stair collision.
- **Apply:** Clip desired velocity against active contact planes and resolve crease direction; stop if constraints incompatible.
- **Verify:** Test acute corners, three-plane traps and no added energy.

## ALG-21-03 — Ground snap with hysteresis
- **Select:** Descending uneven terrain.
- **Apply:** Snap within bounded gap only if previously grounded and not jumping; use separate enter/exit thresholds.
- **Verify:** Test steps down, launch frames, edge departure and no unintended adhesion.

## ALG-21-04 — Relative-frame platform motion
- **Select:** Rotating or translating platforms.
- **Apply:** Store local contact transform and reconstruct displacement and angular motion per tick.
- **Verify:** Test rotating platform, jumping off and teleport discontinuities.

## ALG-21-05 — Predictive foot contact
- **Select:** Uneven terrain animation.
- **Apply:** Sample future foot landing from gait phase and terrain; blend IK only during intended contact.
- **Verify:** Measure foot slip, knee limits, pelvis movement and stairs.

## ALG-21-06 — Velocity Verlet trajectory
- **Select:** Predictive arcade motion.
- **Apply:** Integrate position with velocity and acceleration, update velocity using endpoint acceleration estimates.
- **Verify:** Compare analytic constant acceleration and timestep convergence.

## ALG-21-07 — Analytic jump parameterization
- **Select:** Designer-defined apex and timing.
- **Apply:** Derive gravity and launch speed from desired height and time to apex; tune fall separately if intended.
- **Verify:** Measure apex, landing time, ceilings and variable jump release.

## ALG-21-08 — Piecewise acceleration curve
- **Select:** Distinct start and stop game feel.
- **Apply:** Map speed ratio to acceleration and braking curve with bounded slope and explicit reversal logic.
- **Verify:** Measure response at fixed input steps, low FPS and analog magnitudes.

## ALG-21-09 — Input chord recognition
- **Select:** Complex action controls.
- **Apply:** Recognize ordered or simultaneous actions inside a bounded tick window with explicit priority.
- **Verify:** Test overlapping commands, held inputs and frame-rate changes.

## ALG-21-10 — Camera shoulder swapping
- **Select:** Third-person aim around corners.
- **Apply:** Switch offset with damped blend and obstruction casts; preserve aim reference.
- **Verify:** Test occlusion, fast switches, walls and input continuity.

## ALG-21-11 — Spline rail locomotion
- **Select:** Grinding, rail or guided traversal.
- **Apply:** Project onto spline, advance by arc length, apply tangent orientation and branch rules.
- **Verify:** Test variable segment lengths, junctions, exit velocity and loop wrap.

## ALG-21-12 — Motion warping
- **Select:** Animation-driven interaction.
- **Apply:** Adjust root trajectory inside bounded contact window toward target alignment; reject implausible corrections.
- **Verify:** Test target range, foot slip, contact error and interruption.
