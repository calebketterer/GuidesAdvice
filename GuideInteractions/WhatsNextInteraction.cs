using Terraria;
using Terraria.GameContent;
using GuidesAdvice.Progression.Prompts;

namespace GuidesAdvice.GuideInteractions
{
    public class WhatsNextInteraction : NPCInteraction
    {
        public override string GetText()
        {
            var player = LocalPlayer.GetModPlayer<GuideAdvicePlayer>();
            return player.PromptStep == 1 ? "What Helps?" : player.PromptStep == 2 ? "What Else?" : "What's Next?";
        }

        public override bool Condition() => true;

        public override void Interact()
        {
            var player = LocalPlayer.GetModPlayer<GuideAdvicePlayer>();
            var prompts = PromptCatalog.Get(TalkNPC);
            if (player.ActivePrompts != prompts) player.ResetConversation();
            if (player.PromptStep == 0)
            {
                player.ActivePrompts = prompts;
                Main.npcChatText = Pick(prompts.Primary);
                player.PromptStep = 1;
            }
            else if (player.PromptStep == 1)
            {
                Main.npcChatText = Pick(prompts.Secondary);
                for (int i = 0; i < prompts.Related.Length; i++) player.RemainingRelated.Add(i);
                if (player.RemainingRelated.Count > 0) player.PromptStep = 2;
                else player.ResetConversation();
            }
            else
            {
                int slot = Main.rand.Next(player.RemainingRelated.Count);
                Main.npcChatText = prompts.Related[player.RemainingRelated[slot]];
                player.RemainingRelated.RemoveAt(slot);
                if (player.RemainingRelated.Count == 0) player.ResetConversation();
            }
            Main.DoNPCPortraitHop();
        }

        private static string Pick(string[] pool) => pool[Main.rand.Next(pool.Length)];
    }
}
