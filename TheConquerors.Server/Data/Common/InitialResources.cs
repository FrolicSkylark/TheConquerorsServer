using TheConquerors.Shared.Network;

namespace TheConquerors.Server.Data.Common
{
    public record InitialResources
    {
        public PlayerPropType resourceType { get; set; }
        public uint value;
    }
}