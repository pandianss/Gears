# Phase 0 Backlog — "Combat Proof"

Working backlog for the offline gray-box combat proof. Scope is **2 gears, 5
actions, sectors, heat, fracture, one arena, bots** — no networking, economy, or
content. Definition of done is **Gate A** (players replay with no external
rewards) and **Gate B** (players accurately explain outcomes). See
[`PHASE0_PLAN.md`](PHASE0_PLAN.md) for the 12-week schedule.

Check items off as they land. Group order roughly follows the sprint blocks.

## Controls & Input

- [ ] Touch input layer: capture drag/flick with position, velocity, and timestamps.
- [ ] Steering model: map drag/flick to gear heading and thrust with momentum.
- [ ] Drift/inertia tuning exposed as data values (not hard-coded constants).
- [ ] Action trigger inputs for all 5 actions, gated on available kinetic energy.
- [ ] Input dead-zones and tap-vs-drag disambiguation.
- [ ] Follow camera: 2.5D framing with dead-zone and look-ahead.
- [ ] Camera reactions on impact (subtle shake) without inducing motion sickness.

## Simulation Core (`src/GearWars.Simulation`, `src/GearWars.Domain`)

- [ ] Fixed-timestep tick loop, deterministic and rendering-independent.
- [ ] Gear entity: position, velocity, heading, kinetic energy, sectors, core state.
- [ ] Kinetic-energy model: build on movement, spend on actions.
- [ ] Collision & impact resolution on the 2D authoritative plane.
- [ ] Five action definitions driven by data (cost, effect, cooldown).
- [ ] Match rules: 3 cores per gear, win by destroying 2 of 3.
- [ ] Single arena definition (bounds, spawn points, obstacles if any).
- [ ] Server-shaped API: inputs-in / state-out, no Unity dependency.
- [ ] Snapshot serialize/deserialize of full sim state.
- [ ] Deterministic replay from recorded inputs (byte-identical outcomes).

## Damage & Heat

- [ ] Per-sector integrity (HP) model on each gear body.
- [ ] Sector fracture state and transition (intact → damaged → broken).
- [ ] Core exposure when a covering sector fractures.
- [ ] Core-kill resolution on a hit to an exposed core.
- [ ] Heat accumulation from actions and impacts.
- [ ] Overheat penalty (e.g. locked actions / reduced control) and venting/cooldown.
- [ ] Wobble/instability state driven by damage and heat.
- [ ] Damage & heat tuning data pass for decisive-but-fair exchanges.

## UI & Readability

- [ ] Sector integrity ring/indicator per gear.
- [ ] Heat gauge with overheat warning state.
- [ ] Core exposure warning cue.
- [ ] Causal callouts: damage source / what caused a fracture or kill.
- [ ] Action-ready / kinetic-energy availability indicator.
- [ ] Impact feedback: hit-stop, flash, VFX legible on a small screen.
- [ ] Match state HUD: cores remaining (2-of-3), match timer (~75–120s).
- [ ] Distinct gray-box read per gear/archetype (silhouette, facing).

## Bots

- [ ] Basic bot that steers, builds energy, and uses actions.
- [ ] Bot targeting: seek opponent, aim at damaged sectors / exposed cores.
- [ ] Difficulty/aggression parameters exposed as data.
- [ ] Per-archetype bot scenarios exercising each intended playstyle.
- [ ] Bot-vs-bot headless sweeps for balance checking.

## Builds & Archetypes

- [ ] Define five archetypes with distinct stat/action profiles.
- [ ] Shared cost-budget system so archetypes trade off (offense/integrity/heat).
- [ ] Data-driven archetype loading (no code change to add/tune one).
- [ ] Sandbox mode: hot-swap archetypes and edit budgets live, reset arena.
- [ ] Balance pass ensuring no archetype dominates all matchups.

## Test & CI

- [ ] `dotnet build` and `dotnet test` green for `src/`.
- [ ] Unit tests for domain rules (sectors, heat, core-kill, match win condition).
- [ ] Determinism test: identical inputs produce identical snapshots.
- [ ] Replay-regression test harness from recorded input logs.
- [ ] CI workflow running build + tests on every push.
- [ ] 60 FPS performance check on the mid-range Android reference device.
- [ ] Latency prototype: client-side prediction + reconciliation validated.
- [ ] Gate A / Gate B playtest instrumentation and report template.
