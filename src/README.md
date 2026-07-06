# Gear Wars — Engine-Agnostic Combat Core

Pure, deterministic simulation core for the 1v1 physics-combat game *Gear Wars*.
Players assemble, launch, steer, and damage modular industrial gears; this core
owns the **authoritative combat state**. Presentation (Unity or otherwise),
networking, and telemetry sit on top and never leak into this code.

> **No engine references.** There is no `UnityEngine` (or any engine) dependency
> anywhere in `src`. All math uses a local `Vector2D` (double precision) so the
> core is portable and deterministic across platforms.

## Layout

```
src/
  GearWars.sln
  GearWars.Domain/        Immutable value types, IDs, enums, commands, events.
                          Zero dependencies.
  GearWars.Simulation/    Combat rules. Depends on Domain ONLY.
  GearWars.Tests/         xUnit tests. References Domain + Simulation.
  README.md
```

### `GearWars.Domain` (no dependencies)

| Type | Role |
|------|------|
| `GearId`, `SectorId` | Compact struct identifiers (`SectorId` is a byte — max 16 sectors). |
| `Vector2D` | Engine-agnostic double-precision 2D vector. |
| `CommandKind`, `SectorConditionTier`, `SimEventKind` | Enums (byte-backed). |
| `GearCommand`, `ImpactCommand` | Per-tick player and collision inputs. |
| `SimEvent` | Discrete, ordered simulation output event. |
| `Sector` | One structural sector: Integrity (0..1), Temperature, TeethRemaining, Exposure flag, plus mass/angle/radius. Compact immutable struct. |
| `KineticEnergy` | Regenerating tactical resource (Max/Current/RegenRate) with `TryConsume`, `ConsumeClamped`, `Regen(dt, scale)`. |
| `MaterialProfile` | **Data-driven** thermal + damage curves. No real-world constants baked in. |
| `BuildBudget` / `BuildCost` / `BuildValidationResult` | Ranked-build budget rules. |
| `GearSimulationState` | Whole-gear authoritative state; sectors held in an inline fixed buffer (8..16) so the state is an allocation-free value type. |

### `GearWars.Simulation` (depends on Domain only)

| Type | Role |
|------|------|
| `ThermalSystem` | Pure friction-heat step `ΔQ = η·μ·Fn·|vt|·Δt` + self-dissipation + environmental exchange, clamped to the material curve. Also computes the KE regen scale (slows when overheated/grinding). |
| `SectorDamageSystem` | Pure, order-stable impact damage from effective impulse/energy, attack angle, and sector condition → integrity loss, tooth loss, exposure at thresholds. |
| `GearMassDistribution` | Recomputes mass, inertia, and center of mass **from surviving sectors** at controlled boundaries. Never accumulates offsets incrementally. |
| `BuildValidator` | Rejects builds that violate weight / power / heat / sector-count (8..16) budgets. |
| `SimStepConfig` | Authored per-step tuning (Δt, accels, KE costs, regen scales). |
| `SimEventSink` | Caller-owned, reusable event buffer (cleared per tick → no per-tick allocation). |
| `SimulationStep` | The deterministic fixed-tick (60 Hz, Δt = 1/60) `Advance`. |
| `GearFactory` | Setup helper to build radially symmetric gears (not hot-path). |

## Units (documented, consistent)

- **Time**: seconds. Fixed tick = 1/60 s (`SimulationStep.FixedDeltaSeconds`).
- **Angles**: **radians** everywhere (sector angle, orientation, attack angle).
  A positive steer magnitude increases orientation (counter-clockwise).
- **Position**: meters. **Velocity**: m/s. **Angular velocity**: rad/s.
- **Mass**: kg. **Inertia**: kg·m² (about the hub). **Impulse**: kg·m/s.
- **Temperature**: authored "thermal units" (TU) — an abstract, tunable scale, so
  designers are not tied to any real-world unit.
- **Integrity**: dimensionless 0..1. **Kinetic energy**: abstract KE units.

## Determinism & performance

- No wall-clock reads, no unseeded RNG, no `System.Linq` anywhere in the step.
- The per-tick path operates on structs by `ref`; sectors live in an
  `[InlineArray]` buffer, so `Advance` allocates nothing on the state path.
- Events go into a caller-reused `SimEventSink`.
- Deterministic ordering: player command → impacts (in supplied order) → thermal
  → overheat transitions → mass recompute (only if geometry changed) → integrate
  motion & regen. Identical inputs yield identical state and identical event feed
  (asserted by `Determinism_SameInputsProduceIdenticalStateTwice`).

## Mapping to the design doc

| Design doc concept | Code |
|--------------------|------|
| 8–16 authoritative structural sectors; teeth are visual-only | `Sector` (byte tooth *count* only), `GearSimulationState` (8..16). |
| Kinetic Energy: rapidly regenerating shared resource; regen slows when overheated/grinding | `KineticEnergy` + `ThermalSystem.RegenScale`. |
| Localized structural failure changes handling mid-fight | `SectorDamageSystem` + `GearMassDistribution` (COM shifts as sectors die). |
| Exposure allows direct core damage | `Sector.Exposed`, `SectorExposed` event. |
| Build budgets (weight/power/heat) validated server-side | `BuildValidator`, `BuildBudget`. |
| Sector integrity/temperature deltas and exposure events for HUD/net | `SimEvent` feed. |
| 60 FPS baseline; authoritative sector state, presentation layered on top | `SimulationStep` at 60 Hz; no engine types. |

## Build & test

Requires the .NET 10 SDK.

```bash
cd src
dotnet build GearWars.sln
dotnet test  GearWars.sln
```

Current status: **build succeeds, all tests pass** (41 tests).

### What the tests cover

- **Golden scenario** — a fixed command + impact sequence asserts the end state
  and the ordered event feed (tooth loss → exposure → destruction → mass recompute).
- **Property/invariant tests** — integrity never negative; temperature always
  within the material's bounded curve; mass & inertia positive and finite; builds
  that violate weight/power/heat/sector-count budgets are rejected. Includes a
  5,000-tick seeded fuzz run (the seed only *generates inputs* — the sim itself
  uses no RNG).
- **Determinism / collision-order** — the same inputs produce byte-identical
  state and event sequences across two independent runs.
