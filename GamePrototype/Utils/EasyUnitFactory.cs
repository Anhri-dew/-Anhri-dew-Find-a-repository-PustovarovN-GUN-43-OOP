using GamePrototype.Items.EconomicItems;
using GamePrototype.Items.EquipItems;
using GamePrototype.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePrototype.Utils
{
    public class EasyUnitFactory : IUnitFactory
    {
        public Unit CreatePlayer(string name)
        {
            var player = new Player(name, 40, 40, 8); // больше здоровья и урона
            player.AddItemToInventory(new Weapon(12, 20, "Steel Sword"));
            player.AddItemToInventory(new Armour(15, 15, "Steel Armour"));
            player.AddItemToInventory(new Helmet(8, 10, "Steel Helmet"));
            player.AddItemToInventory(new RangeWeapon(10, 25, 15, "Long Bow"));
            player.AddItemToInventory(new HealthPotion("Potion"));
            player.AddItemToInventory(new HealthPotion("Potion")); // две зелья
            return player;
        }

        public Unit CreateGoblinEnemy() => new Goblin(GameConstants.Goblin, 14, 14, 2); // слабее
    }
}
