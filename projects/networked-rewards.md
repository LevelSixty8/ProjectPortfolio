# Directive Zero — Server-Authoritative Per-Player Rewards

**C# · Unity · Netcode for GameObjects · State replication · Transactional validation**

## Engineering objective

In a multiplayer game, a shared reward terminal must allow each eligible player to claim an individual virtual item without consuming another player's eligibility or accepting duplicate claims.

## Implementation source

- [NetworkArmamentOfferSnapshot.cs](directive-zero/source/networking/NetworkArmamentOfferSnapshot.cs) — serializable snapshot of offer, generation, virtual item ID and claimed state.
- [NetworkPlayerArmamentOfferState.cs](directive-zero/source/networking/NetworkPlayerArmamentOfferState.cs) — instance-specific replicated state with server-only writes.
- [ArmamentTerminal transaction](directive-zero/source/networking/ArmamentTerminal.transaction.md) — selected source lines from the method that checks player state and generation, freezes an offer, reserves the claim, and restores the same offer if equipment replacement fails.

The server validates the requesting player and active generation before resolving the reward. The per-player state distinguishes claimed versus unclaimed offers and rejects stale or repeated claims. Reserving the claim before replacement avoids a second grant; if replacement fails, the transaction attempts to restore the same frozen offer instead of allowing a reroll. A rollback failure is explicitly logged and requires investigation. The shared virtual terminal remains available to other eligible players.

The state is visible to clients through replication, but only the server can write it. This is not an owner-only confidential state, a persistent account-level system, or a multi-option selection menu.

## Historical validation

A September 2, 2026 development host/client trial recorded separate offer snapshots for player 0 and player 1. Both players claimed in sequence; the shared terminal remained available after each claim. The remote client observed both final claimed snapshots.

| Validation scenario | Evidence |
| --- | --- |
| First player claims without consuming second player's eligibility | Historically observed |
| Second player claims independently | Historically observed |
| Remote client sees both final claimed snapshots | Historically observed |
| Duplicate and stale generation rejection | Source-verified; separate runtime regression not asserted |
| Equipment replacement failure restores original offer | Source-verified path; runtime failure scenario not asserted |

The recorded trial used a single-item fallback pool, so both players could receive the same ID; it does not prove distinct random offers or isolation of a previously pending multi-item choice. The exact executable commit was not embedded in the logs. No fresh Unity runtime test was performed for this public extraction.

[Browse all selected Unity source](directive-zero/) · [Movement telemetry](movement-telemetry.md) · [Return to Project Portfolio](../README.md)
