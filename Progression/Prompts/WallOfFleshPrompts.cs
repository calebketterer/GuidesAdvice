namespace GuidesAdvice.Progression.Prompts
{
    public static class WallOfFleshPrompts
    {
        public static readonly PromptSet All = new PromptSet(
            // Primary
            new PromptEntry[]
            {
                "You've come a long way, but there's something dreadful beneath us. Find a Guide Voodoo Doll and drop it into lava in the Underworld while I'm alive. Yes, I know.",
                "There's one last thing to face before this world changes forever. Voodoo Demons carry dolls that summon the Wall of Flesh if dropped into Underworld lava while I'm alive.",
            },
            // Secondary
            new PromptEntry[]
            {
                "That wall won't wait for you to catch your breath! Clear a long path through the Underworld before summoning it, and watch out for lava.",
                "You'll be running for most of this fight. Aim for its eyes or mouth, and try not to let the Hungry get between you and your target.",
            },
            // Related
            new PromptEntry[]
            {
                PromptEntry.When(p => p.HasItem(Terraria.ID.ItemID.BeeGun) || p.HasItem(Terraria.ID.ItemID.Beenade), "The bee weapons you have can help against the Hungry.", null),
                PromptEntry.When(p => p.ArmorDefense < 25, "Molten armor could improve your protection before the fight.", null),
                "A long bridge and a pair of running boots will make a world of difference. You won't be able to turn back once the wall starts moving.",
            });
    }
}
