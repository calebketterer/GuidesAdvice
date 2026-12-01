namespace GuidesAdvice.Progression.Prompts
{
    public static class SkeletronPrompts
    {
        public static readonly PromptSet All = new PromptSet(
            // Primary
            new PromptEntry[]
            {
                "Have you spoken to the Old Man outside the Dungeon? Go back after sunset and ask about his curse. I wouldn't venture inside until you've freed him.",
                "The Dungeon is full of things worth finding, but its guardian won't let you pass. Speak to the Old Man at night to challenge Skeletron.",
            },
            // Secondary
            new PromptEntry[]
            {
                "I'd deal with those hands first. Once they're gone, you'll have a much easier time hurting the head. Give yourself room to escape when it spins!",
                "Build a few platforms outside the Dungeon and start as soon as night falls. Trust me, you don't want that skull hanging around when the sun comes up.",
            },
            // Related
            new PromptEntry[]
            {
                PromptEntry.When(p => p.ArmorDefense < 25, "Molten armor offers strong protection if you can mine Hellstone.", null),
                "The Arms Dealer might have something useful. A Minishark lets you keep firing while you run from the skull.",
                PromptEntry.When(p => p.HasItem(Terraria.ID.ItemID.EoCShield), "Your Shield of Cthulhu can help you dash away from the skull.", null),
            });
    }
}
