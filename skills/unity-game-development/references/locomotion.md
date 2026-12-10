# Character locomotion implementation protocol

Use the movement chapter in [algorithm index](algorithm-index.md), source S05/S06/S07/S08. First specify target perspective, input device, maximum speed (m/s), acceleration (m/s²), slope, step, capsule, jump height (m), gravity (m/s²), air control, ground snap, platform transfer, camera and animation intent. Design a metrics gym with measured floor, slope, stairs, narrow corridors, low ceiling, moving platform, ledge, uneven ground and obstacles. Record target tolerances before testing.

## Select controller

- For responsive non-physical 3D characters use CharacterController. `Move` takes a displacement, not velocity; it does not apply gravity. Its last movement determines collision flags; choose an explicit ground probe when necessary. Configure skin width, slope limit, step offset, capsule and layer masks. Use one coherent movement calculation. Do not also drive position through a non-kinematic Rigidbody.
- For physical interaction, use Rigidbody forces or velocity control with FixedUpdate. Capture input at its configured update phase and buffer edges for simulation ticks. Configure interpolation, appropriate collision detection, constraints and mass. Do not move a dynamic body by Transform each frame. Use Rigidbody2D for 2D, not mixed 2D/3D colliders.
- For root-motion-driven motion, choose animation as the movement authority; apply `OnAnimatorMove` through the appropriate collision-aware controller. For code-driven locomotion, use actual velocity to drive blend parameters, and disable conflicting root motion. For NPC use NavMeshAgent as path authority, or synchronize its position with a separate motor explicitly. Never allow two authorities to write position independently.

## Reference kinematic algorithm (pseudocode)

```
read analog move and edge-triggered actions; retain magnitude <= 1
project camera forward onto horizontal plane; handle near-zero vector
compute right and wishDirection in world space
probe ground with filtered sphere/capsule cast; classify by normal and slope limit
update coyote and jump-buffer timestamps using simulation clock
if walkable ground: project wish direction onto ground plane; define speed policy
approach target planar velocity with acceleration/deceleration * dt
if buffered jump and eligible: verticalSpeed = sqrt(2 * abs(gravity) * jumpHeight)
    clear buffer; consume eligibility; disable ground snap while rising
else integrate gravity; apply bounded ground stick when grounded and descending
add explicitly tracked moving-platform displacement if applicable
move once with controller.Move(displacement) or chosen motor contract
resolve collision flags: cancel upward velocity at ceiling; update grounded state
measure actual displacement/velocity; feed animation and camera
```

For rigidbody implementation, use a fixed physics tick and physically compatible movement. For custom sweep motor: resolve starting overlaps with bounded depenetration; capsule cast along intended displacement; advance to hit distance minus skin; project remaining displacement away from contact normal; iterate a small bounded number of contacts; detect corner traps and stop. Prevent ground snap through gaps, steep slope climbing and step-up under low ceilings. Never use a custom motor just to reproduce standard CharacterController.

## Jump and input

For constant gravity, `v0 = sqrt(2*g*h)`; apex time `v0/g` for positive gravity magnitude g. Discrete integration, drag, collision and variable jump release change measured height. Define tolerance via measurement. For desired apex time T, `g=2*h/T²`, `v0=2*h/T`. Keep jump eligibility separate from grounded probe and permit only the specified jump count. Use timestamped input buffer, coyote time and variable jump cutoff where gameplay needs them. Do not add these automatically to simulation games.

## Camera, animation and interactions

Use LateUpdate or configured Cinemachine update policy; preserve input-relative orientation, smooth using time-aware damping, and collision probe camera target path. Prevent look inversion and wall clipping. Blend animation by actual speed/direction; verify foot phase alignment and transition exits. Use two-bone IK or other constraint only if necessary for stable contact. Configure root motion, rig mapping, contact anchors and transition interruption. Validate crouch clearance before expanding capsule, climbing by candidate landing clearance, ledge reach with shape casts, and interaction using proximity plus line of sight. Use gameplay state to authorize damage/interaction, not an untrusted visual animation callback alone.

## Test matrix

| Fixture | Oracle |
|---|---|
| 30/60/120 FPS | distance and jump timing within specified tolerance for same input duration; physics step unchanged |
| Analog diagonal | no faster than max speed; partial stick magnitude preserved |
| Input release, reversal | stop and acceleration distance match design |
| Threshold slope | below limit reachable; above limit cannot climb; no upward velocity leak |
| Stairs | step below allowed height succeeds; taller step blocked; ceiling blocks step |
| Wall and corner | no penetration beyond skin tolerance; slide or stop; no teleport |
| Jump | target apex and landing; no unintended double jump; ceiling cancels upward component |
| Coyote/buffer | boundary inside/outside window, no stale input after pause |
| Moving platform | stable relative position while standing; expected momentum on detach |
| Ledge and uneven ground | no magnetic snap across gap; stable floor state |
| Crouch | cannot stand into ceiling; collision and camera agree |
| Fast motion | no unacceptable tunneling through thin obstacles |
| Animation | foot slip distance, joint limits, contact alignment, transitions, no T-pose |
| Camera | no clipping, no excessive angular acceleration, accessible shake settings |
| Runtime | gameplay video and traces show normal input -> movement -> correct state |

Capture input trace, position/velocity, contact normal, state, FPS, jump height and video. Test packaged Player, not just Editor. Repeat on target hardware. A walking animation without displacement or a moved transform without valid collision does not pass.
