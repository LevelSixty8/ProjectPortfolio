using System;
using Unity.Collections;
using Unity.Netcode;

namespace DirectiveZero.Networking
{
    /// <summary>
    /// Atomic server-authored representation of one player's current
    /// Armament Terminal offer.
    ///
    /// The offer belongs to the player, not to the terminal globally.
    /// Two players may legitimately receive the same WeaponId because
    /// terminal reward rolls are independent.
    ///
    /// Weapon File attachments are intentionally not serialized here yet.
    /// They will belong to the eventual weapon-instance/package contract;
    /// the absence of a Weapon File is a valid reward outcome.
    /// </summary>
    [Serializable]
    public struct NetworkArmamentOfferSnapshot :
        INetworkSerializable,
        IEquatable<NetworkArmamentOfferSnapshot>
    {
        public bool HasOffer;
        public uint Generation;
        public FixedString64Bytes WeaponId;
        public bool Claimed;

        public static NetworkArmamentOfferSnapshot Empty =>
            new NetworkArmamentOfferSnapshot(
                false,
                0,
                default,
                false);

        public NetworkArmamentOfferSnapshot(
            bool hasOffer,
            uint generation,
            FixedString64Bytes weaponId,
            bool claimed)
        {
            HasOffer = hasOffer;
            Generation = generation;
            WeaponId = weaponId;
            Claimed = claimed;
        }

        public void NetworkSerialize<T>(
            BufferSerializer<T> serializer)
            where T : IReaderWriter
        {
            serializer.SerializeValue(
                ref HasOffer);

            serializer.SerializeValue(
                ref Generation);

            serializer.SerializeValue(
                ref WeaponId);

            serializer.SerializeValue(
                ref Claimed);
        }

        public bool Equals(
            NetworkArmamentOfferSnapshot other)
        {
            return
                HasOffer == other.HasOffer &&
                Generation == other.Generation &&
                WeaponId.Equals(other.WeaponId) &&
                Claimed == other.Claimed;
        }

        public override bool Equals(
            object obj)
        {
            return
                obj is NetworkArmamentOfferSnapshot other &&
                Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = HasOffer.GetHashCode();

                hash =
                    (hash * 397) ^
                    Generation.GetHashCode();

                hash =
                    (hash * 397) ^
                    WeaponId.GetHashCode();

                hash =
                    (hash * 397) ^
                    Claimed.GetHashCode();

                return hash;
            }
        }

        public static bool operator ==(
            NetworkArmamentOfferSnapshot left,
            NetworkArmamentOfferSnapshot right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(
            NetworkArmamentOfferSnapshot left,
            NetworkArmamentOfferSnapshot right)
        {
            return !left.Equals(right);
        }
    }
}