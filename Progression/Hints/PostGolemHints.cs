using System.Collections.Generic;
using Terraria;
using Terraria.ID;

namespace GuidesAdvice.Progression.Hints
{
    public static class PostGolemHints
    {
        public static readonly List<HintDefinition> All = new List<HintDefinition>
        {
            new HintDefinition("postgolem.v2.01", "Strange figures may gather outside the Dungeon now. Approach them carefully."),
            new HintDefinition("postgolem.v2.02", "The Martian Probe can be found in the outer portions of the world, especially high in the sky."),
            new HintDefinition("postgolem.v2.03", "Letting a Martian Probe detect you and escape can begin a Martian invasion."),
            new HintDefinition("postgolem.v2.04", "The Martian Saucer's attacks are easier to avoid with plenty of room to move."),
            new HintDefinition("postgolem.v2.05", "The Old One's Army has a more difficult tier available now."),
            new HintDefinition("postgolem.v2.06", "The Tavernkeep sells sentry equipment in exchange for Defender Medals.", () => NPC.AnyNPCs(NPCID.DD2Bartender)),
            new HintDefinition("postgolem.v2.07", "Beetle Husks from Golem can upgrade Turtle armor into Beetle armor."),
            new HintDefinition("postgolem.v2.08", "The upgraded armor has different chest pieces for offense and protection."),
            new HintDefinition("postgolem.v2.09", "The Solar Eclipse can be started with a Solar Tablet during the day."),
            new HintDefinition("postgolem.v2.10", "Temple creatures can drop fragments used to craft Solar Tablets."),
            new HintDefinition("postgolem.v2.11", "The Pumpkin Moon rewards clearing as many waves as you can before sunrise."),
            new HintDefinition("postgolem.v2.12", "The Frost Moon has its own wave progression and rewards."),
            new HintDefinition("postgolem.v2.13", "The Empress of Light can be summoned by defeating a Prismatic Lacewing in the Hallow."),
            new HintDefinition("postgolem.v2.14", "Prismatic Lacewings appear during the evening in the surface Hallow after Plantera."),
            new HintDefinition("postgolem.v2.15", "Duke Fishron is still worth challenging if you'd like a different set of rewards."),
            new HintDefinition("postgolem.v2.16", "The Cultist can create copies of himself. Watch carefully before choosing a target."),
            new HintDefinition("postgolem.v2.17", "A large arena near the Dungeon can help with the strange visitors there."),
            new HintDefinition("postgolem.v2.18", "The Dungeon remains a good place to look for rare drops from its tougher enemies."),
            new HintDefinition("postgolem.v2.19", "The Shroomite armor helmets favor different kinds of ranged weapons."),
            new HintDefinition("postgolem.v2.20", "Check whether your armor's set bonus suits the way you actually fight."),
        };
    }
}
