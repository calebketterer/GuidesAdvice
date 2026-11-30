using Terraria;
using Terraria.WorldBuilding;

namespace GuidesAdvice.Progression
{
    public static class ProgressionManager
    {
        public static ProgressionStage GetCurrentStage()
        {
            if (NPC.downedMoonlord) return ProgressionStage.Completed;
            if (NPC.downedAncientCultist) return ProgressionStage.PostCultist;
            if (NPC.downedGolemBoss) return ProgressionStage.PostGolem;
            if (NPC.downedPlantBoss) return ProgressionStage.PostPlantera;
            if (Main.hardMode)
                return BossProgression.AllMechanicalBossesDefeated() ? ProgressionStage.PostMech : ProgressionStage.EarlyHardmode;
            if (!NPC.downedBoss1) return ProgressionStage.EarlyPreHardmode;
            if (!NPC.downedBoss2) return ProgressionStage.EvilBiome;
            if (!NPC.downedBoss3) return ProgressionStage.Dungeon;
            return ProgressionStage.Underworld;
        }

    }
}
