namespace GuidesAdvice.Progression.Prompts
{
    public static class EaterOfWorldsPrompts
    {
        public static readonly PromptSet All = new PromptSet(
            // Primary
            new PromptEntry[]
            {
                PromptEntry.When(p => !p.HasItem(Terraria.ID.ItemID.WormFood), "Those Shadow Orbs deep in the Corruption aren't just decorations. Break three and you'll find out what lives down there! Worm Food will lure it out as well.", "Use the Worm Food you have in the Corruption."),
                PromptEntry.When(p => !p.HasItem(Terraria.ID.ItemID.WormFood), "Fancy a trip into the Corruption? Take 30 Vile Powder and 15 Rotten Chunks to a Demon Altar to make Worm Food, or break three Shadow Orbs.", "Use the Worm Food you have in the Corruption."),
            },
            // Secondary
            new PromptEntry[]
            {
                "The trouble with cutting that worm in half is that you'll have two worms to deal with! Try a weapon that strikes several segments at once.",
                "Don't fight it at the bottom of a cramped chasm. Clear some space in the Corruption and put up platforms so you can move above its head.",
            },
            // Related
            new PromptEntry[]
            {
                PromptEntry.When(p => p.HasItem(Terraria.ID.ItemID.Vilethorn), "Your Vilethorn can strike several segments at once.", null),
                "Save any Fallen Stars you find. Combine them with Wooden Arrows to make Jester's Arrows, which can pierce the worm's body.",
                PromptEntry.When(p => p.ArmorDefense < 13, "Gold or Platinum armor could help protect you from the smaller worms.", null),
            });
    }
}
