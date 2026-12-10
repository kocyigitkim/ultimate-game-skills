# Asset search, retrieval and acquisition

Domain reference IDs: S39, S40, S41, S42, S43, S44 in [source registry](sources.md). Use [algorithm discovery](algorithm-discovery.md) to verify the exact method before implementation. These are original summaries and candidate tests, not pre-tested code. Use Unity-native solutions first. Define concrete numerical tolerances, complexity and target budgets before production.

## ALG-18-01 — Facet filtering
- **Select:** Search by platform and asset kind.
- **Apply:** Apply hard rights, format, price, rig, size and style constraints before rank scoring.
- **Verify:** Inject incompatible formats and unknown rights; ensure exclusion before download.

## ALG-18-02 — Query expansion
- **Select:** Sparse search results.
- **Apply:** Generate category synonyms, material, art style and format variants from the requirement; retain each query and result URL.
- **Verify:** Compare recall of known relevant assets with baseline query; reject unrelated expansion.

## ALG-18-03 — BM25 retrieval
- **Select:** Large authorized local metadata library.
- **Apply:** Index title, tags and descriptions; rank by term rarity and length-normalized frequency.
- **Verify:** Use labeled queries and compare precision at K with exact keyword matching.

## ALG-18-04 — Reciprocal rank fusion
- **Select:** Multiple authorized asset indexes.
- **Apply:** Merge ranked candidate lists by sum of 1/(k+rank); deduplicate stable asset IDs before selection.
- **Verify:** Shuffle provider ordering; confirm stable ranking and known candidate retrieval.

## ALG-18-05 — Semantic embedding retrieval
- **Select:** Rights-permitted asset index.
- **Apply:** Embed permitted text or images using approved local model; retrieve nearest neighbors by cosine similarity; retain exact source metadata.
- **Verify:** Evaluate labeled queries, domain mismatch and false visual matches; do not embed prohibited inputs.

## ALG-18-06 — Perceptual image hashing
- **Select:** Near-duplicate candidate images.
- **Apply:** Compute pHash or dHash on permitted images; compare Hamming distance; inspect threshold matches.
- **Verify:** Use resized, cropped, recolored and distinct fixtures; ensure no automatic destructive merge.

## ALG-18-07 — Canonical identity resolution
- **Select:** Same asset listed in several sources.
- **Apply:** Normalize provider ID, author, source URL and file hash; retain separate licenses and versions.
- **Verify:** Cross-list duplicate fixture and conflicting license fixture; preserve both provenance records.

## ALG-18-08 — Pareto candidate pruning
- **Select:** Several feasible asset candidates.
- **Apply:** Discard candidates dominated on cost, runtime budget, visual fit and integration effort; retain tradeoffs.
- **Verify:** Construct dominated and non-dominated cases; verify hard constraints cannot be traded away.

## ALG-18-09 — Weighted asset ranking
- **Select:** Choose among feasible assets.
- **Apply:** Normalize measured style, technical, quality, completeness, cost and effort scores; record weights and evidence; penalize unknowns.
- **Verify:** Use sensitivity analysis and tie-break fixtures; license hard failure always blocks.

## ALG-18-10 — Maximal marginal relevance
- **Select:** Varied prop or environment search.
- **Apply:** Select candidates balancing relevance with dissimilarity to chosen assets; use authorized metadata or local features.
- **Verify:** Measure duplicate rate and art DNA deviation on fixed queries.

## ALG-18-11 — Set cover asset pack selection
- **Select:** Minimize overlapping packs.
- **Apply:** Represent needed assets as requirements and candidate packs as coverage sets; use greedy cost-per-new-coverage or small exact solver.
- **Verify:** Compare greedy output against exhaustive tiny fixture; account for licensing and unused content.

## ALG-18-12 — Bipartite matching
- **Select:** Assign assets to slots.
- **Apply:** Build compatibility edges and scores; use matching to satisfy unique roles without duplicates unless reuse allowed.
- **Verify:** Test impossible assignments, shared slots and deterministic tie-breaking.

## ALG-18-13 — Budgeted knapsack acquisition
- **Select:** Limited authorized budget.
- **Apply:** Choose feasible candidates by marginal coverage and benefit under total cost; use dynamic programming or bounded greedy.
- **Verify:** Check budget never exceeded and compare small instances to exhaustive optimum.

## ALG-18-14 — Negative result cache
- **Select:** Repeated failed searches.
- **Apply:** Cache provider/query/status with expiry; retry only on changed constraints or expired cache.
- **Verify:** Simulate outage and expired cache; ensure stale miss never permanently blocks search.

## ALG-18-15 — Checksum-verified download
- **Select:** Authorized remote acquisition.
- **Apply:** Stage downloads, verify format magic, size and hash, preserve origin and move atomically after QC.
- **Verify:** Corrupt, truncated and unexpected file fixtures; never import failed files.

## ALG-18-16 — License rule matching
- **Select:** Commercial or redistributable target.
- **Apply:** Classify exact terms and requested use, attribution, derivatives, distribution and AI-input rights separately; unknown is a hard gate.
- **Verify:** Run CC0, CC-BY, NC, custom and conflicting metadata fixtures; no assumed grant.
