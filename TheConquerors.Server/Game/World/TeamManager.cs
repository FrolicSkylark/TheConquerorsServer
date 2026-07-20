using TheConquerors.Shared.Network;

public class TeamManager
{
    public int teamCount;
    public int playersPerTeam;
    public int maxPlayers;

    public TeamManager(GameModeType mode, Dictionary<uint, List<WorldPlayer>> teams)
    {
        switch (mode)
        {
            case GameModeType.OneVOne:
                teamCount = 2;
                playersPerTeam = 1;
                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(mode));
        }

        teams.Clear();
        for (uint i = 1; i <= teamCount; i++) teams[i] = new List<WorldPlayer>();

        maxPlayers = teamCount * playersPerTeam;
    }

    public uint AssignTeam(Dictionary<uint, List<WorldPlayer>> teams, bool isAi)
    {
        if (isAi) return ServerGameConstants.AI_TEAM_ID;
        return Enumerable.Range(1, teamCount).Select(t => (uint)t).MinBy(t => teams[t].Count);
    }
}