using Terraria;
using System.Linq;
using GuidesAdvice.PlayerAwareness;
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
            var capabilities = new PlayerCapabilities(LocalPlayer);
            if (player.ActivePrompts != prompts) player.ResetConversation();
            if (player.PromptStep == 0)
            {
                player.ActivePrompts = prompts;
                Main.npcChatText = Pick(prompts.Primary, capabilities);
                player.PromptStep = 1;
            }
            else if (player.PromptStep == 1)
            {
                Main.npcChatText = Pick(prompts.Secondary, capabilities);
                for (int i = 0; i < prompts.Related.Length; i++) if (prompts.Related[i].Resolve(capabilities) != null) player.RemainingRelated.Add(i);
                if (player.RemainingRelated.Count > 0) player.PromptStep = 2;
                else player.ResetConversation();
            }
            else
            {
                player.RemainingRelated.RemoveAll(i => prompts.Related[i].Resolve(capabilities) == null);
                if (player.RemainingRelated.Count == 0) { player.ResetConversation(); Main.npcChatText = "That should be enough for now. Come back if you need more advice!"; Main.DoNPCPortraitHop(); return; }
                int slot = Main.rand.Next(player.RemainingRelated.Count);
                Main.npcChatText = prompts.Related[player.RemainingRelated[slot]].Resolve(capabilities);
                player.RemainingRelated.RemoveAt(slot);
                if (player.RemainingRelated.Count == 0) player.ResetConversation();
            }
            Main.DoNPCPortraitHop();
        }

        private static string Pick(PromptEntry[] pool, PlayerCapabilities capabilities)
        {
            var eligible = pool.Select(entry => entry.Resolve(capabilities)).Where(text => text != null).ToArray();
            return eligible.Length == 0 ? "Take your time preparing before you head out." : eligible[Main.rand.Next(eligible.Length)];
        }
    }
}
