using System.Collections.Generic;
using Terraria;
using Terraria.ID;

namespace GuidesAdvice.Progression.Hints
{
    public static class PostCultistHints
    {
        public static readonly List<HintDefinition> All = new List<HintDefinition>
        {
            new HintDefinition("postcultist.v2.01", "The four Celestial Pillars each attract a different kind of enemy."),
            new HintDefinition("postcultist.v2.02", "Defeat the creatures near a pillar until its protective shield disappears."),
            new HintDefinition("postcultist.v2.03", "The Solar region punishes careless flight. Staying near the ground can help against Crawltipedes."),
            new HintDefinition("postcultist.v2.04", "The Vortex region has enemies whose attacks can interfere with your movement."),
            new HintDefinition("postcultist.v2.05", "The Nebula region has creatures that teleport and attack from unexpected directions."),
            new HintDefinition("postcultist.v2.06", "The Stardust region has enemies that multiply, so watch how quickly the crowd grows."),
            new HintDefinition("postcultist.v2.07", "You don't have to tackle the pillars in any particular order."),
            new HintDefinition("postcultist.v2.08", "Try clearing the pillar whose fragments suit your preferred fighting style first."),
            new HintDefinition("postcultist.v2.09", "The Ancient Manipulator can turn celestial fragments into powerful weapons."),
            new HintDefinition("postcultist.v2.10", "The fragments can also be used to craft a Celestial Sigil for a later rematch."),
            new HintDefinition("postcultist.v2.11", "Once the last pillar falls, there isn't much time before the final fight begins."),
            new HintDefinition("postcultist.v2.12", "Prepare a recovery spot before clearing that last pillar."),
            new HintDefinition("postcultist.v2.13", "The final creature has vulnerable eyes on its hands and head. Watch when they open."),
            new HintDefinition("postcultist.v2.14", "Keep track of the head's powerful beam and be ready to move around it."),
            new HintDefinition("postcultist.v2.15", "Once the outer eyes are defeated, the creature's core becomes vulnerable."),
            new HintDefinition("postcultist.v2.16", "The detached eyes remain a threat even after you destroy their original body parts."),
            new HintDefinition("postcultist.v2.17", "Try weakening the exposed eyes evenly so fewer detached eyes are active for long."),
            new HintDefinition("postcultist.v2.18", "A long open route gives you space to avoid the final creature's attacks."),
            new HintDefinition("postcultist.v2.19", "The Nurse can help if she's nearby and you can reach her safely.", () => NPC.AnyNPCs(NPCID.Nurse)),
            new HintDefinition("postcultist.v2.20", "Don't spend all your time looking at the target. The other projectiles can catch you by surprise."),
        };
    }
}
