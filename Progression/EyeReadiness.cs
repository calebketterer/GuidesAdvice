using Terraria;
using Terraria.ID;
using GuidesAdvice.PlayerAwareness;

namespace GuidesAdvice.Progression
{
    public sealed class EyeReadiness
    {
        public PlayerCapabilities Player { get; }
        public int TownPopulation { get; }
        public bool WorldHealthReady { get; }
        public bool WorldDefenseReady { get; }
        public bool PopulationReady => TownPopulation >= 4;
        public bool NaturalSpawnReady => !NPC.downedBoss1 && WorldHealthReady && WorldDefenseReady && PopulationReady;

        public EyeReadiness(Player player)
        {
            Player = new PlayerCapabilities(player);
            foreach (NPC npc in Main.npc)
                if (npc.active && (npc.townNPC || npc.type == NPCID.TravellingMerchant))
                    TownPopulation++;
            foreach (Player other in Main.player)
            {
                if (!other.active) continue;
                if (other.statLifeMax >= 200) WorldHealthReady = true;
                if (other.statDefense > 10) WorldDefenseReady = true;
            }
        }
    }
}
