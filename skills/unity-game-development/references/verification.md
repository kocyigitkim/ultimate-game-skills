# Verification, autonomous play and repair

## Test design

Create requirement-to-test mapping before implementation. For each critical feature use positive, negative, boundary, recovery and regression cases. Record fixture, exact preconditions, normal input, expected state and timing, tolerance, test environment, seed and evidence. Use independent oracles (known answers, conservation, invariants, reference solver, visual baseline, event contract). Avoid testing only object existence or self-confirming expected values computed by the same implementation. Treat skipped, empty, flaky and timed-out tests as not passed. Run EditMode for pure logic and serialization; PlayMode for scene/physics/input behavior; standalone packaged Player for installation and end-to-end. Check logs and XML. Build success alone is insufficient.

## Playtest loop

- Scripted player for deterministic core scenarios; state-aware player for broad exploration using safe test-only instrumentation; vision-based player for black-box UI and wayfinding; adversarial player for random, rapid, unusual input and state sequences; learning-based player (ML-Agents) only when justified by search complexity. Record distinct profiles and permissions. An AI bot is not a human.
- Execute a normal input action, observe previous and next frames/states, verify elapsed game time and frame counters progress, record evidence. Do not use teleport, invincibility or direct quest completion to certify a normal playthrough. Test-only setup shortcuts are permitted for isolated fixtures and must be declared. Use actual graphical build for visuals; no `-nographics` proof.
- Test all required scenes, transitions, endings and mechanics. For endless games define representative cycle/soak criteria. Cover tutorial, win/loss, retry, pause, save/load, settings, exit, invalid input, interruption, missing resources, corrupted save, network failures where applicable. Use multiple seeds, input devices, frame rates and hardware as scoped. Track coverage by requirement, states, edges, levels, content, mechanic, input, error recovery and target device. Use explicit denominator. Do not claim all possible game states covered.
- Capture input trace, seed, exact version, physics step, state snapshots, logs, screenshot/video and failure oracle. Replay on same target with tolerances; Unity physics may vary across platforms, so record snapshots, not just inputs. Re-run known failing trace after fix. Keep private data out of logs.

## Test strength

Use mutation testing or controlled fault injection in a temporary copy for high-risk rules: disable damage, reverse comparison, remove collider, fail save, duplicate reward, omit transition. Verify the relevant test fails. Revert the mutation and verify baseline passes. Report surviving, equivalent and untested mutants separately. For stochastic behavior run fixed regression and held-out seeds, report distributions and confidence where suitable. Use property-based invariants and metamorphic checks; fuzz with bounded actions. For flaky cases repeat independently, diagnose race/timing, do not erase failed evidence.

## Visual/audio QA

Capture known camera/pose/time, compare against approved image baseline using pixel difference/SSIM with platform-specific tolerances, then separately review semantics: readability, art DNA, animation, clipping, camera, VFX, audio/visual timing. Use video for temporal issues. Never silently rebaseline broken render. Check UI aspect ratios, safe areas, keyboard/gamepad focus, contrast, text size and clipping. Test remapping, subtitles, motion reduction and photosensitivity where applicable; human accessibility review remains distinct.

## Defects and evidence

P0 blocker: startup failure, loss of critical data, security critical. P1 critical: crash, progression blocker, essential function failure. P2 major: material defect in required experience. P3 minor and P4 cosmetic: may be accepted only under documented criteria. No P0/P1 or unapproved release-blocking P2. Log exact reproduction, expected/actual, seed, environment, commit, evidence, root cause, fix, regression and closure reviewer. Never delete failing tests to pass. Follow Detect -> Reproduce -> Diagnose -> Fix -> Retest -> Regression -> Review -> Close. Keep unresolved defects and limitations visible.
