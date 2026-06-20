using System.Collections.Generic;
using TheConquerors.Server.Data.Common;
using TheConquerors.Server.Game.Enum;

namespace TheConquerors.Server.Data.Excel
{
    public record MapData : BaseExcel
    {
        public string name { get; set; } = "";
        public string fileName { get; set; } = "";
        public List<PlayerSpawnData> playerSpawns { get; set; } = new();
        public List<InitialSpawnData> initialSpawns { get; set; } = new();
    }
}