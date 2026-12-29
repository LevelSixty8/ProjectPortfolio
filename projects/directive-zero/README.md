# Directive Zero — Unity Systems Engineering

**John Johnson | Independent Unity multiplayer prototype | C# · Unity Input System · Netcode for GameObjects**

Selected source from the gameplay prototype, organized around two engineering problems relevant to software and testing roles.

## Movement instrumentation

- [Technical documentation and recorded observations](../movement-telemetry.md)
- [PlayerMovementTelemetry.cs](source/movement/PlayerMovementTelemetry.cs) — the full development-only observer.
- [FirstPersonMotor.cs](source/movement/FirstPersonMotor.cs) — its locomotion controller and actual callback producers.

## Server-authoritative per-player rewards

- [Technical documentation and validation evidence](../networked-rewards.md)
- [NetworkArmamentOfferSnapshot.cs](source/networking/NetworkArmamentOfferSnapshot.cs) — serialized per-player reward state.
- [NetworkPlayerArmamentOfferState.cs](source/networking/NetworkPlayerArmamentOfferState.cs) — server-write authority and generation-scoped claim protection.
- [ArmamentTerminal transaction excerpt](source/networking/ArmamentTerminal.transaction.md) — selected lines from the actual multiplayer grant and rollback path.

## Source provenance

The four full C# files are extracted unchanged from the December 1, 2026 gameplay checkpoint (`36a1cd352d8f927442832539b7bd6f4659c1fe0f`). The networking components and terminal excerpt are unchanged from the September 4 reward checkpoint (`be214b97f409c8c944fa4326faf540e07246bbf0`).

| File | Original Git blob SHA |
| --- | --- |
| [PlayerMovementTelemetry.cs](source/movement/PlayerMovementTelemetry.cs) | `1b490991c7c1958f5a989f35032738ffed2b05cf` |
| [FirstPersonMotor.cs](source/movement/FirstPersonMotor.cs) | `b63f3788b15780e9f6773090a13d440071ee4dc7` |
| [NetworkArmamentOfferSnapshot.cs](source/networking/NetworkArmamentOfferSnapshot.cs) | `b392010694d530d198db1f560c3980e347606b21` |
| [NetworkPlayerArmamentOfferState.cs](source/networking/NetworkPlayerArmamentOfferState.cs) | `adee794ee15ad8997cca909d103e55afb7fda7ec` |

The terminal excerpt contains exact, contiguous source lines. These are source-review samples from a Unity project, not a standalone build. Unity editor configuration, scenes, prefabs, packages, full game content and private logs remain outside the public portfolio. Recorded runtime observations are historical development evidence, not tests of the exact published commit or a new execution.

[Return to the portfolio](../../README.md)
