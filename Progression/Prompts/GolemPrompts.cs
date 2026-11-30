namespace GuidesAdvice.Progression.Prompts
{
    public static class GolemPrompts
    {
        public static readonly PromptSet All = new PromptSet(
            // Primary
            new string[]
            {
                "Use Plantera’s Temple Key to enter the Jungle Temple. A Lihzahrd Power Cell at its altar summons Golem.",
                "The Jungle Temple is open to you now. Look for Power Cells in its chests or from its enemies, then use one at the Lihzahrd Altar.",
            },
            // Secondary
            new string[]
            {
                "Clear traps and give yourself room around the altar. Watch the fists and fireballs, then attack the body once the head detaches.",
                "Make the Temple chamber as safe as you can before summoning Golem. Keep moving and avoid getting pinned against the walls.",
            },
            // Related
            new string[]
            {
                "Turtle armor is a sturdy melee choice, while Shroomite armor suits ranged weapons.",
                "A Terra Blade or a strong ranged weapon can help you attack from a safer distance.",
                "Bring Greater Healing Potions and your usual combat buffs.",
            });
    }
}
