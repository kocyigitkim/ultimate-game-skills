# Platform profiles

Select actual target devices and runtime versions. Install only authorized Unity modules. Verify current requirements from the platform vendor. Define min-spec frame, memory, loading and control budgets before implementation. Missing SDK/device or external certification remains BLOCKED/NOT_RUN, never PASS.

| ID | Target | Implementation | Required verification |
|---|---|---|---|
| PLT-01 | Windows | Keyboard, mouse, controller; DirectX/Vulkan where supported | Representative min-spec PC, graphics settings, clean install, focus loss, window/fullscreen, crash logs |
| PLT-02 | macOS | Metal, keyboard/controller, Apple Silicon or required architecture | Actual Mac target, package launch, signing/notarization when required, graphics performance |
| PLT-03 | Linux | Supported graphics APIs, distribution dependencies, input | Representative distro/driver, clean package, permissions, audio and controller |
| PLT-04 | Steam Deck | Linux or Proton compatibility; gamepad and handheld display | Actual device or explicitly qualified substitute, UI size, suspend/resume, performance, battery/thermal |
| PLT-05 | Android | Touch, safe areas, graphics tiers and app lifecycle | Physical device matrix, thermal, memory, interrupts, suspend/resume, signed package |
| PLT-06 | iOS | Touch, Metal, safe areas, signing and lifecycle | Physical iPhone/iPad targets, thermal, memory, permission prompts, signed package |
| PLT-07 | Web | Unity Web build, browser capabilities, memory and loading | Supported browser matrix, audio unlock, focus, storage limits, load time, offline behavior if promised |
| PLT-08 | PlayStation | Authorized SDK, platform requirements and controller | Authorized devkit and SDK; no certification claim without external platform checks |
| PLT-09 | Xbox | Authorized SDK, platform requirements and controller | Authorized devkit and SDK; no certification claim without external platform checks |
| PLT-10 | Nintendo | Authorized SDK, handheld/docked targets and controller | Authorized devkit and SDK; no certification claim without external platform checks |
| PLT-11 | VR | XR provider, tracked inputs, stereo rendering and comfort | Actual headset, tracking loss, recentering, comfort, frame time, boundary and locomotion |
| PLT-12 | AR | AR Foundation or compatible provider, tracking and anchors | Actual device, tracking loss, scale, surfaces, occlusion, permission handling |
| PLT-13 | Mixed reality | Provider-specific spatial mesh, anchors, interaction and safety boundaries | Actual headset, tracking, environment changes, spatial UI, accessibility and comfort |
| PLT-14 | Dedicated server | Headless build, authority, persistence, logs and deployment | Multiple real clients, packet loss/jitter, reconnect, load, graceful shutdown, security |
