using System.Collections.Generic;
using Terraria;
using Terraria.ID;

namespace GuidesAdvice.Progression.Hints
{
    public static class PostMechHints
    {
        public static readonly List<HintDefinition> All = new List<HintDefinition>
        {
            new HintDefinition("postmech.v2.01", "Small pink bulbs can now grow in the underground Jungle. Be careful not to break one by accident."),
            new HintDefinition("postmech.v2.02", "Give yourself plenty of room around a pink bulb before breaking it."),
            new HintDefinition("postmech.v2.03", "Life Fruit grows in the underground Jungle and can raise your permanent life beyond 400.", playerCondition: p => p.MaxHealth < 500),
            new HintDefinition("postmech.v2.04", "The mechanical bosses drop Hallowed Bars and different kinds of souls. Check what those materials can make."),
            new HintDefinition("postmech.v2.05", "A Drax or Pickaxe Axe can mine Chlorophyte in the underground Jungle.", playerCondition: p => !p.HasPickPower(200)),
            new HintDefinition("postmech.v2.06", "Chlorophyte slowly spreads into nearby mud, so you can leave some behind to grow."),
            new HintDefinition("postmech.v2.07", "The Steampunker can help with biome spread if she has moved into town.", () => NPC.AnyNPCs(NPCID.Steampunker)),
            new HintDefinition("postmech.v2.08", "The Clentaminator uses different solutions to change large stretches of terrain.", () => NPC.AnyNPCs(NPCID.Steampunker)),
            new HintDefinition("postmech.v2.09", "Plantera becomes much more dangerous outside the underground Jungle. Keep the fight in its home territory."),
            new HintDefinition("postmech.v2.10", "Clear small pockets of mud around your Jungle routes so you can move freely."),
            new HintDefinition("postmech.v2.11", "Chlorophyte armor has different headpieces for different fighting styles."),
            new HintDefinition("postmech.v2.12", "Turtle shells from Jungle turtles are used in a protective armor set."),
            new HintDefinition("postmech.v2.13", "The Jungle's narrow corridors can make it difficult to dodge larger enemies."),
            new HintDefinition("postmech.v2.14", "A hook can help with sharp turns in cramped spaces if you use one.", playerCondition: p => p.HasGrapplingHook),
            new HintDefinition("postmech.v2.15", "When making a Jungle arena, leave enough solid terrain nearby for the biome to remain intact."),
            new HintDefinition("postmech.v2.16", "Hallowed armor's set bonus can help you avoid an occasional hit."),
            new HintDefinition("postmech.v2.17", "The Steampunker sells teleporters if she's available. They can connect distant spots using wire.", () => NPC.AnyNPCs(NPCID.Steampunker)),
            new HintDefinition("postmech.v2.18", "Harvesting a little Chlorophyte from several deposits leaves more room for it to regrow."),
            new HintDefinition("postmech.v2.19", "Keep the route to your Jungle arena clear so you can return if a fight goes poorly."),
            new HintDefinition("postmech.v2.20", "Take a look at your accessory modifiers before a difficult battle."),
        };
    }
}
