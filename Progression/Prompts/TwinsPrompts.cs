namespace GuidesAdvice.Progression.Prompts
{
    public static class TwinsPrompts
    {
        public static readonly PromptSet All = new PromptSet(
            // Primary
            new PromptEntry[]
            {
                PromptEntry.When(p => !p.HasItem(Terraria.ID.ItemID.MechanicalEye), "Remember that enormous eye? Imagine two of them, only made of metal. A Mechanical Eye used at night will bring the Twins out to meet you.", "Use the Mechanical Eye you have after dark."),
                PromptEntry.When(p => !p.HasItem(Terraria.ID.ItemID.MechanicalEye), "Take three Lenses, five iron or lead bars and six Souls of Light to a Mythril or Orichalcum Anvil. Use the Mechanical Eye you make after dark.", "Use the Mechanical Eye you have after dark."),
            },
            // Secondary
            new PromptEntry[]
            {
                "I'd focus on one eye at a time. Spazmatism gets particularly nasty once it starts breathing green fire, so don't let it get too close.",
                "You'll need plenty of room to fly or run. Try not to push both eyes into their second forms at once; one angry machine is quite enough!",
            },
            // Related
            new PromptEntry[]
            {
                PromptEntry.When(p => !p.HasWings, "Wings would help you stay clear of those flames.", "Use your wings to stay clear of those flames."),
                "If you've beaten the Destroyer, its Souls of Might can help you make a Megashark. It's a fine weapon for keeping your distance.",
                PromptEntry.When(p => p.ArmorDefense < 30, "Adamantite or Titanium armor could improve your protection.", null),
            });
    }
}
