using System.Collections.Generic;
using Terraria;
using Terraria.ID;

namespace GuidesAdvice.Progression.Hints
{
    public static class EarlyPreHardmodeHints
    {
        public static readonly List<HintDefinition> All = new List<HintDefinition>
        {
            new HintDefinition("earlyprehardmode.v2.01", "Keep your coins in a chest before heading underground. You'll have less to lose if things go wrong.", playerCondition: p => p.Has(i => i.type == ItemID.CopperCoin || i.type == ItemID.SilverCoin || i.type == ItemID.GoldCoin || i.type == ItemID.PlatinumCoin)),
            new HintDefinition("earlyprehardmode.v2.02", "Wooden platforms let you climb back out of a shaft without blocking the way down."),
            new HintDefinition("earlyprehardmode.v2.03", "If you find a suspicious-looking patch of stone underground, check for traps before stepping on it."),
            new HintDefinition("earlyprehardmode.v2.04", "A work bench is only the beginning. A furnace lets you smelt ore, and an anvil lets you work the bars."),
            new HintDefinition("earlyprehardmode.v2.05", "You can show me a crafting material and I'll tell you what can be made from it."),
            new HintDefinition("earlyprehardmode.v2.06", "Try planting acorns on grass near home. You'll have a steady supply of wood without traveling far."),
            new HintDefinition("earlyprehardmode.v2.07", "Sunflowers make the area around them a little safer and help you move faster."),
            new HintDefinition("earlyprehardmode.v2.08", "Underground cabins often have treasure tucked away inside. Check the furniture as well as the chests."),
            new HintDefinition("earlyprehardmode.v2.09", "A bottle placed on a table makes a handy little potion-making station."),
            new HintDefinition("earlyprehardmode.v2.10", "If you're tired of walking home, a bed in a suitable room lets you set your spawn point."),
            new HintDefinition("earlyprehardmode.v2.11", "Keep an eye on the sky after dark. Fallen Stars disappear when morning comes."),
            new HintDefinition("earlyprehardmode.v2.12", "A little fishing can turn up food, useful materials and even crates."),
            new HintDefinition("earlyprehardmode.v2.13", "Try building a shelter before exploring somewhere unfamiliar at night."),
            new HintDefinition("earlyprehardmode.v2.14", "Matching armor pieces often have a useful set bonus. Check it before mixing sets."),
            new HintDefinition("earlyprehardmode.v2.15", "A campfire near your usual fighting spot helps you recover life."),
            new HintDefinition("earlyprehardmode.v2.16", "You can use ropes to explore deep shafts without taking a nasty fall."),
            new HintDefinition("earlyprehardmode.v2.17", "A chest for each kind of material makes crafting much less of a treasure hunt."),
            new HintDefinition("earlyprehardmode.v2.18", "NPCs have preferences about where they live and who lives nearby. Ask them about happiness."),
            new HintDefinition("earlyprehardmode.v2.19", "If a cave looks too dangerous, mark it on your map and come back another day."),
            new HintDefinition("earlyprehardmode.v2.20", "Don't overlook the surface caves. Sometimes the easiest treasure is just beneath your feet."),
            new HintDefinition("early.life-crystals", "Those heart-shaped crystals underground can permanently increase your life.", playerCondition: p => p.MaxHealth < 400 && !p.HasLifeCrystal),
            new HintDefinition("early.use-life-crystal", "You've found a Life Crystal! Use it to increase your maximum life.", playerCondition: p => p.MaxHealth < 400 && p.HasLifeCrystal),
            new HintDefinition("early.mana-crystals", "Three Fallen Stars make a Mana Crystal that permanently increases mana.", playerCondition: p => p.MaxMana < 200 && !p.HasManaCrystal),
            new HintDefinition("early.use-mana-crystal", "Try using that Mana Crystal you are carrying to increase your maximum mana.", playerCondition: p => p.MaxMana < 200 && p.HasManaCrystal),
            new HintDefinition("early.grappling-hook", "A hook would help you climb out of caves. Fifteen matching gems can make one at an anvil.", playerCondition: p => !p.HasGrapplingHook),
            new HintDefinition("early.equip-armor", "A little more protection would help underground. Check whether all three armor slots are filled.", playerCondition: p => !p.HasArmor),
        };
    }
}
