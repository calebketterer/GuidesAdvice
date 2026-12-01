using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Xna.Framework;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.RuntimeDetour;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI.Chat;

namespace GuidesAdvice.UI
{
    public class GuideChatLayout : ModSystem
    {
        private ILHook prepareHook;
        private ILHook drawHook;
        private static FieldInfo interactionsField;
        private static int compactGap = -1;
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.NonPublic;

        public override void Load()
        {
            if (Main.dedServ) return;
            try
            {
                Type type = typeof(NPCChatPanel);
                interactionsField = type.GetField("_interactions", Flags);
                var prepare = type.GetMethod("PrepareInteractions", Flags);
                var draw = type.GetMethod("DrawButtons", Flags);
                if (interactionsField == null || prepare == null || draw == null)
                    throw new InvalidOperationException("NPC chat layout members were not found.");
                prepareHook = new ILHook(prepare, PatchPrepareInteractions);
                drawHook = new ILHook(draw, PatchDrawButtons);
            }
            catch (Exception ex)
            {
                RemoveHooks();
                Mod.Logger.Warn("Guide chat layout could not be patched. Using vanilla layout. " + ex);
            }
        }

        public override void Unload()
        {
            RemoveHooks();
            interactionsField = null;
            compactGap = -1;
        }

        private void RemoveHooks()
        {
            drawHook?.Dispose();
            drawHook = null;
            prepareHook?.Dispose();
            prepareHook = null;
        }

        private static bool IsTalkingToGuide()
        {
            Player player = Main.LocalPlayer;
            if (player == null || player.sign != -1) return false;
            int index = player.talkNPC;
            return index >= 0 && index < Main.npc.Length &&
                Main.npc[index].active && Main.npc[index].type == NPCID.Guide;
        }

        private static int GetCompactGap(NPCChatPanel panel)
        {
            if (!IsTalkingToGuide()) return -1;
            var interactions = interactionsField?.GetValue(panel) as List<NPCInteraction>;
            if (interactions == null || interactions.Count != 5) return -1;
            float totalWidth = 0f;
            float largestWidth = 0f;
            foreach (NPCInteraction interaction in interactions)
            {
                if (interaction.ShowExclamation) return -1;
                Color color = Color.White;
                if (interaction.TryAddCoins(ref color, out _)) return -1;
                float width = ChatManager.GetStringSize(FontAssets.MouseText.Value,
                    interaction.GetText(), new Vector2(0.9f)).X;
                width = Math.Min(width, 260f);
                totalWidth += width;
                largestWidth = Math.Max(largestWidth, width);
            }
            const float availableWidth = 440f;
            float hoverAllowance = largestWidth / 6f;
            int gap = (int)Math.Floor((availableWidth - totalWidth - hoverAllowance) / 4f);
            return gap < 8 ? -1 : Math.Min(gap, 30);
        }

        private static void PatchPrepareInteractions(ILContext il)
        {
            var cursor = new ILCursor(il);
            if (!cursor.TryGotoNext(MoveType.After,
                i => i.MatchLdcR4(4f), i => i.OpCode == OpCodes.Div))
                throw new InvalidOperationException("Could not locate chat row calculation.");
            cursor.Index--;
            cursor.Emit(OpCodes.Pop);
            cursor.Emit(OpCodes.Ldarg_0);
            cursor.EmitDelegate<Func<NPCChatPanel, float>>(panel =>
            {
                compactGap = GetCompactGap(panel);
                return compactGap >= 0 ? 5f : 4f;
            });
        }

        private static void PatchDrawButtons(ILContext il)
        {
            var cursor = new ILCursor(il);
            if (!cursor.TryGotoNext(MoveType.After,
                i => i.MatchLdcI4(4), i => i.OpCode == OpCodes.Rem))
                throw new InvalidOperationException("Could not locate chat row wrapping.");
            cursor.Index--;
            cursor.Emit(OpCodes.Pop);
            cursor.EmitDelegate<Func<int>>(() => compactGap >= 0 ? 5 : 4);

            if (!cursor.TryGotoNext(MoveType.After,
                i => i.MatchLdcI4(4), i => i.OpCode == OpCodes.Div))
                throw new InvalidOperationException("Could not locate chat row positioning.");
            cursor.Index--;
            cursor.Emit(OpCodes.Pop);
            cursor.EmitDelegate<Func<int>>(() => compactGap >= 0 ? 5 : 4);

            if (!cursor.TryGotoNext(MoveType.After,
                i => i.OpCode == OpCodes.Ldfld &&
                    i.Operand is Mono.Cecil.FieldReference field && field.Name == "Width" &&
                    field.DeclaringType.FullName == "Microsoft.Xna.Framework.Rectangle",
                i => i.MatchLdcI4(30), i => i.OpCode == OpCodes.Add))
                throw new InvalidOperationException("Could not locate horizontal button spacing.");
            cursor.Index--;
            cursor.Emit(OpCodes.Pop);
            cursor.EmitDelegate<Func<int>>(() => compactGap >= 0 ? compactGap : 30);
        }
    }
}
