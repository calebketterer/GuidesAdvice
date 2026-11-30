namespace GuidesAdvice.Progression.Prompts
{
    public static class SkeletronPrompts
    {
        public static readonly PromptSet All = new PromptSet(
            // Primary
            new string[]
            {
                "Have you spoken to the Old Man outside the Dungeon? Go back after sunset and ask about his curse. I wouldn't venture inside until you've freed him.",
                "The Dungeon is full of things worth finding, but its guardian won't let you pass. Speak to the Old Man at night to challenge Skeletron.",
            },
            // Secondary
            new string[]
            {
                "I'd deal with those hands first. Once they're gone, you'll have a much easier time hurting the head. Give yourself room to escape when it spins!",
                "Build a few platforms outside the Dungeon and start as soon as night falls. Trust me, you don't want that skull hanging around when the sun comes up.",
            },
            // Related
            new string[]
            {
                "If you've already ventured into the Underworld, Molten armor would offer some fine protection against those bones.",
                "The Arms Dealer might have something useful. A Minishark lets you keep firing while you run from the skull.",
                "If you're playing in Expert Mode and kept the Shield of Cthulhu, its dash could get you out of a nasty spot.",
            });
    }
}
