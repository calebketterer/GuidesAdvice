using System.Collections.Generic;
using Terraria;
using Terraria.ID;

namespace GuidesAdvice.Progression.Hints
{
    public static class CompletedHints
    {
        public static readonly List<HintDefinition> All = new List<HintDefinition>
        {
            new HintDefinition("completed.v2.01", "Moon Lord's Luminite can be turned into bars at the Ancient Manipulator."),
            new HintDefinition("completed.v2.02", "The four celestial armor sets each favor a different fighting style."),
            new HintDefinition("completed.v2.03", "The Celestial Sigil lets you challenge Moon Lord again without repeating the pillars."),
            new HintDefinition("completed.v2.04", "If you missed optional bosses, their unique rewards are still worth looking for."),
            new HintDefinition("completed.v2.05", "Try collecting the trophies from the bosses you've defeated."),
            new HintDefinition("completed.v2.06", "Some boss masks make excellent additions to a display room."),
            new HintDefinition("completed.v2.07", "A museum of enemy banners can be a fun way to track what you've encountered."),
            new HintDefinition("completed.v2.08", "The Bestiary is a handy record of creatures you haven't discovered yet."),
            new HintDefinition("completed.v2.09", "The Zoologist's stock expands as you fill out the Bestiary.", () => NPC.AnyNPCs(NPCID.BestiaryGirl)),
            new HintDefinition("completed.v2.10", "Try building a town in a biome you rarely visit."),
            new HintDefinition("completed.v2.11", "A pylon network can make a sprawling world feel much smaller."),
            new HintDefinition("completed.v2.12", "You could make a themed fishing spot in each biome."),
            new HintDefinition("completed.v2.13", "Try collecting the paintings found in different underground structures."),
            new HintDefinition("completed.v2.14", "The Angler's quests can still lead to useful rewards and a new collection goal.", () => NPC.AnyNPCs(NPCID.Angler)),
            new HintDefinition("completed.v2.15", "Wire, switches and actuators can make some surprisingly elaborate buildings."),
            new HintDefinition("completed.v2.16", "Try making a farm for a material you use often."),
            new HintDefinition("completed.v2.17", "You can revisit events with a different fighting style for a new challenge."),
            new HintDefinition("completed.v2.18", "Build a display for the weapons and tools that carried you through the adventure."),
            new HintDefinition("completed.v2.19", "The achievement list may point you toward something you've never tried."),
            new HintDefinition("completed.v2.20", "There's no need to rush anymore. Make this world into somewhere you'd enjoy coming back to."),
        };
    }
}
