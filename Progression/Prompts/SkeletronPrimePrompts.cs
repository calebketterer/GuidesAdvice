namespace GuidesAdvice.Progression.Prompts
{
    public static class SkeletronPrimePrompts
    {
        public static readonly PromptSet All = new PromptSet(
            // Primary
            new PromptEntry[]
            {
                PromptEntry.When(p => !p.HasItem(Terraria.ID.ItemID.MechanicalSkull), "It seems the Dungeon's guardian has a mechanical cousin. Craft a Mechanical Skull at a Mythril or Orichalcum Anvil and use it after dark.", "Use the Mechanical Skull you have after dark."),
                PromptEntry.When(p => !p.HasItem(Terraria.ID.ItemID.MechanicalSkull), "Gather 30 Bones, five iron or lead bars and three Souls each of Light and Night. At a hardmode anvil, those will make a Mechanical Skull. Use it at night.", "Use the Mechanical Skull you have after dark."),
            },
            // Secondary
            new PromptEntry[]
            {
                "Four arms are a bit much to keep track of, aren't they? Take out whichever ones give you the most trouble, but save enough time to destroy the head.",
                "Keep circling the skull and watch for its spinning attack. If you're still fighting when the sun rises, you'll wish you'd started earlier.",
            },
            // Related
            new PromptEntry[]
            {
                "A Megashark or a good repeater should let you keep attacking while you stay well clear of those arms.",
                PromptEntry.When(p => p.ArmorDefense < 30, "Consider stronger Hardmode armor before the fight.", null),
                "Put a Campfire and Heart Lantern near your arena. A little extra healing can make the difference during such a long night.",
            });
    }
}
