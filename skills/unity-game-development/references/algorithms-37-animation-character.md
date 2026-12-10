# Advanced animation and character deformation

All entries are reference candidates. Verify the method-specific primary source and installed Unity APIs before implementation. Use only when the game requires the capability. See [research sources](sources.md).

## ALG-37-01 — Swing-twist decomposition

**Use when:** Joint limits and twist correction.

**Method:** Decompose rotation about local bone axis into twist and remaining swing.

**Verification:** Recompose and compare rotation; handle singular rotations.

**Research anchors:** S24. **Status:** REFERENCE_CANDIDATE.

## ALG-37-02 — Quaternion exponential map

**Use when:** Rotation interpolation and damping.

**Method:** Map relative rotation to tangent vector, integrate or interpolate, map back.

**Verification:** Near-zero and near-pi cases; shortest-arc consistency.

**Research anchors:** S24. **Status:** REFERENCE_CANDIDATE.

## ALG-37-03 — Dual quaternion skinning

**Use when:** Volume preservation in twisting joints.

**Method:** Blend normalized dual quaternions with sign correction and transform vertices.

**Verification:** Compare extreme joint bends with linear skinning; GPU cost and bind pose.

**Research anchors:** S69. **Status:** REFERENCE_CANDIDATE.

## ALG-37-04 — Linear blend skinning

**Use when:** Standard skeletal deformation.

**Method:** Weight transformed bind-space vertices by normalized joint weights.

**Verification:** Bind pose identity, normalized weights, extreme poses.

**Research anchors:** S69. **Status:** REFERENCE_CANDIDATE.

## ALG-37-05 — Pose-space deformation

**Use when:** Corrective shapes at difficult poses.

**Method:** Drive corrective blend shapes from joint pose and interpolate weights.

**Verification:** No visible seams at pose boundaries; verify exported blend shape import.

**Research anchors:** S24. **Status:** REFERENCE_CANDIDATE.

## ALG-37-06 — Gait phase oscillator

**Use when:** Procedural creature walking.

**Method:** Advance phase by speed; per-limb offsets set stance and swing; IK contact correction.

**Verification:** Check phase consistency, ground penetration, gait transitions.

**Research anchors:** S24. **Status:** REFERENCE_CANDIDATE.

## ALG-37-07 — Center of mass support polygon

**Use when:** Balance-aware stance selection.

**Method:** Project COM into support hull; choose corrective steps when outside safe margin.

**Verification:** Static poses and moving slopes; avoid pretending dynamic balance solved.

**Research anchors:** S24. **Status:** REFERENCE_CANDIDATE.

## ALG-37-08 — Look-at constraint with angular limits

**Use when:** Head and eye aiming.

**Method:** Transform target to bone space, clamp yaw/pitch, damp rotation.

**Verification:** Behind target, singular directions, joint limits.

**Research anchors:** S24. **Status:** REFERENCE_CANDIDATE.

## ALG-37-09 — Viseme coarticulation smoothing

**Use when:** Dialogue mouth animation.

**Method:** Map timed phonemes to blend weights with overlap and bounded interpolation.

**Verification:** Check silence, fast syllables, lip closure and audio sync.

**Research anchors:** S24. **Status:** REFERENCE_CANDIDATE.

## ALG-37-10 — Spring chain secondary motion

**Use when:** Tails, hair and flexible accessories.

**Method:** Simulate damped joint constraints using bounded timestep and colliders if required.

**Verification:** No drift at rest, stable extreme motion and target frame rates.

**Research anchors:** S24. **Status:** REFERENCE_CANDIDATE.
