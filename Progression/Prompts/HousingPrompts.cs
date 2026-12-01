namespace GuidesAdvice.Progression.Prompts
{
    public static class HousingPrompts
    {
        public static readonly PromptSet All = new PromptSet(
            // Primary
            new PromptEntry[]
            {
                "We need a livable home! Let's build an enclosed room with walls, a light, table, chair, and door. Building more houses like this one will allow others to move in!",
                "Before you go adventuring, could we build a suitable house for you to come back to? A well-lit, furnished room with walls and a door should do.",
            },
            // Secondary
            new PromptEntry[]
            {
                "Make sure there's enough space, but not too much! Check by going to the right side of your inventory and clicking the icon shaped like a house.",
                "If the room isn't perfectly suitable, people won't move in. Check using the icon shaped like a house on the right side of your inventory!",
            },
            // Related
            new PromptEntry[]
            {
                "While you're building, why not leave a room or two for travelers? I doubt I'll be your only neighbor for long.",
                "No need for fancy furniture just yet. A work bench and a chair will do nicely.",
                "I wouldn't build too close to the evil biome. If it spreads to our doorstep, we may have to move!",
            });
    }
}
