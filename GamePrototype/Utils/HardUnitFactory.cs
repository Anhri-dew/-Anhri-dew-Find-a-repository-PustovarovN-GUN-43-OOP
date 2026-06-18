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
    public class HardUnitFactory : IUnitFactory
    {
        public Unit CreatePlayer(string name)
        {
            var player = new Player(name, 25, 25, 5); // меньше здоровья и урона
            player.AddItemToInventory(new Weapon(8, 10, "Old Sword"));
            player.AddItemToInventory(new Armour(5, 8, "Old Armour"));
            player.AddItemToInventory(new HealthPotion("Potion"));
            return player;
        }

        public Unit CreateGoblinEnemy() => new Goblin(GameConstants.Goblin, 22, 22, 5); // сильнее
    }
}
