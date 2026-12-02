using System.Collections.Generic;
using Terraria;
using Terraria.ID;

namespace GuidesAdvice.Progression.Hints
{
    public static class DungeonHints
    {
        public static readonly List<HintDefinition> All = new List<HintDefinition>
        {
            new HintDefinition("dungeon.v2.01", "The old man at the Dungeon entrance has something to tell you after dark."),
            new HintDefinition("dungeon.v2.02", "Don't venture too far into the Dungeon while its guardian is still around."),
            new HintDefinition("dungeon.v2.03", "The Jungle has plenty of useful plants and materials, but its narrow tunnels can be treacherous."),
            new HintDefinition("dungeon.v2.04", "Bee hives in the underground Jungle are fragile places. Be careful what you break inside."),
            new HintDefinition("dungeon.v2.05", "Honey can help you recover life, though moving through it is rather slow."),
            new HintDefinition("dungeon.v2.06", "Jungle spores glow in the darkness. Look for them among the grass underground."),
            new HintDefinition("dungeon.v2.07", "Stingers and vines from Jungle creatures are useful crafting materials."),
            new HintDefinition("dungeon.v2.08", "The evil biome bosses drop materials used to make stronger mining tools."),
            new HintDefinition("dungeon.v2.09", "A large open area outside the Dungeon gives you more room to avoid the guardian's attacks."),
            new HintDefinition("dungeon.v2.10", "A row of platforms at different heights is more useful than one long flat floor against flying enemies."),
            new HintDefinition("dungeon.v2.11", "Some enemies can attack through walls. A little distance is better protection than a thin barrier."),
            new HintDefinition("dungeon.v2.12", "Fishing in different biomes can turn up different kinds of catches and crates."),
            new HintDefinition("dungeon.v2.13", "The Angler has a new fishing request each day. His rewards can help with future fishing trips.", () => NPC.AnyNPCs(NPCID.Angler)),
            new HintDefinition("dungeon.v2.14", "Try placing herb seeds in planter boxes so you can harvest them without digging up the ground."),
            new HintDefinition("dungeon.v2.15", "A room with a bed near a distant adventure site can save quite a walk."),
            new HintDefinition("dungeon.v2.16", "If you're exploring the Jungle, leave some plants growing for your next visit."),
            new HintDefinition("dungeon.v2.17", "The ocean at either edge of the world has its own treasures beneath the waves."),
            new HintDefinition("dungeon.v2.18", "A rainstorm changes which creatures you'll encounter above ground."),
            new HintDefinition("dungeon.v2.19", "You can use a piggy bank to keep your savings safer than carrying them around."),
            new HintDefinition("dungeon.v2.20", "Check the crafting recipes for materials dropped by the bosses you've already defeated."),
        };
    }
}
