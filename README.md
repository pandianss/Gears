# Gear Wars

**Gear Wars** is a fast, competitive **1v1 mobile physics-combat game**. Two
players face off in a top-view 2.5D arena where every action is grounded in a
deterministic physics simulation. Matches are short and decisive — roughly
**75–120 seconds** — and are won by **destroying 2 of the opponent's 3 gear
cores**. A player brings a three-gear roster into a match, so victory is as much
about strategic roster construction as it is about moment-to-moment execution.

The design pillars are readability and fairness: outcomes should always feel
_earned and explainable_. There is **no pay-to-win** — monetization is
**cosmetic-only, with no ads**.

## Platform & Technology

- **Platform:** Android first, iOS second. **60 FPS baseline on mid-range
  Android** hardware.
- **Engine:** **Unity 6 LTS + URP** (Universal Render Pipeline).
- **Presentation:** **2.5D** — a **2D authoritative simulation on a plane**,
  rendered in 3D for depth and readability.
- **Authoritative multiplayer:** a **dedicated game-server fleet** running on
  **GKE + Agones** with **Open Match** for matchmaking. The dedicated fleet — not
  Firebase — owns the authoritative simulation.
- **Backend services (Firebase):** Auth, Firestore, Cloud Functions, Remote
  Config, Analytics, Crashlytics, and FCM (push).
- **Store & billing (Google Play):** billing and distribution.
- **Engine-agnostic core:** the deterministic combat simulation is written in
  plain **C#** under [`src/`](src/) so it can run identically inside the Unity
  client and on the headless dedicated server.

## Repository Layout

| Path                                        | Contents                                                                                 |
| ------------------------------------------- | ---------------------------------------------------------------------------------------- |
| [`src/`](src/)                              | Engine-agnostic C# core (deterministic simulation & domain). See projects below.         |
| [`art/`](art/)                              | Art bible — style boards and visual direction (e.g. `gear_wars_style_board.svg`).        |
| [`docs/`](docs/)                            | Plans and specs — [`PHASE0_PLAN.md`](docs/PHASE0_PLAN.md), [`BACKLOG.md`](docs/BACKLOG.md). |
| `Gear_Wars_Comprehensive_Game_Design.docx` | The comprehensive Game Design Document (GDD). Source of truth for design.                 |
| `build_gear_wars_gdd.py`                    | Tooling that generates the GDD document.                                                  |

### `src/` core projects

- **`GearWars.Domain`** — core value types and rules (gears, cores, sectors, heat, actions).
- **`GearWars.Simulation`** — the deterministic tick loop / physics-combat simulation.
- **`GearWars.Tests`** — unit tests for domain and simulation.

## Building the Core

The `src/` core is standard **.NET** and builds without Unity:

```sh
cd src
dotnet build
```

Run the tests:

```sh
cd src
dotnet test
```

> The Unity client consumes this core; keeping it engine-agnostic lets the
> **exact same simulation** run on the dedicated server, which is essential for
> authoritative, deterministic multiplayer.

## Project Phase

The project is currently at **Phase 0 — "Combat Proof"**: an **offline,
gray-box** vertical slice (2 gears, 5 actions, sectors, heat, fracture, one
arena, bots). **No networking, no economy, no content.** Phase 0 is complete
when both gates pass:

- **Gate A** — players choose to replay _without_ any external reward.
- **Gate B** — players can accurately explain why they won or lost.

See [`docs/PHASE0_PLAN.md`](docs/PHASE0_PLAN.md) for the 12-week plan and
[`docs/BACKLOG.md`](docs/BACKLOG.md) for the working backlog.

## License

Proprietary — all rights reserved (pre-release).
