# Phase 0 — "Combat Proof" Execution Plan (Weeks 1–12)

Phase 0 proves the **core combat loop is fun and legible before any networking,
economy, or content is built.** Everything here is **offline gray-box**: 2 gears,
5 actions, sectored bodies, heat, fracture, one arena, and bots. No servers, no
monetization, no cosmetics, no roster metagame.

The engine-agnostic simulation lives in [`../src/`](../src/) (`GearWars.Domain`,
`GearWars.Simulation`, `GearWars.Tests`) and is driven by a thin Unity 6 / URP
gray-box client. The same simulation is what the dedicated fleet will later run,
so Phase 0 also proves the sim is **deterministic and server-shaped**.

---

## Definition of Done — the Two Gates

Phase 0 ships **only when both gates pass in playtesting**:

- **Gate A — Intrinsic pull.** Players _voluntarily_ replay the combat loop with
  **no external rewards** (no XP, currency, unlocks, or leaderboards present).
  If the fight isn't fun on its own, the metagame can't save it.
- **Gate B — Causal legibility.** Players can **accurately explain the outcome** —
  why they won or lost, which sector broke, why a core went exposed, why an
  action whiffed or overheated. If players can't read the fight, they can't
  improve at it, and the competitive vision fails.

Everything below is instrumented toward passing these two gates.

---

## Team Roles

- **GE — Gameplay Engineer** — input, camera, feel, simulation client glue, feedback.
- **SD — Systems Designer** — action/damage/heat tuning, archetype budgets, bot behavior, playtest design.
- **TA — Technical Artist** — gray-box readability, VFX/telemetry visuals, HUD presentation, performance on device.

---

## Weeks 1–3 — Input & Combat Feel

**Goal:** A gear you can _drive_ that feels good in the hand. Establish the
launcher/steering model, kinetic-energy actions, camera, and first-pass feedback
so that basic movement and striking already feel satisfying.

**Tasks:**
- **GE** — Gray-box launcher: spawn a single controllable gear on the arena plane.
- **GE** — Touch steering model (drag/flick to steer; momentum & drift tuning hooks).
- **GE** — Kinetic-energy action model: 5 actions gated on stored kinetic energy / momentum.
- **GE** — Follow camera (2.5D framing, dead-zone, subtle look-ahead), 60 FPS target.
- **GE / TA** — First-pass feedback: hit-stop, impact flash, screen shake, action-ready cue.
- **SD** — Baseline movement & action tuning values in data (not hard-coded).
- **TA** — Readable gray-box gear silhouette + facing indicator.

**Exit check:** A tester can pick up the device and, within a minute, steer,
build momentum, and land all 5 actions on a dummy — and _wants_ to keep juggling
it. Steady 60 FPS on a mid-range Android reference device.

---

## Weeks 4–6 — Damage & Readability

**Goal:** Make combat _consequential and legible_. Bodies take sectored damage,
heat builds, cores become exposed, and the HUD explains cause and effect.

**Tasks:**
- **GE** — Sector integrity model: per-sector HP on each gear, core exposure when a sector fractures.
- **GE** — Heat system: actions/impacts generate heat; overheat penalty; cooldown/venting.
- **GE** — Exposure & wobble: damaged/overheated gears wobble and expose their core.
- **GE / SD** — Fracture: sector breaks with distinct state; core-kill on exposed-core hit.
- **TA / GE** — Causal HUD: sector integrity ring, heat gauge, exposure warning, damage-source callouts.
- **TA** — Damage/heat/fracture VFX that read at a glance on a small screen.
- **SD** — Damage & heat tuning pass so exchanges are decisive but not random.

**Exit check:** In a scripted duel, an observer with no prior briefing can watch a
30-second exchange and correctly narrate _which sector broke, why the core got
exposed, and what caused the kill_ — a Gate B dry run.

---

## Weeks 7–9 — Build Expression

**Goal:** Prove strategic depth. Five archetypes with real budgets create
meaningfully different gears; a sandbox and bot scenarios let designers and
testers explore the space.

**Tasks:**
- **SD** — Define five archetypes with distinct stat/action profiles.
- **SD** — Budget system: shared cost budget so archetypes trade off (offense vs. integrity vs. heat).
- **GE** — Sandbox mode: hot-swap archetypes, tweak budgets live, reset arena.
- **GE / SD** — Bot scenarios: bots that exercise each archetype's intended playstyle.
- **SD** — Balance pass: no archetype dominates; each has a clear answer.
- **TA** — Distinct gray-box read per archetype (shape/scale/telegraph differences).

**Exit check:** Testers can pick two _different_ archetypes, articulate why they
chose them, and produce _visibly different fights_. No single archetype wins
regardless of matchup in internal bot-vs-bot sweeps.

---

## Weeks 10–12 — Competitive Architecture

**Goal:** Shape the offline sim for its future authoritative-server life and de-risk
netcode _before_ committing to it. Prove the sim can be driven by a
server-style API, snapshotted, and tolerate latency.

**Tasks:**
- **GE** — Server-shaped simulation API: fixed-tick, input-in / state-out, no rendering dependency.
- **GE** — Snapshot & restore: serialize/deserialize full sim state; verify determinism across replays.
- **GE** — Latency prototype: local client-side prediction + reconciliation against the sim ticks.
- **GE / SD** — Instrumentation: capture inputs + snapshots for deterministic replay and bug repro.
- **SD / TA** — Structured playtest: run the full 2-of-3-cores loop with bots and testers.
- **SD** — **Playtest report** measuring Gate A (voluntary replay) and Gate B (outcome explanation).

**Exit check:** The sim runs headless from recorded inputs and reproduces
byte-identical outcomes; a latency prototype stays playable under simulated delay;
and the playtest report **shows Gate A and Gate B are met** — Phase 0 done.

---

## Cross-Cutting Tracks (run every week)

- **Test & CI (GE)** — Unit tests in `GearWars.Tests`; `dotnet build` + `dotnet test`
  green on every push; determinism/replay tests added as systems land.
- **Performance (TA)** — Hold 60 FPS on the mid-range Android reference device
  continuously; profile at the end of each 3-week block.
- **Playtest cadence (SD)** — Lightweight tester sessions each block feeding the
  final Gate A / Gate B report.
