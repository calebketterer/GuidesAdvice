namespace GuidesAdvice.Progression.Prompts
{
    public static class DestroyerPrompts
    {
        public static readonly PromptSet All = new PromptSet(
            // Primary
            new PromptEntry[]
            {
                PromptEntry.When(p => !p.HasItem(Terraria.ID.ItemID.MechanicalWorm), "Something is stirring beneath the ground again. Make a Mechanical Worm at a Mythril or Orichalcum Anvil and use it at night to call the Destroyer.", "Use the Mechanical Worm you have after dark."),
                PromptEntry.When(p => !p.HasItem(Terraria.ID.ItemID.MechanicalWorm), "Have you gathered Souls of Night? Six of them, five iron or lead bars and six Rotten Chunks or Vertebrae make a Mechanical Worm at a hardmode anvil. Use it at night.", "Use the Mechanical Worm you have after dark."),
            },
            // Secondary
            new PromptEntry[]
            {
                "That metal worm is so long that you can hit several parts of it with one attack. Watch for the little Probes it releases as you hurt it.",
                "I'd fight above the ground, with room to move between platforms. Don't stand still when those red lasers start coming from every direction.",
            },
            // Related
            new PromptEntry[]
            {
                "Hallowed Mimics sometimes carry a Daedalus Stormbow. Its falling arrows are particularly useful against a creature that long.",
                PromptEntry.When(p => p.ArmorDefense < 30, "Adamantite or Titanium armor could improve your protection.", null),
                "Those Probes can drop hearts when destroyed. If you're running low on health, dealing with a few might save your life.",
            });
    }
}
