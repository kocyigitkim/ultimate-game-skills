# Animation, rig and motion

Domain reference IDs: S08, S24, S25, S26 in [source registry](sources.md). Read [algorithm discovery](algorithm-discovery.md) before implementation. Select only applicable methods. For each chosen method define actual Unity version, data, edge cases, complexity and performance budget, acceptance tolerances and fallback. These are original implementation summaries and candidate test strategies, not pre-tested code.

## ALG-06-01 — Animator state machine
- **Select:** Standard game animation.
- **Apply:** Model locomotion/action states and guarded transitions; define interrupt and exit time.
- **Verify:** All states reachable, no stuck transition or T-pose.

## ALG-06-02 — 1D/2D blend tree
- **Select:** Directional locomotion.
- **Apply:** Blend clips by actual speed and direction; align cycles and thresholds.
- **Verify:** Sample parameter grid, foot slip and no abrupt pose jumps.

## ALG-06-03 — Crossfade
- **Select:** Animation transitions.
- **Apply:** Blend source and target over duration, control interruption and normalized time.
- **Verify:** Pose continuity, repeated transitions, correct action cancellation.

## ALG-06-04 — Quaternion SLERP
- **Select:** Smooth orientation.
- **Apply:** Slerp rotations with shortest-arc handling; clamp interpolation; avoid Euler wrap.
- **Verify:** 180 degree near cases, unit quaternion and angular consistency.

## ALG-06-05 — Root motion
- **Select:** Animation-driven displacement.
- **Apply:** Use animator delta position/rotation through movement authority; synchronize collider and game state.
- **Verify:** Path length, collision, blocked motion, transitions and network authority.

## ALG-06-06 — Two-bone IK
- **Select:** Hands and feet.
- **Apply:** Solve triangle with limb lengths and pole/hint; clamp reachable target; use Animation Rigging.
- **Verify:** Reach extremes, pole flip, bone lengths and joint limits.

## ALG-06-07 — CCD IK
- **Select:** Multi-joint chain.
- **Apply:** Iteratively rotate joints from end toward root to reduce endpoint error; clamp limits.
- **Verify:** Reachable/unreachable target, convergence, iteration cap.

## ALG-06-08 — FABRIK
- **Select:** Multi-joint positional IK.
- **Apply:** Iterate backward/forward joint positions maintaining bone lengths; enforce root and constraints.
- **Verify:** Endpoint error, fixed lengths, unreachable target and limits.

## ALG-06-09 — Foot placement IK
- **Select:** Uneven surfaces.
- **Apply:** Cast ground under feet; compute target normal/position; blend contact weights and pelvis offset.
- **Verify:** Stairs/slopes, no foot penetration or excessive stretch, airborne disable.

## ALG-06-10 — Animation retargeting
- **Select:** Reuse humanoid motion.
- **Apply:** Configure Humanoid Avatar mapping, normalize scale and pose; retarget with compatible rig.
- **Verify:** Bone map, extreme pose, hand/foot contact and root distance.

## ALG-06-11 — Additive animation
- **Select:** Aim/recoil/expressions.
- **Apply:** Blend pose delta relative to correct reference using masks and weights.
- **Verify:** Base motion retained, no unintended joint deformation.

## ALG-06-12 — Motion matching
- **Select:** Large high-quality locomotion library.
- **Apply:** Build pose/trajectory feature database; query nearest valid clip frame and blend; benchmark.
- **Verify:** Turn/stop coverage, discontinuity, search cost and foot slip.

## ALG-06-13 — Inertialization
- **Select:** Smooth abrupt pose switches.
- **Apply:** Decay pose and velocity offset from transition boundary over time.
- **Verify:** No snap, bounded overshoot, fast repeated changes.

## ALG-06-14 — Procedural aim and look-at
- **Select:** Target tracking.
- **Apply:** Constrain rotation in local space and blend weight; clamp joint range.
- **Verify:** Behind target, vertical limits, occlusion/disable.

## ALG-06-15 — Animation events and contact windows
- **Select:** Gameplay synchronization.
- **Apply:** Use explicit state timeline and validated event ID; deduplicate; keep authoritative state.
- **Verify:** Interrupt, repeat playback, skipped frames and single effect.

