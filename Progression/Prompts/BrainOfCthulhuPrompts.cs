namespace GuidesAdvice.Progression.Prompts
{
    public static class BrainOfCthulhuPrompts
    {
        public static readonly PromptSet All = new PromptSet(
            // Primary
            new PromptEntry[]
            {
                PromptEntry.When(p => !p.HasItem(Terraria.ID.ItemID.BloodySpine), "I wonder what's keeping those hearts beating beneath the Crimson. Smash three of them and you'll soon find out! A Bloody Spine can summon the Brain there too.", "Use the Bloody Spine you have in the Crimson."),
                PromptEntry.When(p => !p.HasItem(Terraria.ID.ItemID.BloodySpine), "Collect 30 Vicious Powder and 15 Vertebrae and take them to a Crimson Altar. The Bloody Spine you make will call the Brain of Cthulhu in the Crimson.", "Use the Bloody Spine you have in the Crimson."),
            },
            // Secondary
            new PromptEntry[]
            {
                "See those little creatures circling the Brain? Get rid of them first. Once they're gone, the Brain itself becomes vulnerable.",
                "When it starts appearing all around you, don't panic! Keep moving and use a weapon with good knockback to keep the real Brain away.",
            },
            // Related
            new PromptEntry[]
            {
                "Jester's Arrows are handy here. One well-aimed shot can pass through several of those little Creepers.",
                PromptEntry.When(p => p.ArmorDefense < 13, "Gold or Platinum armor could improve your protection in the Crimson.", null),
                PromptEntry.When(p => !p.HasGrapplingHook, "A grappling hook would make those caverns easier to navigate.", "Use your grappling hook to escape the cramped caverns."),
            });
    }
}
