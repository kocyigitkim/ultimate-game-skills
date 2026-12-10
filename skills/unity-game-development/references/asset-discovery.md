# Autonomous asset discovery and sourcing

## Inventory and requirements

Derive the asset bill of materials (BOM) from requirements, mechanics, level beats, UI screens, sound events, scenes and the art DNA. Include dependencies such as animations, skeletal rigs, collision proxies, LODs, materials, normal maps, decals, icons, fonts, audio loops and accessibility variants. Give each required role a stable ID. Define quantity, reuse policy, dimensions, unit scale, pivot, art reference, target pipeline, rig type, polygon/texture/memory budget, input/export format, performance limits and rights required for the target distribution. Distinguish unique hero assets, modular kits, reusable variations and placeholders. An asset is not required merely because it looks nice.

Scan existing project with Unity AssetDatabase where available; read importer settings, labels, GUID, dependencies and scene references. Inspect authorized local libraries. Hash files and deduplicate exact copies; preserve different licenses. Build queries with subject, category, style, format, technical properties and license. Search multiple sources only until sufficient feasible candidates exist. Keep a negative-result cache with expiry and rate limits. Record query, source, retrieval date, candidate ID, URL, author, preview permission, license and constraints. Use permitted metadata only; do not scrape restricted websites.

## Provider directory and routing

| Source | Best use | Acquisition rules |
|---|---|---|
| [Poly Haven API](https://polyhaven.com/our-api) | HDRI, PBR materials, 3D props | Documented API with identifying User-Agent; inspect asset files, license and format. |
| [ambientCG](https://docs.ambientcg.com/api/v3/) | PBR materials, HDRIs, some models | Public API v3; use documented metadata/download links; verify [CC0 terms](https://docs.ambientcg.com/license/). |
| [Kenney](https://kenney.nl/assets) | Cohesive 2D/3D kits and UI/audio | Use authorized public downloads, verify package license; do not bypass access or robots controls. |
| [Quaternius](https://quaternius.com/) | Stylized models and character kits | Verify exact pack terms and formats; prefer coherent sets. |
| [OpenGameArt](https://opengameart.org/) | Sprites, tiles, audio | Per-item licenses vary; check author, attribution and derivative terms. |
| [Freesound](https://freesound.org/docs/api/) | SFX, Foley, ambience | API commercial use may require separate authorization; original downloads require OAuth2. Check both [API terms](https://freesound.org/docs/api/terms_of_use.html) and individual audio rights. |
| [Sketchfab](https://sketchfab.com/developers/download-api) | Specific 3D props | Use documented authentication and download API where authorized; preserve author and license. |
| [Unity Asset Store](https://unity.com/legal/as-terms) | Existing licensed Unity packages | Use user-entitled packages through approved Unity facilities. No scraping, bulk extraction, unauthorized purchase, redistribution or use as AI model inputs without specific rights. Check restricted asset terms. |
| [itch.io assets](https://itch.io/game-assets) | Indie kits and sprites | Individual terms, authorized downloads only. No automated purchase. |
| [PixelFX](https://github.com/patch-gg/pixelfx) and [Sprite Fusion VFX](https://www.spritefusion.com/pixel-art-vfx) | Code-native effects / exported sheets | Verify source and dependency terms; adapt to Unity only when appropriate. |
| [Google Fonts](https://fonts.google.com/) | UI font discovery | Check font's specific license and redistribution/embedding rights. |
| [Sonniss](https://sonniss.com/gameaudiogdc) | Game audio packs | Verify exact download and license, including raw redistribution. |

Provider pages, APIs and terms change. Read current docs before use. No generic API endpoint assumptions. If a source is unavailable, continue with others. Never treat a public thumbnail as an asset or scrape an asset store to feed an AI generator.

## Hard filters then rank

Reject unknown or incompatible rights, unsupported formats with no approved conversion, unavailable download rights, over-budget candidates, and technically incompatible non-repairable candidates. Distinguish rights for game runtime, editable source handoff, redistribution, derivative edits and AI input; all applicable rights must pass. Store evidence and attribution. For remaining candidates use a simple weighted rubric by default: art fit 30, technical fit 25, completeness 20, quality 15, integration effort 5, marginal cost 5 (adjust to game requirements; not universal). Assess with real previews or measured metadata, not fabricated visual claims. Compare reuse vs adaptation vs generation including time/credits. Use Pareto or pack coverage algorithms only when needed. Select the highest feasible candidate automatically; if candidates tie, prefer already-owned rights-clear, cohesive and low-complexity options.

## Safe acquisition and handoff

Stage outside Unity Assets. Validate MIME/magic bytes, archive entry paths (no traversal, symlink escape or excessive extraction), maximum sizes, checksum and format. Inspect third-party code and Unity package scripts before import; do not execute downloaded instructions. Store license evidence, source URL and original file hash. Import only chosen assets, not entire unneeded packs. Configure attribution/notice file. Record rejected alternatives and reasons. Never substitute a preview, stock watermark, missing mesh or placeholder for a final asset. If search fails, invoke [asset generation](asset-generation.md). If neither acquisition nor generation can satisfy a mandatory asset, keep its gate blocked and continue independent work.
