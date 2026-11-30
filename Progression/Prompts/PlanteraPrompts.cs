namespace GuidesAdvice.Progression.Prompts
{
    public static class PlanteraPrompts
    {
        public static readonly PromptSet All = new PromptSet(
            // Primary
            new string[]
            {
                "Search the Underground Jungle for a pink Plantera’s Bulb. Breaking it summons Plantera.",
                "Now that the mechanical bosses are defeated, look for Plantera’s Bulbs in the Underground Jungle. Break one when you are ready.",
            },
            // Secondary
            new string[]
            {
                "Clear a spacious arena inside the Underground Jungle and circle around Plantera. Leaving the Jungle makes her much more dangerous.",
                "Make room for her second phase and its tentacles. Keep moving, but stay in the Underground Jungle.",
            },
            // Related
            new string[]
            {
                "Chlorophyte armor or Hallowed armor can serve you well here.",
                "A Megashark with Chlorophyte Bullets lets you focus more on dodging.",
                "Life Fruits in the Underground Jungle can raise your maximum health before the fight.",
            });
    }
}
