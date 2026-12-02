using System.Collections.Generic;
using Terraria;
using Terraria.ID;

namespace GuidesAdvice.Progression.Hints
{
    public static class EarlyHardmodeHints
    {
        public static readonly List<HintDefinition> All = new List<HintDefinition>
        {
            new HintDefinition("earlyhardmode.v2.01", "The world has changed quite a bit. Even familiar caves can contain much stronger enemies now."),
            new HintDefinition("earlyhardmode.v2.02", "Breaking evil altars with the hammer dropped by the Wall of Flesh can generate new ores."),
            new HintDefinition("earlyhardmode.v2.03", "The first three altars introduce three tiers of ore. Further altars give diminishing returns."),
            new HintDefinition("earlyhardmode.v2.04", "The new ore tiers require progressively stronger mining tools."),
            new HintDefinition("earlyhardmode.v2.05", "Hardmode crates caught while fishing can contain Hardmode ores and bars."),
            new HintDefinition("earlyhardmode.v2.06", "Souls of Light come from enemies in the underground Hallow. Souls of Night come from the underground evil biome."),
            new HintDefinition("earlyhardmode.v2.07", "Wyverns high in the sky can be dangerous. Give yourself room to dodge their long bodies."),
            new HintDefinition("earlyhardmode.v2.08", "The Hallow may look friendly, but don't let its appearance fool you."),
            new HintDefinition("earlyhardmode.v2.09", "The mechanical bosses can appear on their own at night. Take unusual warning messages seriously."),
            new HintDefinition("earlyhardmode.v2.10", "A Mythril or Orichalcum Anvil is used for many of the new crafting recipes."),
            new HintDefinition("earlyhardmode.v2.11", "The stronger Hardmode ores need a special forge made using a Hellforge and high-tier ore."),
            new HintDefinition("earlyhardmode.v2.12", "The underground Hallow has Crystal Shards growing on its stone."),
            new HintDefinition("earlyhardmode.v2.13", "The surface Hallow's unicorns and pixies drop useful crafting materials."),
            new HintDefinition("earlyhardmode.v2.14", "Spider nests have new inhabitants now. Their fangs can be used for summoning gear."),
            new HintDefinition("earlyhardmode.v2.15", "A Key of Light placed alone in an empty chest can turn it into a dangerous Mimic."),
            new HintDefinition("earlyhardmode.v2.16", "A Key of Night does much the same thing, but calls a creature from the world's evil biome."),
            new HintDefinition("earlyhardmode.v2.17", "Keep an eye on biome spread near your settlements. Hardmode can change their surroundings quickly."),
            new HintDefinition("earlyhardmode.v2.18", "The Underground Jungle is considerably more dangerous now, even if you knew it well before."),
            new HintDefinition("earlyhardmode.v2.19", "Mechanical boss fights often reward movement more than standing your ground."),
            new HintDefinition("earlyhardmode.v2.20", "Try keeping a separate arena away from the doors of your neighbors' homes."),
            new HintDefinition("hardmode-wings", "If you want to fly, Souls of Flight are a good place to start.", playerCondition: p => !p.HasWings),
            new HintDefinition("hardmode-life-fruit", "Life Fruit can now grow in the Jungle after your first mechanical victory.", () => NPC.downedMechBoss1 || NPC.downedMechBoss2 || NPC.downedMechBoss3, playerCondition: p => p.MaxHealth < 500),
        };
    }
}
