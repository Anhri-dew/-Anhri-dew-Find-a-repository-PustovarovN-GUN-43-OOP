using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems;
using GamePrototype.Utils;
using System.Text;

namespace GamePrototype.Units
{
    public sealed class Player : Unit
    {
        private readonly Dictionary<EquipSlot, EquipItem> _equipment = new();

        public Player(string name, uint health, uint maxHealth, uint baseDamage) : base(name, health, maxHealth, baseDamage)
        {            
        }

        public override uint GetUnitDamage()
        {
            uint totalDamage = BaseDamage;

            // Проверяем оружие ближнего боя
            if (_equipment.TryGetValue(EquipSlot.Weapon, out var weaponItem) && weaponItem is Weapon weapon)
            {
                totalDamage += weapon.Damage;
            }

            // Проверяем дальнобойное оружие
            if (_equipment.TryGetValue(EquipSlot.RangeWeapon, out var rangeItem) && rangeItem is RangeWeapon rangeWeapon)
            {
                totalDamage += rangeWeapon.Damage;
            }

            return totalDamage;
        }

        public override void HandleCombatComplete()
        {
            var items = Inventory.Items;
            for (int i = items.Count - 1; i >= 0; i--)
            {
                if (items[i] is EconomicItem economicItem) 
                {
                    UseEconomicItem(economicItem);
                    Inventory.TryRemove(items[i]);
                }
            }
        }

        public override void AddItemToInventory(Item item)
        {
            if (item is EquipItem equipItem)
            {
                
                if (_equipment.ContainsKey(equipItem.Slot))
                {
                    var oldItem = _equipment[equipItem.Slot];
                    
                    if (!Inventory.TryAdd(oldItem))
                    {
                        Console.WriteLine($"Inventory full! Cannot replace {oldItem.Name}");
                        return;
                    }
                    Console.WriteLine($"Unequipped {oldItem.Name}");
                }

                
                _equipment[equipItem.Slot] = equipItem;
                Console.WriteLine($"Equipped {equipItem.Name} in {equipItem.Slot} slot");
                return;
            }

            
            base.AddItemToInventory(item);
        }

        private void UseEconomicItem(EconomicItem economicItem)
        {
            if (economicItem is HealthPotion healthPotion)
            {
                Health += healthPotion.HealthRestore;
                if (Health > MaxHealth) Health = MaxHealth;
                Console.WriteLine($"Used {healthPotion.Name}, health restored to {Health}");
            }
            else if (economicItem is Grindstone grindstone)
            {
                UseGrindstone();
            }
        }

        private void UseGrindstone()
        {
            if (_equipment.TryGetValue(EquipSlot.Weapon, out var weaponItem) && weaponItem is Weapon weapon)
            {
                weapon.Repair(5); // восстанавливаем 5 прочности
                Console.WriteLine($"Used Grindstone on {weapon.Name}. Durability restored to {weapon.Durability}");
            }
            else
            {
                Console.WriteLine("No weapon equipped to use Grindstone on!");
            }
        }

        protected override uint CalculateAppliedDamage(uint damage)
        {
            if (_equipment.TryGetValue(EquipSlot.Armour, out var item) && item is Armour armour)
            {
                
                var reducedDamage = (uint)(damage * (1 - armour.Defence / 100f));

                armour.ReduceDurability(1);
                Console.WriteLine($"{armour.Name} durability reduced to {armour.Durability}");

                
                if (armour.Durability == 0)
                {
                    _equipment.Remove(EquipSlot.Armour);
                    Console.WriteLine($"{armour.Name} was destroyed!");
                }

                return reducedDamage;
            }
            return damage;
        }

        public override string ToString()
        {
            var builder = new StringBuilder();
            builder.AppendLine(Name);
            builder.AppendLine($"Health {Health}/{MaxHealth}");
            builder.AppendLine("Equipment:");
            foreach (var slot in _equipment)
            {
                var item = slot.Value;
                builder.AppendLine($"- {slot.Key}: {item.Name} (Durability: {item.Durability})");
            }

            builder.AppendLine("Loot:");
            var items = Inventory.Items;
            for (int i = 0; i < items.Count; i++)
            {
                builder.AppendLine($"[{items[i].Name}] : {items[i].Amount}");
            }
            return builder.ToString();
        }

        
    }
}
