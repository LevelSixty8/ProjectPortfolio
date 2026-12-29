# ArmamentTerminal — multiplayer reward transaction

Contiguous source excerpt from `TryInteractNetworked` in `ArmamentTerminal.cs`, gameplay checkpoint `36a1cd352d8f927442832539b7bd6f4659c1fe0f` (identical at reward checkpoint `be214b97f409c8c944fa4326faf540e07246bbf0`). Original file blob: `a3d582a2a842582c4bec081735a99b10c2b2fc83`.

This is the final claim-reservation and equipment-replacement stage. At this point, the surrounding method has already validated the player and generation and resolved the frozen virtual item offer. The excerpt shows reservation, rollback of a failed replacement, and why a successful reward does not consume eligibility for other players.

```csharp
            /*
             * Reserve this player's claim before replacing the weapon.
             *
             * If weapon construction fails, the exact same frozen offer
             * is restored as unclaimed below. This prevents an equipment
             * failure from becoming a reroll opportunity.
             */
            if (!offerState.
                    TryMarkAuthoritativeClaimed(
                        generation))
            {
                Debug.LogWarning(
                    $"Armament terminal '{name}' could not reserve " +
                    $"generation {generation} for " +
                    $"'{interactor.name}'.",
                    this);

                return false;
            }

            if (!weaponController.
                    TryEquipWeapon(
                        resolvedEntry.RuntimePrefab))
            {
                bool rollbackSucceeded =
                    offerState.
                        TrySetAuthoritativeOffer(
                            generation,
                            currentOffer.WeaponId);

                if (!rollbackSucceeded)
                {
                    Debug.LogError(
                        $"Armament terminal '{name}' failed to restore " +
                        $"the frozen generation {generation} offer for " +
                        $"'{interactor.name}' after weapon replacement " +
                        "failed. The player's offer state now requires " +
                        "investigation.",
                        this);

                    return false;
                }

                Debug.LogError(
                    $"Armament terminal '{name}' failed to grant " +
                    $"'{resolvedEntry.Definition.DisplayName}' " +
                    $"({resolvedEntry.Definition.WeaponId}) to " +
                    $"'{interactor.name}'. " +
                    "The exact same offer remains available for retry.",
                    this);

                return false;
            }

            LogSuccessfulGrant(
                interactor,
                weaponController,
                resolvedEntry.Definition,
                generation,
                isNetworked: true);

            /*
             * Critical multiplayer rule:
             *
             * Do NOT set the shared terminal to Granted.
             *
             * Other players remain independently eligible.
             */
            return true;
        }
```

Source: lines 470–539. The containing method and dependencies are omitted; this is a review sample, not a standalone build.

[Technical documentation](../../../networked-rewards.md)
