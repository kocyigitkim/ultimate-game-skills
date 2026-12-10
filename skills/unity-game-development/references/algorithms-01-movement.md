# Character movement and camera

Domain reference IDs: S05, S06, S07, S08, S16 in [source registry](sources.md). Read [algorithm discovery](algorithm-discovery.md) before implementation. Select only applicable methods. For each chosen method define actual Unity version, data, edge cases, complexity and performance budget, acceptance tolerances and fallback. These are original implementation summaries and candidate test strategies, not pre-tested code.

## ALG-01-01 — Camera-relative movement
- **Select:** Third-person control.
- **Apply:** Project camera forward on ground plane; build right vector; clamp input magnitude; multiply by desired speed and dt.
- **Verify:** Compare cardinal/diagonal/analog inputs, near-vertical camera and frame rates; measure displacement.

## ALG-01-02 — Acceleration-limited velocity
- **Select:** Responsive movement with inertia.
- **Apply:** Move current planar velocity toward target by max acceleration times dt; separate braking and air control.
- **Verify:** Measure time and distance to full speed/stop; reverse at speed; no overshoot.

## ALG-01-03 — Exponential damping
- **Select:** Frame-rate-independent camera or input smoothing.
- **Apply:** Use blend factor 1-exp(-lambda*dt); interpolate toward target; choose half-life from response target.
- **Verify:** Compare 30/60/120 FPS response; ensure convergence and bounded latency.

## ALG-01-04 — Critically damped spring
- **Select:** Camera follow and smooth movement.
- **Apply:** Use damped spring or Unity SmoothDamp with stored velocity and tuned response; reset on teleport.
- **Verify:** Step response, no unacceptable overshoot; target reversal and teleport.

## ALG-01-05 — Kinematic capsule controller
- **Select:** Nonphysical FPS/TPS character.
- **Apply:** Use CharacterController.Move with explicit gravity, capsule, slope and step settings; single movement authority.
- **Verify:** Metrics gym: walls, steps, slopes, ledges, head hits, no tunneling.

## ALG-01-06 — Rigid body velocity control
- **Select:** Physics-responsive character.
- **Apply:** Read input, apply target acceleration/force on fixed tick; interpolate visuals; choose CCD if needed.
- **Verify:** Impulse response, mass effects, slopes, speed cap and fixed timestep tests.

## ALG-01-07 — 2D platformer motor
- **Select:** Side-view movement.
- **Apply:** Use Rigidbody2D/cast-based motor; separate horizontal acceleration and vertical gravity; layer-filter ground checks.
- **Verify:** Jump distance, platforms, corner contact, one-way platform and low FPS.

## ALG-01-08 — Sweep and slide
- **Select:** Custom collision-aware motor only if built-in insufficient.
- **Apply:** Cast capsule along displacement; move to contact minus skin; project remainder off normal; iterate bounded contacts.
- **Verify:** High-speed wall, inside corner, slopes, initial overlap, iteration cap.

## ALG-01-09 — Depenetration
- **Select:** Spawn/teleport or overlap recovery.
- **Apply:** Use overlap query and ComputePenetration where supported; resolve bounded minimal translation; reject unsafe spawn.
- **Verify:** Intersect floor/walls, multi-contact; ensure no teleport or infinite loop.

## ALG-01-10 — Ground probing
- **Select:** Stable grounded state.
- **Apply:** Cast sphere/capsule below feet; filter layers, classify contact by normal and distance; avoid rising snap.
- **Verify:** Edges, tiny steps, steep ramps, airborne state and false trigger surfaces.

## ALG-01-11 — Slope projection
- **Select:** Consistent walking on slopes.
- **Apply:** Project desired direction onto walkable plane; cap steep slope ascent; choose speed policy.
- **Verify:** Slope threshold plus/minus epsilon; lateral drift; downhill speed.

