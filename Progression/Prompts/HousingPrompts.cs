namespace GuidesAdvice.Progression.Prompts
{
    public static class HousingPrompts
    {
        public static readonly PromptSet All = new PromptSet(
            // Primary
            new string[]
            {
                "We need a livable home! Let's build an enclosed room with walls, a light, table, chair, and door. Building more houses like this one will allow others to move in!",
                "Before you go adventuring, could we build a suitable house for you to come back to? A well-lit, furnished room with walls and a door should do.",
            },
            // Secondary
            new string[]
            {
                "Make sure there's enough space, but not too much! Check by going to the right side of your inventory and clicking the icon shaped like a house.",
                "If the room isn't perfectly suitable, people won't move in. Check using the icon shaped like a house on the right side of your inventory!",
            },
            // Related
            new string[]
            {
                "Build a few extra rooms while you are at it. Other people may move in as you explore.",
                "A work bench and a chair can serve as furniture for a simple house.",
                "Keep houses away from the spreading evil biome. It can make housing unsuitable.",
            });
    }
}
