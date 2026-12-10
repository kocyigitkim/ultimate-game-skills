# Audio, VFX and feedback

Domain reference IDs: S08, S16, S27, S32 in [source registry](sources.md). Read [algorithm discovery](algorithm-discovery.md) before implementation. Select only applicable methods. For each chosen method define actual Unity version, data, edge cases, complexity and performance budget, acceptance tolerances and fallback. These are original implementation summaries and candidate test strategies, not pre-tested code.

## ALG-11-01 — Particle emission and lifetime
- **Select:** Fire, dust and impacts.
- **Apply:** Emit bounded particle counts over time or bursts; integrate lifetime and curves; pool systems.
- **Verify:** Emission count, cleanup, pause, overdraw and memory.

## ALG-11-02 — Billboard sprite particles
- **Select:** 2D/3D effects.
- **Apply:** Align quad to camera or velocity; select atlas frame by normalized age.
- **Verify:** Camera angles, alpha edges, animation timing and batching.

## ALG-11-03 — Trail generation
- **Select:** Motion streaks and effects.
- **Apply:** Sample positions by distance/time; age segments; bound vertices and reset on reuse.
- **Verify:** Teleport, stationary actor, UV continuity and no stale trail.

## ALG-11-04 — Procedural pixel VFX
- **Select:** Pixel art effects.
- **Apply:** Simulate seeded particles and draw pixel-aligned frames; export sprite sheets if desired.
- **Verify:** Frame sizes, palette, loop seam, preview in Unity.

## ALG-11-05 — Hit stop
- **Select:** Combat impact feel.
- **Apply:** Temporarily pause appropriate gameplay/animation clocks; preserve UI/input and restore exact timing.
- **Verify:** Nested hit stop, pause interaction, no stuck timeScale.

## ALG-11-06 — Camera impulse
- **Select:** Action feedback.
- **Apply:** Apply bounded transient amplitude envelope, decay and user reduction setting.
- **Verify:** Repeated impacts, camera clipping, accessibility disable.

## ALG-11-07 — Audio attenuation
- **Select:** Spatial sound.
- **Apply:** Configure AudioSource distance/rolloff and mixer; verify listener and occlusion policy.
- **Verify:** Near/far, multiple sources, directional cues and volume bounds.

## ALG-11-08 — Audio pooling
- **Select:** Repeated SFX.
- **Apply:** Reuse sources, reset clip/volume/pitch/spatial settings and lifetime.
- **Verify:** No clipped playback, stale clip, voice limit and allocation.

## ALG-11-09 — Loop crossfade
- **Select:** Seamless ambient audio.
- **Apply:** Trim/align loop points or overlap with envelope; verify phase/level.
- **Verify:** Loop seam, repeated cycles, no click or drift.

## ALG-11-10 — Dynamic music layering
- **Select:** Adaptive soundtrack.
- **Apply:** Blend stems at musical beat/bar boundaries, synchronize transport.
- **Verify:** Transitions, pause/resume, tempo, no phase mismatch.

## ALG-11-11 — Audio ducking
- **Select:** Dialogue clarity.
- **Apply:** Apply mixer sidechain or controlled envelope to music/SFX; restore on completion.
- **Verify:** Dialogue overlap, no excessive attenuation, recover after cancel.

