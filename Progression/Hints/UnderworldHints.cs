using System.Collections.Generic;
using Terraria;
using Terraria.ID;

namespace GuidesAdvice.Progression.Hints
{
    public static class UnderworldHints
    {
        public static readonly List<HintDefinition> All = new List<HintDefinition>
        {
            new HintDefinition("underworld.v2.01", "The Dungeon's locked golden chests need keys. Dungeon slimes are a good place to look for them."),
            new HintDefinition("underworld.v2.02", "A Shadow Key from the Dungeon can open more than one Shadow Chest."),
            new HintDefinition("underworld.v2.03", "Cracked Dungeon bricks can give way beneath your feet. Watch where you step."),
            new HintDefinition("underworld.v2.04", "Some Dungeon passages have dangerous traps hidden among the decorations."),
            new HintDefinition("underworld.v2.05", "Water meeting lava creates obsidian. It is useful for several protective items."),
            new HintDefinition("underworld.v2.06", "Hellstone releases lava when mined before Hardmode, so plan your escape route first."),
            new HintDefinition("underworld.v2.07", "An Obsidian Skin Potion makes mining through lava much safer."),
            new HintDefinition("underworld.v2.08", "Hellstone bars are made with Hellstone and obsidian at a Hellforge."),
            new HintDefinition("underworld.v2.09", "The Underworld stretches across the bottom of the map. A clear route through it is worth the effort."),
            new HintDefinition("underworld.v2.10", "Don't let a Guide Voodoo Doll fall into lava unless you're ready for a very serious fight."),
            new HintDefinition("underworld.v2.11", "Buildings in the Underworld can interrupt your movement. Clear a path before fighting there."),
            new HintDefinition("underworld.v2.12", "A battle that moves steadily in one direction is easier with a long, unobstructed runway."),
            new HintDefinition("underworld.v2.13", "Keep some space between your important housing and the world's evil regions before changing the world."),
            new HintDefinition("underworld.v2.14", "The Mechanic can be found tied up inside the Dungeon if you haven't rescued her yet.", () => !NPC.savedMech),
            new HintDefinition("underworld.v2.15", "Water disappears quickly in the Underworld, so don't rely on an ordinary pool to cool lava there."),
            new HintDefinition("underworld.v2.16", "Fire resistance and lava immunity aren't quite the same thing. Read the equipment descriptions carefully."),
            new HintDefinition("underworld.v2.17", "The Underworld's flying enemies can approach from either side. Keep an eye behind you."),
            new HintDefinition("underworld.v2.18", "You can relocate crafting stations to a convenient base instead of traveling to them each time."),
            new HintDefinition("underworld.v2.19", "A nearby recovery spot can save time when gathering materials near the bottom of the world."),
            new HintDefinition("underworld.v2.20", "Finish any easy surface exploration you care about before taking on the Underworld's biggest challenge."),
        };
    }
}
