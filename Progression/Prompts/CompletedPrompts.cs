namespace GuidesAdvice.Progression.Prompts
{
    public static class CompletedPrompts
    {
        public static readonly PromptSet All = new PromptSet(
            // Primary
            new PromptEntry[]
            {
                "Why are you asking me? You have already completed the game! Explore, build, and enjoy the world you have created.",
                "Maybe you can try a new world with a different seed or difficulty. There are many ways to enjoy Terraria.",
            },
            // Secondary
            new PromptEntry[]
            {
                "Did you ever find out what happens when you fish in the Ocean with a Truffle Worm? Even after all you've done, there may be a few surprises left.",
                "I've watched you fight some terrible things. Why not spend a little time making this place somewhere you'd actually like to live?",
            },
            // Related
            new PromptEntry[]
            {
                PromptEntry.When(p => p.HasItem(Terraria.ID.ItemID.LunarBar), "Luminite bars can be used to craft endgame armor.", null),
                PromptEntry.When(p => !p.HasItem(Terraria.ID.ItemID.CelestialSigil), "If you fancy another fight with the Moon Lord, 12 fragments of each type will make a Celestial Sigil at the Ancient Manipulator.", "You have a Celestial Sigil for another attempt."),
                "Take a look through your Bestiary sometime. I wonder how many creatures you've yet to meet, even after all your travels.",
            });
    }
}
