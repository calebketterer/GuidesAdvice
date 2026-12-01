namespace GuidesAdvice.Progression.Prompts
{
    public static class EyeOfCthulhuPrompts
    {
        public static readonly PromptSet All = new PromptSet(
            // Primary
            new PromptEntry[]
            {
                "There's a creature called the Eye of Cthulhu. With our town growing and your strength improving, it has about a one-in-three chance of appearing each night until defeated.",
                PromptEntry.When(p => !p.HasItem(Terraria.ID.ItemID.SuspiciousLookingEye), "Something much bigger than a Demon Eye lurks out there: the Eye of Cthulhu. Craft a Suspicious Looking Eye from six Lenses at an evil altar and use it at night.", "Use the Suspicious Looking Eye you have after dark."),
            },
            // Secondary
            new PromptEntry[]
            {
                "You'll want somewhere to run when that thing opens its mouth! A couple of long rows of platforms should give you room to dodge.",
                PromptEntry.When(p => !p.HasItem(Terraria.ID.ItemID.SuspiciousLookingEye), "If you'd rather not wait, craft a Suspicious Looking Eye from six Lenses at a Demon or Crimson Altar. Use it just after sunset so you have time to fight.", "Use the Suspicious Looking Eye you have after dark."),
            },
            // Related
            new PromptEntry[]
            {
                PromptEntry.When(p => !p.HasWeaponDamage(12), "A Gold or Platinum bow could improve your ranged damage.", null),
                PromptEntry.When(p => p.ArmorDefense < 13, "Your armor offers limited protection. Gold or Platinum armor would be worth looking into.", "Your armor offers some protection already. Focus on dodging its charges."),
                PromptEntry.When(p => !p.Has(i => i.accessory && i.type == Terraria.ID.ItemID.HermesBoots) && !p.HasWings, "Movement accessories can help you dodge charges. Look for upgrades if you need more speed.", null),
            });
    }
}
