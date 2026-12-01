using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;

namespace GuidesAdvice.PlayerAwareness
{
    // A short-lived view of the character, evaluated only when advice is requested.
    public sealed class PlayerCapabilities
    {
        public Player Character { get; }
        public PlayerCapabilities(Player player) => Character = player;
        public int MaxHealth => Character.statLifeMax;
        public int MaxMana => Character.statManaMax;
        public int Defense => Character.statDefense;

        public IEnumerable<Item> CarriedItems()
        {
            foreach (var slots in new[] { Character.inventory, Character.armor, Character.miscEquips })
                foreach (Item item in slots)
                    if (item != null && !item.IsAir) yield return item;
        }

        public bool HasItem(int type) => Has(item => item.type == type);
        public bool Has(Func<Item, bool> predicate)
        {
            foreach (Item item in CarriedItems())
                if (predicate(item)) return true;
            return false;
        }

        public bool HasGrapplingHook => Has(item =>
            item.shoot > ProjectileID.None &&
            item.shoot < Main.projHook.Length &&
            Main.projHook[item.shoot]);
        public bool HasWings => Has(item => item.wingSlot > 0);
        public bool HasEyeSummon => HasItem(ItemID.SuspiciousLookingEye);
        public bool HasLifeCrystal => HasItem(ItemID.LifeCrystal);
        public bool HasManaCrystal => HasItem(ItemID.ManaCrystal);
        public int ArmorDefense => Character.armor[0].defense + Character.armor[1].defense + Character.armor[2].defense;
        public bool HasWeaponDamage(int damage) => Has(i => i.damage >= damage && i.pick == 0 && i.axe == 0 && i.hammer == 0);
        public bool HasPickPower(int power) => Has(i => i.pick >= power);
        public bool HasArmor => Character.armor[0].defense > 0 &&
            Character.armor[1].defense > 0 && Character.armor[2].defense > 0;
    }
}