## ALG-01-12 — Step negotiation
- **Select:** Stairs for custom controller.
- **Apply:** Check obstacle height, elevated horizontal clearance and downward walkable landing before step; otherwise slide.
- **Verify:** Step below/above threshold, ceiling clearance and narrow corner.

## ALG-01-13 — Ballistic jump
- **Select:** Jump height and timing.
- **Apply:** Set initial speed sqrt(2*g*h), integrate gravity; cancel ascent on ceiling; tune discrete error.
- **Verify:** Measure apex/time/landing; vary timestep and collision.

## ALG-01-14 — Variable jump height
- **Select:** Platformer control.
- **Apply:** On early release reduce upward velocity or increase upward gravity; preserve min/max jump bounds.
- **Verify:** Short/long presses, edge release, repeated input, head collision.

## ALG-01-15 — Coyote time
- **Select:** Forgiving ledges.
- **Apply:** Store last grounded tick; allow jump within configured window once.
- **Verify:** Test exact window boundaries; no second jump or reset on wall.

## ALG-01-16 — Input buffering
- **Select:** Precise action timing.
- **Apply:** Store edge event timestamp and consume once when precondition becomes true; expire stale entries.
- **Verify:** Press just before landing; expired press ignored; no duplicate action.

## ALG-01-17 — Moving platform transfer
- **Select:** Riders on moving surfaces.
- **Apply:** Track contact platform transform delta including rotation; apply motion and explicit detach momentum.
- **Verify:** Elevator, rotation, stepping off, moving ceiling, no drift.

## ALG-01-18 — Crouch clearance
- **Select:** Height changes.
- **Apply:** Before standing perform overlap/cast at expanded capsule; update collider/camera together.
- **Verify:** Low ceiling prevents stand; no visual/collision mismatch.

## ALG-01-19 — Ledge detection and vault
- **Select:** Traversal mechanics.
- **Apply:** Probe wall, top and landing clearance; validate reach, normal and destination; drive constrained transition.
- **Verify:** Too high, too narrow, blocked landing, moving ledge, interrupt recovery.

## ALG-01-20 — Wall slide and wall jump
- **Select:** Platform traversal.
- **Apply:** Classify side normal and state; clamp downward speed; apply impulse away from wall with input policy.
- **Verify:** Opposite walls, repeated exploits, corners, no unlimited climbing unless intended.

## ALG-01-21 — Dash motor
- **Select:** Short burst action.
- **Apply:** Use explicit state/timer, bounded speed, collision sweep and cooldown; define cancel/invulnerability rules.
- **Verify:** Thin wall, end timing, repeat input, collision and cooldown.

## ALG-01-22 — Swim/buoyancy motor
- **Select:** Aquatic movement.
- **Apply:** Detect water volume/depth; blend gravity/buoyancy and drag, handle surface transitions.
- **Verify:** Enter/exit, shallow water, depth, input and oxygen logic.

## ALG-01-23 — Climbing state machine
- **Select:** Ladders and climbable surfaces.
- **Apply:** Project input along climb axis; constrain pose and state; validate dismount clearance.
- **Verify:** Top/bottom exits, mid-climb cancel, missing target.

## ALG-01-24 — Camera obstruction
- **Select:** Third-person camera.
- **Apply:** Sphere cast from target pivot to desired camera; shorten distance on hit, damp recovery; filter player.
- **Verify:** Wall, doorway, corner, fast turn, no near-plane clipping.

## ALG-01-25 — Orbit camera
- **Select:** Third-person orbit.
- **Apply:** Accumulate yaw/pitch from input, clamp pitch, compute target offset with quaternion; damp if desired.
- **Verify:** Wraparound, vertical bounds, input devices, camera-relative input.

## ALG-01-26 — Camera lookahead
- **Select:** Fast movement and platformers.
- **Apply:** Offset focus by filtered velocity or route direction; bound distance and reverse smoothly.
- **Verify:** Reversal, idle jitter, visibility of hazards and level edges.

