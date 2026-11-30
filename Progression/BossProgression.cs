using Terraria;
using Terraria.WorldBuilding;

namespace GuidesAdvice.Progression
{
    public static class BossProgression
    {
        public static bool AllMechanicalBossesDefeated()
        {
            return NPC.downedMechBoss1
                && NPC.downedMechBoss2
                && NPC.downedMechBoss3;
        }

        public static bool HasNextVitalBoss()
        {
            return ProgressionManager.GetCurrentStage() != ProgressionStage.Completed;
        }

    }
}
