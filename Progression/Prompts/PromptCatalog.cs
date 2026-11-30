using Terraria;
using Terraria.WorldBuilding;

namespace GuidesAdvice.Progression.Prompts
{
    public static class PromptCatalog
    {
        public static PromptSet Get(NPC guide)
        {
            if (guide != null && guide.homeless) return HousingPrompts.All;
            switch (ProgressionManager.GetCurrentStage())
            {
                case ProgressionStage.EarlyPreHardmode: return EyeOfCthulhuPrompts.All;
                case ProgressionStage.EvilBiome: return WorldGen.crimson ? BrainOfCthulhuPrompts.All : EaterOfWorldsPrompts.All;
                case ProgressionStage.Dungeon: return SkeletronPrompts.All;
                case ProgressionStage.Underworld: return WallOfFleshPrompts.All;
                case ProgressionStage.EarlyHardmode:
                    if (!NPC.downedMechBoss1) return DestroyerPrompts.All;
                    if (!NPC.downedMechBoss2) return TwinsPrompts.All;
                    return SkeletronPrimePrompts.All;
                case ProgressionStage.PostMech: return PlanteraPrompts.All;
                case ProgressionStage.PostPlantera: return GolemPrompts.All;
                case ProgressionStage.PostGolem: return LunaticCultistPrompts.All;
                case ProgressionStage.PostCultist: return MoonLordPrompts.All;
                default: return CompletedPrompts.All;
            }
        }
    }
}
