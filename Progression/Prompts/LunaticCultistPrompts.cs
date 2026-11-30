namespace GuidesAdvice.Progression.Prompts
{
    public static class LunaticCultistPrompts
    {
        public static readonly PromptSet All = new PromptSet(
            // Primary
            new string[]
            {
                "Return to the Dungeon entrance and defeat the Cultists gathered there to summon the Lunatic Cultist.",
                "With Golem defeated, visit the Dungeon again. Attacking the group of Cultists outside begins the next encounter.",
            },
            // Secondary
            new string[]
            {
                "When the Cultist creates copies, identify the real one before attacking. Hitting a decoy can summon a dangerous dragon.",
                "Watch the Cultist’s projectiles and keep moving. Take your time when the copies appear instead of firing blindly.",
            },
            // Related
            new string[]
            {
                "Beetle armor is a strong melee option after Golem. Shroomite or Spectre armor suits other builds.",
                "A Possessed Hatchet or a strong accurate ranged weapon can help, but aim carefully during the ritual.",
                "Good wings and a clear area near the Dungeon make dodging much easier.",
            });
    }
}
