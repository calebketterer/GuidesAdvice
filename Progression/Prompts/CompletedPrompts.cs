namespace GuidesAdvice.Progression.Prompts
{
    public static class CompletedPrompts
    {
        public static readonly PromptSet All = new PromptSet(
            // Primary
            new string[]
            {
                "You defeated the Moon Lord! There are still optional bosses, events and rare treasures to discover.",
                "The greatest threat is gone. Why not explore the challenges you skipped or build something extraordinary?",
            },
            // Secondary
            new string[]
            {
                "Try Duke Fishron, the Empress of Light or an event you have not completed yet. Prepare for each encounter separately.",
                "If you want a challenge, revisit difficult bosses or try a different combat class.",
            },
            // Related
            new string[]
            {
                "Luminite and celestial fragments can make powerful endgame armor at the Ancient Manipulator.",
                "The Moon Lord drops materials for the Celestial Sigil, which can summon him again when conditions allow.",
                "The Bestiary is a useful way to discover creatures you have not encountered.",
                "Why are you asking me? You have already completed the game! Explore, build, and enjoy the world you have created.",
                "Maybe you can try a new world with a different seed or difficulty. There are many ways to enjoy Terraria.",
            });
    }
}
