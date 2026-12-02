using System.Collections.Generic;
using Terraria;
using Terraria.ID;

namespace GuidesAdvice.Progression.Hints
{
    public static class SharedUnlockHints
    {
        public static readonly List<HintDefinition> All = new List<HintDefinition>
        {
            new HintDefinition("shared.goblin-invasion", "Breaking an orb or heart in the evil biome can draw a goblin invasion once someone has 200 life.", () => NPC.downedBoss1 && !NPC.downedGoblins && WorldGen.shadowOrbSmashed),
            new HintDefinition("early.goblin-tinkerer", "Since we fought off those goblins, keep an eye out for a bound goblin in the caverns.", () => NPC.downedGoblins && !NPC.savedGoblin),
            new HintDefinition("early.accessory-combining", "The Goblin Tinkerer sells a workshop that lets you combine certain accessories.", () => NPC.savedGoblin && NPC.AnyNPCs(NPCID.GoblinTinkerer), playerCondition: p => !p.HasItem(ItemID.TinkerersWorkshop)),
            new HintDefinition("early.re-forging", "Ask the Goblin Tinkerer about reforging if you want to change an item modifier. It can get expensive!", () => NPC.savedGoblin && NPC.AnyNPCs(NPCID.GoblinTinkerer)),
        };
    }
}
