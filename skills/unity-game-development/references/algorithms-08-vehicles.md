# Racing, vehicles and simulation

Domain reference IDs: S06, S08, S28 in [source registry](sources.md). Read [algorithm discovery](algorithm-discovery.md) before implementation. Select only applicable methods. For each chosen method define actual Unity version, data, edge cases, complexity and performance budget, acceptance tolerances and fallback. These are original implementation summaries and candidate test strategies, not pre-tested code.

## ALG-08-01 — Kinematic bicycle model
- **Select:** Arcade/traffic low-cost steering.
- **Apply:** Integrate heading rate v*tan(delta)/wheelbase; advance position using bounded tick.
- **Verify:** Known turning radius, zero/reverse speed, max steering.

## ALG-08-02 — WheelCollider vehicle
- **Select:** Unity physical wheel simulation.
- **Apply:** Configure mass, suspension, wheel radius/positions and slip curves; apply torque/brake/steer per tick; sync meshes.
- **Verify:** Acceleration, braking, turning, bumps, wheel lift and stability.

## ALG-08-03 — Ackermann steering
- **Select:** Low-speed geometric steering.
- **Apply:** Calculate inner/outer angles from wheelbase, track and turn radius; clamp near-zero turn.
- **Verify:** Turning circle, symmetric left/right, extreme steering.

## ALG-08-04 — Slip-based tire force
- **Select:** Grip tuning.
- **Apply:** Use WheelFrictionCurve and ground hit slip/surface mapping; custom tire model only if necessary.
- **Verify:** Straight/brake/corner grip, surface change, no discontinuous force.

## ALG-08-05 — Traction control
- **Select:** Limit wheel spin.
- **Apply:** Measure driven wheel slip; reduce torque with bounded feedback and hysteresis.
- **Verify:** Wet/low-grip start, no oscillation, acceleration comparison.

## ALG-08-06 — ABS braking
- **Select:** Controlled braking.
- **Apply:** Measure braking slip, modulate brake torque with bounded controller.
- **Verify:** Stopping distance, lock duration, low-speed behavior and surfaces.

## ALG-08-07 — PID control
- **Select:** Speed or steering controller.
- **Apply:** Compute proportional, integral and derivative feedback; clamp output and anti-windup.
- **Verify:** Step response, saturation, disturbance and timestep.

## ALG-08-08 — Pure pursuit
- **Select:** AI vehicle path following.
- **Apply:** Choose lookahead point on route; compute curvature from local target; adapt speed/lookahead.
- **Verify:** S-curves, hairpin, reverse policy, track deviation and completion.

## ALG-08-09 — Racing line speed profile
- **Select:** AI race pacing.
- **Apply:** Estimate curvature; cap speed by lateral acceleration; backward braking/forward acceleration pass.
- **Verify:** Corner entry, no infeasible deceleration, complete laps.

## ALG-08-10 — Checkpoint lap validation
- **Select:** Race rules.
- **Apply:** Require ordered checkpoint crossings with direction and lap state; count finish once.
- **Verify:** Reverse, shortcut, skipped checkpoint, restart and ties.

## ALG-08-11 — Vehicle recovery
- **Select:** Stuck/rolled car.
- **Apply:** Detect low progress or rollover with timer; find safe validated respawn and restore state.
- **Verify:** Blocked spawn, airborne false trigger, race fairness.

