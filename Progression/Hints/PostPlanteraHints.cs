using System.Collections.Generic;
using Terraria;
using Terraria.ID;

namespace GuidesAdvice.Progression.Hints
{
    public static class PostPlanteraHints
    {
        public static readonly List<HintDefinition> All = new List<HintDefinition>
        {
            new HintDefinition("postplantera.v2.01", "The Temple Key opens the locked entrance in the Jungle Temple.", playerCondition: p => p.HasItem(ItemID.TempleKey)),
            new HintDefinition("postplantera.v2.02", "The Dungeon has new enemies now. Their drops are well worth investigating."),
            new HintDefinition("postplantera.v2.03", "Different Dungeon walls attract different kinds of enemies, so explore more than one section."),
            new HintDefinition("postplantera.v2.04", "Biome Keys can open their matching Dungeon chests now that Plantera is defeated."),
            new HintDefinition("postplantera.v2.05", "The Temple is full of traps. Watch for pressure plates before rushing down a hallway."),
            new HintDefinition("postplantera.v2.06", "Lihzahrds and flying snakes can drop Power Cells for the Temple altar."),
            new HintDefinition("postplantera.v2.07", "Temple chests can contain Power Cells as well."),
            new HintDefinition("postplantera.v2.08", "The Temple altar is where you can use a Power Cell to challenge its guardian."),
            new HintDefinition("postplantera.v2.09", "A Truffle Worm is unusual fishing bait found in underground mushroom regions."),
            new HintDefinition("postplantera.v2.10", "Fishing with a Truffle Worm in the ocean brings out a rather dangerous creature."),
            new HintDefinition("postplantera.v2.11", "Ectoplasm from the Dungeon is used in several powerful crafting recipes."),
            new HintDefinition("postplantera.v2.12", "The Pumpkin Moon can be summoned at night with a Pumpkin Moon Medallion."),
            new HintDefinition("postplantera.v2.13", "The Frost Moon is another difficult nighttime event with its own rewards."),
            new HintDefinition("postplantera.v2.14", "The Dungeon's Paladins can be especially dangerous when they have a clear line of attack."),
            new HintDefinition("postplantera.v2.15", "The Temple's cramped rooms can make dodging awkward. Inspect the altar room before starting a fight."),
            new HintDefinition("postplantera.v2.16", "Chlorophyte and Ectoplasm can be combined into Spectre Bars."),
            new HintDefinition("postplantera.v2.17", "The Witch Doctor has additional stock under certain conditions after Plantera falls.", () => NPC.AnyNPCs(NPCID.WitchDoctor)),
            new HintDefinition("postplantera.v2.18", "The Solar Eclipse has some new enemies now. Don't assume it will be like the last one."),
            new HintDefinition("postplantera.v2.19", "If you're hunting a particular Dungeon enemy, try changing which background wall you're near."),
            new HintDefinition("postplantera.v2.20", "Keep a clear exit from the Temple in case you need to retreat."),
        };
    }
}
