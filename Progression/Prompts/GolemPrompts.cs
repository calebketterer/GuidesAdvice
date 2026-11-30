namespace GuidesAdvice.Progression.Prompts
{
    public static class GolemPrompts
    {
        public static readonly PromptSet All = new PromptSet(
            // Primary
            new string[]
            {
                "Did Plantera leave you a Temple Key? That locked door deep in the Jungle should open now. Find the Lihzahrd Altar and use a Power Cell there to awaken Golem.",
                "There's an old temple hidden in the Jungle. Now that you have defeated Plantera, use her key to enter and look for a Power Cell to use at its altar.",
            },
            // Secondary
            new string[]
            {
                "Before touching that altar, have a good look around the room. The temple is full of traps, and I'd rather you not fight those as well as Golem.",
                "Watch where its fists land and keep away from the body. When the head breaks free, you'll still need to finish off the body to win.",
            },
            // Related
            new string[]
            {
                "If you favor magic, look for Spectre armor. The Ectoplasm you'll need comes from spirits in the Dungeon now that Plantera is gone.",
                "Turtle armor is a sturdy choice if you fight up close. You'll need Chlorophyte and shells from those giant Jungle turtles.",
                "A few platforms inside the altar room might help you get over Golem when it jumps. Make the most of whatever space the temple gives you.",
            });
    }
}
