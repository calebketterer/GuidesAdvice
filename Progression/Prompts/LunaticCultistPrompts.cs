namespace GuidesAdvice.Progression.Prompts
{
    public static class LunaticCultistPrompts
    {
        public static readonly PromptSet All = new PromptSet(
            // Primary
            new PromptEntry[]
            {
                "Something odd is happening at the Dungeon entrance. A group of cultists has gathered there since Golem fell. Defeat them, but be ready for their leader!",
                "Have you seen the people chanting outside the Dungeon? I don't think they're there to admire the architecture. Defeat them to summon the Lunatic Cultist.",
            },
            // Secondary
            new PromptEntry[]
            {
                "When he makes copies of himself, take a moment to find the real one. Hitting a copy can bring something else into the fight that you won't want to meet.",
                "Keep moving when he casts his spells, and be careful with weapons that attack on their own during his ritual. You'll want to choose your target yourself.",
            },
            // Related
            new PromptEntry[]
            {
                PromptEntry.When(p => p.ArmorDefense < 50, "Beetle armor is an option for close-range fighters after Golem.", null),
                PromptEntry.When(p => !p.HasWeaponDamage(60), "The Dungeon may offer stronger weapons now.", null),
                "Once the Cultist falls, don't expect much peace. Make sure you've stocked up on potions before you challenge him.",
            });
    }
}
