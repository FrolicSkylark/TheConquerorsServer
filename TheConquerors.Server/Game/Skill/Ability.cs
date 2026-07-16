using TheConquerors.Shared.Network;
using TheConquerors.Server.Game.Enum;
using TheConquerors.Server.Data.Excel;
using TheConquerors.Server.Data;
using TheConquerors.Server.Game.Entity;
using TheConquerors.Server.Data.Common;

namespace TheConquerors.Server.Game.Skill
{
    public class Ability
    {
        public WorldPlayer player;
        public BaseEntity entity;
        public uint abilityID = 0;
        public AbilityData abilityData;
        public ulong nextCastTimestamp = 0;
        public uint useCount = 0;

        public Ability(WorldPlayer player, BaseEntity entity, uint abilityId)
        {
            this.player = player;
            this.entity = entity;
            this.abilityID = abilityId;
            this.abilityData = GameData.abilityDataMap[abilityId];
        }

        public void startTimer()
        {
            if (nextCastTimestamp != 0) return;
            this.nextCastTimestamp = (ulong)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + abilityData.cooldown;
        }

        public void OnTick()
        {
            if ((ulong)DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() < nextCastTimestamp) return;

            doAllEffects(abilityData.onTick);

            if (abilityData.abilityLimitType == AbilityLimitType.Inf || useCount <= (uint)abilityData.abilityLimitType)
            {
                startTimer();
            }
        }

        public void OnDeath()
        {
            doAllEffects(abilityData.onDeath);
        }

        public void doAllEffects(List<AbilityAction> actionList)
        {
            useCount++;
            nextCastTimestamp = 0;
            foreach (AbilityAction action in actionList)
            {
                doEffect(action);
            }
        }

        public void doEffect(AbilityAction action)
        {
            if (player == null) return;

            switch (action.abilityType)
            {
                case AbilityType.GameEnd:
                    if (CheckAllConditions(action.conditions))
                    {
                        uint? winnerTeamId = player.gameWorld.GetWinningTeam();
                        if (winnerTeamId != null)
                        {
                            player.gameWorld.SendAll(
                                new GameSettleNotify { WinnerTeamId = (uint)winnerTeamId },
                                true
                            );
                        }
                    }
                    break;

                case AbilityType.AddResource:
                    player.resourceController.AddResource(PlayerPropType.Coin, action.addAmount);
                    break;

                default:
                    Console.WriteLine($"{entity.entityID} tried to call a invalid ability, ability ID:{abilityID}!");
                    break;
            }
        }

        private bool CheckAllConditions(List<Condition> conditions)
        {
            if (conditions == null || conditions.Count == 0) return true;

            foreach (Condition condition in conditions)
            {
                if (!CheckCondition(condition)) return false;
            }
            return true;
        }

        private bool CheckCondition(Condition condition)
        {
            switch (condition.conditionType)
            {
                case ConditionType.GET_TEAM_COMMAND_CENTER_COUNT:
                    // To declare game end if all command center left are of same team
                    bool gameEnd = player.gameWorld.CheckGameEnd();
                    if (gameEnd) return true;
                    break;

                default:
                    return false;
            }
            return false;
        }
    }
}