namespace GuidesAdvice.Progression.Prompts
{
    public static class MoonLordPrompts
    {
        public static readonly PromptSet All = new PromptSet(
            // Primary
            new PromptEntry[]
            {
                "Those four pillars aren't going away on their own. Defeat the creatures around each until its shield falls, then destroy it. Be ready for what comes afterward.",
                "The sky doesn't look quite right, does it? Destroy all four Celestial Pillars and the Moon Lord will arrive shortly afterward. Make your preparations first.",
            },
            // Secondary
            new PromptEntry[]
            {
                "Keep an eye on the one in his forehead. When it opens, be ready to dodge that enormous beam! You'll need to destroy all three eyes before reaching his heart.",
                "Try to weaken the eyes in his hands and forehead before finishing them off. The longer those freed eyes are chasing you, the harder the fight becomes.",
            },
            // Related
            new PromptEntry[]
            {
                "Use the fragments from those pillars at the Ancient Manipulator. You can make some powerful weapons before the final fight, if you're quick about it.",
                "If you're a summoner, the Stardust Dragon Staff is worth a look. Let the dragon do some of the work while you concentrate on staying alive.",
                PromptEntry.When(p => !p.HasItem(Terraria.ID.ItemID.CelestialSigil), "If you need another attempt, combine 12 fragments of each celestial type at the Ancient Manipulator to make a Celestial Sigil.", "You have a Celestial Sigil for another attempt."),
            });
    }
}
