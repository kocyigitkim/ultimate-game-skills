# Asset import and runtime quality

Domain references: S62 in [source registry](sources.md). These are candidate methods, not tested implementations. Verify the exact primary method and installed Unity version with [algorithm discovery](algorithm-discovery.md). Use the simplest applicable method.

## ALG-32-01 — Versioned import policy
- **Select:** Repeatable Unity import
- **Apply:** Select import settings by asset role and target; increment policy version when changed; reimport affected assets
- **Verify:** Compare repeated imports, settings and asset references; verify scoped reimport

## ALG-32-02 — Import budget classification
- **Select:** Texture and mesh memory
- **Apply:** Classify by role and platform; compare importer dimensions, format, mesh stats and estimated memory against policy
- **Verify:** Known over-budget fixture must fail; profile actual Player memory separately

## ALG-32-03 — GUID reference graph audit
- **Select:** Missing Unity asset references
- **Apply:** Build dependency graph using Unity asset database and serialized references; detect missing assets and unexpected cycles
- **Verify:** Delete a referenced test asset in isolated fixture; confirm detection and no false pass

## ALG-32-04 — Prefab component contract validation
- **Select:** Gameplay prefab integrity
- **Apply:** Define required component types and serialized fields per asset role; inspect prefab and instantiated object
- **Verify:** Test missing script, null binding, disabled required component and valid prefab

## ALG-32-05 — Import idempotence check
- **Select:** Stable asset pipeline
- **Apply:** Import identical source twice with pinned settings; compare relevant metadata and functional output, not arbitrary timestamp
- **Verify:** Verify repeated import, source change and version change cases

## ALG-32-06 — Asset dependency closure
- **Select:** Release content completeness
- **Apply:** Resolve references from build scenes and required dynamically loaded asset catalogs; check existence and rights
- **Verify:** Missing indirect asset fixture; addressable/runtime-loaded content exercised in Player

## ALG-32-07 — Runtime memory residency sweep
- **Select:** Unused asset and streaming analysis
- **Apply:** Measure baseline and scene transitions in actual Player; distinguish referenced, cached and releasable objects
- **Verify:** Repeated load/unload, bounded retained memory, correct asset reload

## ALG-32-08 — Build inclusion allowlist
- **Select:** Release asset hygiene
- **Apply:** Compare included content and build report against expected deliverables; flag debug, test or forbidden resources
- **Verify:** Inject test-only asset in fixture and verify detection; check dynamic content separately

## ALG-32-09 — Multi-angle render acceptance
- **Select:** 3D asset visual validation
- **Apply:** Render a fixed camera orbit with consistent lighting and target materials; inspect representative angles and contact views
- **Verify:** Detect missing textures, seams, asymmetry and floating components; record images and review

## ALG-32-10 — Reference asset regression capture
- **Select:** Style and shader stability
- **Apply:** Capture approved golden asset in repeatable camera/light scene; compare against toleranced baseline and semantic review
- **Verify:** Intentional material and lighting change triggers review; platform-specific baselines
