namespace GuidesAdvice.Progression.Prompts
{
    public static class PlanteraPrompts
    {
        public static readonly PromptSet All = new PromptSet(
            // Primary
            new PromptEntry[]
            {
                "The Jungle seems to have grown restless since those machines fell. Look for a pink bulb underground and break it when you're ready to meet Plantera.",
                "Have you been back to the underground Jungle lately? Strange pink bulbs are growing there. Breaking one will awaken something rather unfriendly.",
            },
            // Secondary
            new PromptEntry[]
            {
                "Clear a generous cavern around the bulb before breaking it. You'll want to circle Plantera without getting caught on a wall or a stray vine.",
                "Don't lead it out of the underground Jungle! It gets much more dangerous outside its home, especially once those tentacles come out.",
            },
            // Related
            new PromptEntry[]
            {
                PromptEntry.When(p => p.HasPickPower(200), "Your mining equipment can harvest Chlorophyte in the Jungle.", "You need a pickaxe or drill with at least 200% pickaxe power to mine Chlorophyte."),
                "If aiming while dodging is giving you trouble, Chlorophyte Bullets will find their own way to a nearby enemy.",
                "Leave some room above and below your platforms. Plantera's second form is much easier to escape if you can change direction freely.",
            });
    }
}
