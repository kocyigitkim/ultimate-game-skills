# Logistics, scheduling and economy

Domain references: S60 in [source registry](sources.md). These are candidate methods, not tested implementations. Verify the exact primary method and installed Unity version with [algorithm discovery](algorithm-discovery.md). Use the simplest applicable method.

## ALG-30-01 — Nearest-neighbor TSP heuristic
- **Select:** Small routing game baseline
- **Apply:** Start from depot; greedily choose lowest-cost unvisited feasible stop; close route
- **Verify:** Verify every stop visited exactly once; compare against brute force on small cases

## ALG-30-02 — Two-opt route improvement
- **Select:** Improve route distance
- **Apply:** Reverse subsegments when total cost improves while preserving required constraints
- **Verify:** Verify route legality and nonincreasing objective on fixed inputs

## ALG-30-03 — Capacitated vehicle routing
- **Select:** Delivery simulation
- **Apply:** Allocate stops and routes under capacity; use bounded heuristic or authorized solver
- **Verify:** Every required delivery assigned or explicitly infeasible; check capacity and depot constraints

## ALG-30-04 — Time-window routing
- **Select:** Delivery deadlines
- **Apply:** Track arrival, waiting, service and travel time; reject infeasible insertions
- **Verify:** Known feasible/infeasible fixtures and windows at exact boundaries

## ALG-30-05 — Job-shop scheduling
- **Select:** Factory machine tasks
- **Apply:** Schedule precedence-constrained operations on exclusive machines; minimize declared objective
- **Verify:** No overlaps on machine, all precedences met, compare small exhaustive solution

## ALG-30-06 — Earliest-deadline-first dispatch
- **Select:** Time-critical simulated jobs
- **Apply:** Choose ready job with earliest deadline; define preemption and stable ties
- **Verify:** Test simultaneous deadlines, starvation and infeasible load reporting

## ALG-30-07 — FIFO service queue
- **Select:** Customer and service simulation
- **Apply:** Queue arrivals and release in order as server becomes available; model service events
- **Verify:** Verify order, no lost jobs, capacity and wait time under controlled arrivals

## ALG-30-08 — Priority queue event calendar
- **Select:** Discrete-event world simulation
- **Apply:** Schedule events by simulated timestamp and stable sequence; pop next and advance simulated time
- **Verify:** Check deterministic ties, cancellation, no backwards time, event conservation

## ALG-30-09 — Topological task scheduling
- **Select:** Crafting and production DAG
- **Apply:** Compute ready tasks from zero unmet dependencies; detect cycles and propagate completion
- **Verify:** Test cycles, branching dependencies and no early execution

## ALG-30-10 — Capacity-constrained assignment
- **Select:** Workers, storage, service allocation
- **Apply:** Assign resources using bounded matching/constraint search respecting eligibility and capacity
- **Verify:** Verify resource conservation, eligibility, infeasibility and objective against small exhaustive cases
