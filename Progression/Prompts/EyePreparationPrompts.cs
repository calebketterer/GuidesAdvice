using Terraria;

namespace GuidesAdvice.Progression.Prompts
{
    public static class EyePreparationPrompts
    {
        private static readonly PromptSet[] Sets = new PromptSet[16];

        public static PromptSet Get(Player player)
        {
            var state = new EyeReadiness(player);

            int key = (state.Player.MaxHealth >= 200 ? 1 : 0)
                | (state.Player.Defense >= 11 ? 2 : 0)
                | (state.PopulationReady ? 4 : 0)
                | (state.Player.HasLifeCrystal ? 8 : 0);

            return Sets[key] ??= Create(key);
        }

        private static PromptSet Create(int key)
        {
            bool health = (key & 1) != 0;
            bool defense = (key & 2) != 0;
            bool town = (key & 4) != 0;
            bool crystal = (key & 8) != 0;

            PromptEntry[] primary = !health && !defense ? new PromptEntry[]
            {
                "Let's make sure you're prepared for anything that might come next by increasing your health to at least 200 and getting at least 12 defense.",
                "Now that we have a home, let's get you better equipped. Aim for 200 maximum life and over 10 defense before venturing too far."
            } : !health ? new PromptEntry[]
            {
                "Your armor should serve you well for now. Let's get your maximum life up to at least 200 before you venture much further.",
                "You've got a decent amount of defense! I'd spend some time underground looking for Life Crystals until you have at least 200 life."
            } : !defense ? new PromptEntry[]
            {
                "You're looking much healthier! Try improving your armor and accessories until you have at least 12 defense.",
                "You've got enough life for now. A little more protection would go a long way, so aim for at least 12 defense."
            } : new PromptEntry[]
            {
                "You're looking well prepared! Let's build a few more homes and get at least four townsfolk together.",
                "You've made good progress with your equipment. We could use a few more neighbors around here, though. Let's aim for four townsfolk."
            };

            PromptEntry[] secondary = !health ? (crystal ? new PromptEntry[]
            {
                "You've already found a Life Crystal! Use it to permanently increase your maximum life by 20.",
                "That Life Crystal you're carrying won't do much good in your backpack. Use it and keep looking for more underground."
            } : new PromptEntry[]
            {
                "Look for heart-shaped crystals in underground caves. Each Life Crystal you use adds 20 to your maximum life.",
                "Bring some torches and explore the caverns. Life Crystals are scattered underground, and you'll find plenty of useful ore along the way."
            }) : !defense ? new PromptEntry[]
            {
                "Try smelting the ore you've collected into bars. You can use an anvil to turn those bars into protective armor.",
                "Check the defense shown in your inventory. Armor and accessories with the Warding modifier can help you reach 11."
            } : new PromptEntry[]
            {
                "Build a few furnished rooms like mine. The Merchant may move in once you've saved enough money, and other visitors have their own requirements.",
                "Make sure each new room has walls, a light, a table, a chair and an entrance. We'll have company before long."
            };

            var related = new System.Collections.Generic.List<PromptEntry>();

            if (!health)
                related.Add("Keep a few healing potions handy while searching for Life Crystals. Caves can be dangerous when you're starting out.");

            if (!defense)
                related.Add(PromptEntry.When(
                    p => p.ArmorDefense < 13,
                    "Gold or Platinum armor could help you reach your defense goal."
                ));

            if (!town)
                related.Add("Leave some spare rooms available for new arrivals. Finding explosives or increasing your health can attract new neighbors.");

            related.Add("Keep a few recall potions with you when exploring. It's always useful to have a quick way home.");
            related.Add("A few platforms and torches can make your usual paths through caves much safer.");

            return new PromptSet(primary, secondary, related.ToArray());
        }
    }
}
