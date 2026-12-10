# Rendering, audio and timing

All entries are reference candidates. Verify the method-specific primary source and installed Unity APIs before implementation. Use only when the game requires the capability. See [research sources](sources.md).

## ALG-38-01 — Gerstner waves

**Use when:** Stylized ocean surface.

**Method:** Sum directional waves with vertical and horizontal displacement, analytic normals.

**Verification:** Seam continuity, steepness bounds and visual/physics agreement.

**Research anchors:** S22, S55. **Status:** REFERENCE_CANDIDATE.

## ALG-38-02 — FFT ocean spectrum

**Use when:** Large spectral ocean.

**Method:** Generate conjugate-symmetric frequency spectrum, evolve phase, inverse FFT to surface.

**Verification:** Real output, periodic tile, aliasing, deterministic seed.

**Research anchors:** S55. **Status:** REFERENCE_CANDIDATE.

## ALG-38-03 — Rayleigh-Mie scattering

**Use when:** Atmospheric sky shading.

**Method:** Integrate wavelength-dependent scattering along view and light paths or use LUT.

**Verification:** Sunset/high sun reference and energy bounds; compare GPU budget.

**Research anchors:** S55. **Status:** REFERENCE_CANDIDATE.

## ALG-38-04 — Froxel volume integration

**Use when:** Volumetric light and fog.

**Method:** Discretize view-space volume, accumulate transmittance and scattering front to back.

**Verification:** No negative transmittance; camera motion and depth discontinuities.

**Research anchors:** S55. **Status:** REFERENCE_CANDIDATE.

## ALG-38-05 — Jump flooding distance field

**Use when:** GPU approximation for outlines and distance.

**Method:** Propagate nearest seed coordinates in decreasing jump sizes.

**Verification:** Compare exact small grids and edge error; check seed-free input.

**Research anchors:** S55. **Status:** REFERENCE_CANDIDATE.

## ALG-38-06 — Convolution reverb

**Use when:** Impulse-response acoustic simulation.

**Method:** Convolve dry signal with authorized room IR using partitioned FFT if needed.

**Verification:** Impulse reproduces IR; tail, latency and clipping test.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-38-07 — Equal-power crossfade

**Use when:** Music transitions and ambience loops.

**Method:** Use sine/cosine gain curves over transition; schedule on audio clock.

**Verification:** Silence, correlated signals peak check, no audible seam.

**Research anchors:** S65. **Status:** REFERENCE_CANDIDATE.

## ALG-38-08 — Sample-accurate DSP scheduling

**Use when:** Rhythm game and music.

**Method:** Schedule clips on dspTime; derive song position from scheduled start and calibrated input.

**Verification:** Known click chart, pause/resume, buffer changes and drift.

**Research anchors:** S65. **Status:** REFERENCE_CANDIDATE.

## ALG-38-09 — RMS envelope follower

**Use when:** Reactive audio and VFX.

**Method:** Estimate smoothed squared amplitude with attack/release coefficients.

**Verification:** Step input, silence and clipping; consistent sample-rate response.

**Research anchors:** S65. **Status:** REFERENCE_CANDIDATE.

## ALG-38-10 — Spectral flux onset detection

**Use when:** Beat visualization or chart assistance.

**Method:** Window signal, FFT, sum positive spectral changes, adaptive peak threshold.

**Verification:** Compare annotated onsets, noise false positives and latency.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-38-11 — Voice priority virtualization

**Use when:** Audio CPU and voice budget.

**Method:** Rank audible sources by importance, distance and hysteresis; preserve timeline for virtualized voices.

**Verification:** Critical feedback never stolen; compare load and transition clicks.

**Research anchors:** S65. **Status:** REFERENCE_CANDIDATE.

## ALG-38-12 — Distance-based particle emission

**Use when:** Trails independent of frame rate.

**Method:** Accumulate traveled distance and emit at fixed spacing with interpolation.

**Verification:** Same trail density at slow/fast motion and different fps.

**Research anchors:** S55. **Status:** REFERENCE_CANDIDATE.
