# Geometry and spatial queries

All entries are reference candidates. Verify the method-specific primary source and installed Unity APIs before implementation. Use only when the game requires the capability. See [research sources](sources.md).

## ALG-39-01 — Sutherland-Hodgman polygon clipping

**Use when:** Convex clip boundary and decals.

**Method:** Iterate clip edges, preserve inside vertices and intersections.

**Verification:** Inside/outside, touching edges, winding and degenerate input.

**Research anchors:** S59. **Status:** REFERENCE_CANDIDATE.

## ALG-39-02 — Ear clipping triangulation

**Use when:** Simple polygon mesh construction.

**Method:** Remove convex ears containing no other polygon vertex until triangle remainder.

**Verification:** Area conservation, concave simple polygons; reject self-intersections.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-39-03 — Monotone chain convex hull

**Use when:** Boundary and collider simplification.

**Method:** Sort points, build lower and upper hull using orientation test.

**Verification:** Collinear/duplicate points, all points inside or on hull.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-39-04 — Douglas-Peucker simplification

**Use when:** Paths and outlines.

**Method:** Recursively keep point with greatest distance to segment beyond tolerance.

**Verification:** Maximum deviation and closed-path behavior; preserve mandatory landmarks.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-39-05 — Moller-Trumbore intersection

**Use when:** Custom ray-triangle queries.

**Method:** Solve barycentric intersection and reject outside triangle/negative ray parameter.

**Verification:** Parallel, edges, backface policy and reference Physics.Raycast.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-39-06 — Slab ray-AABB intersection

**Use when:** Spatial query baseline.

**Method:** Intersect per-axis t interval; handle zero directions separately.

**Verification:** Inside origin, parallel axis and grazing intersection.

**Research anchors:** S17. **Status:** REFERENCE_CANDIDATE.

## ALG-39-07 — Barycentric interpolation

**Use when:** Surface point mapping.

**Method:** Compute weights in triangle plane and interpolate attributes.

**Verification:** Vertices, centroid, outside and degenerate triangle.

**Research anchors:** S64. **Status:** REFERENCE_CANDIDATE.

## ALG-39-08 — Marching tetrahedra

**Use when:** Isosurface extraction with simple cases.

**Method:** Split each cube consistently into tetrahedra and interpolate sign-changing edges.

**Verification:** No cracks across shared faces; validate normals and degenerate triangles.

**Research anchors:** S22. **Status:** REFERENCE_CANDIDATE.

## ALG-39-09 — Signed distance transform with separable passes

**Use when:** 2D map clearance and outlines.

**Method:** Compute nearest feature distance using lower envelopes of parabolas per axis.

**Verification:** Compare brute-force Euclidean distances on small masks.

**Research anchors:** S59. **Status:** REFERENCE_CANDIDATE.

## ALG-39-10 — Swept sphere collision approximation

**Use when:** Fast moving rounded projectile or camera.

**Method:** Cast sphere along segment and resolve first hit before displacement.

**Verification:** Thin barriers, initial overlap, trigger policy and same-frame contacts.

**Research anchors:** S17. **Status:** REFERENCE_CANDIDATE.
