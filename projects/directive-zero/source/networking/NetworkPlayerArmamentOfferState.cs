using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace DirectiveZero.Networking
{
    /// <summary>
    /// Holds the server-authored Armament Terminal offer belonging to
    /// this PlayerRoot.
    ///
    /// This component does not roll rewards and does not equip weapons.
    /// It is only the authoritative replicated state boundary for one
    /// player's current offer and claim status.
    ///
    /// Network client ownership is sufficient for the current runtime
    /// implementation, but OwnerClientId must not be treated as a
    /// permanent run/account identity. A later persistent run-player
    /// identity can replace that key without changing terminal semantics.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(NetworkObject))]
    public sealed class NetworkPlayerArmamentOfferState :
        NetworkBehaviour
    {
        [Header("Diagnostics")]
        [SerializeField]
        private bool logOfferStateChanges;

        private readonly
            NetworkVariable<NetworkArmamentOfferSnapshot>
            replicatedOffer =
                new NetworkVariable<NetworkArmamentOfferSnapshot>(
                    NetworkArmamentOfferSnapshot.Empty,
                    NetworkVariableReadPermission.Everyone,
                    NetworkVariableWritePermission.Server);

        public NetworkArmamentOfferSnapshot ReplicatedOffer =>
            replicatedOffer.Value;

        public bool HasOffer =>
            replicatedOffer.Value.HasOffer;

        public bool HasClaimedOffer =>
            replicatedOffer.Value.HasOffer &&
            replicatedOffer.Value.Claimed;

        public override void OnNetworkSpawn()
        {
            base.OnNetworkSpawn();

            replicatedOffer.OnValueChanged +=
                HandleOfferChanged;

            if (IsClient &&
                logOfferStateChanges)
            {
                LogOffer(
                    "network spawn",
                    replicatedOffer.Value);
            }
        }

        public override void OnNetworkDespawn()
        {
            replicatedOffer.OnValueChanged -=
                HandleOfferChanged;

            base.OnNetworkDespawn();
        }

        /// <summary>
        /// Server-only mutation boundary used by an authoritative
        /// Armament Terminal when it resolves a player's offer.
        /// </summary>
        public bool TrySetAuthoritativeOffer(
            uint generation,
            FixedString64Bytes weaponId)
        {
            if (!IsSpawned ||
                !IsServer)
            {
                return false;
            }

            if (weaponId.IsEmpty)
            {
                return false;
            }

            replicatedOffer.Value =
                new NetworkArmamentOfferSnapshot(
                    true,
                    generation,
                    weaponId,
                    false);

            return true;
        }

        /// <summary>
        /// Marks only this player's current offer as claimed.
        ///
        /// The terminal should call this only after the authoritative
        /// weapon replacement succeeds.
        /// </summary>
        public bool TryMarkAuthoritativeClaimed(
            uint expectedGeneration)
        {
            if (!IsSpawned ||
                !IsServer)
            {
                return false;
            }

            NetworkArmamentOfferSnapshot current =
                replicatedOffer.Value;

            if (!current.HasOffer ||
                current.Claimed ||
                current.Generation != expectedGeneration)
            {
                return false;
            }

            current.Claimed = true;

            replicatedOffer.Value =
                current;

            return true;
        }

        /// <summary>
        /// Clears this player's previous offer during a new terminal/node
        /// generation. A subsequent clear may then install a fresh offer.
        /// </summary>
        public bool TryClearAuthoritativeOffer()
        {
            if (!IsSpawned ||
                !IsServer)
            {
                return false;
            }

            if (replicatedOffer.Value ==
                NetworkArmamentOfferSnapshot.Empty)
            {
                return true;
            }

            replicatedOffer.Value =
                NetworkArmamentOfferSnapshot.Empty;

            return true;
        }

        private void HandleOfferChanged(
            NetworkArmamentOfferSnapshot previous,
            NetworkArmamentOfferSnapshot current)
        {
            if (!IsClient ||
                !logOfferStateChanges)
            {
                return;
            }

            LogOffer(
                "state changed",
                current);
        }

        private void LogOffer(
            string reason,
            NetworkArmamentOfferSnapshot offer)
        {
            ulong localClientId =
                NetworkManager != null
                    ? NetworkManager.LocalClientId
                    : ulong.MaxValue;

            Debug.Log(
                $"[{nameof(NetworkPlayerArmamentOfferState)}] " +
                $"Observed armament offer ({reason}) for " +
                $"OwnerClientId={OwnerClientId} on " +
                $"LocalClientId={localClientId}. " +
                $"HasOffer={offer.HasOffer}, " +
                $"Generation={offer.Generation}, " +
                $"WeaponId='{offer.WeaponId}', " +
                $"Claimed={offer.Claimed}.",
                this);
        }
    }
}