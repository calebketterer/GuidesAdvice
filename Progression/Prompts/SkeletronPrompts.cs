namespace GuidesAdvice.Progression.Prompts
{
    public static class SkeletronPrompts
    {
        public static readonly PromptSet All = new PromptSet(
            // Primary
            new string[]
            {
                "Visit the Old Man outside the Dungeon at night and ask him to lift his curse. Defeat Skeletron to enter safely.",
                "There are treasures in the Dungeon, but first you must defeat its guardian. Speak to the Old Man after dark to summon Skeletron.",
            },
            // Secondary
            new string[]
            {
                "Build platforms near the Dungeon and destroy the hands before focusing on the head. Keep away from its spinning attack.",
                "Start at nightfall and circle around Skeletron. Do not let the spinning head trap you against the ground.",
            },
            // Related
            new string[]
            {
                "Molten armor is a strong defensive option if you have mined Hellstone.",
                "A Minishark or a strong bow lets you attack while keeping your distance.",
                "A Shield of Cthulhu, if you have one from Expert Mode, can help with quick dodges.",
            });
    }
}
