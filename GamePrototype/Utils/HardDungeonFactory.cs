using GamePrototype.Dungeon;
using GamePrototype.Items.EconomicItems;
using GamePrototype.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePrototype.Utils
{
    public class HardDungeonFactory : IDungeonFactory
    {
        private readonly IUnitFactory _unitFactory;

        public HardDungeonFactory(IUnitFactory unitFactory)
        {
            _unitFactory = unitFactory;
        }

        public DungeonRoom CreateDungeon()
        {
            var enter = new DungeonRoom("Enter");
            var monsterRoom1 = new DungeonRoom("Monster1", _unitFactory.CreateGoblinEnemy());
            var monsterRoom2 = new DungeonRoom("Monster2", _unitFactory.CreateGoblinEnemy());
            var emptyRoom = new DungeonRoom("Empty");
            var lootRoom = new DungeonRoom("Loot1", new Gold());
            var lootStoneRoom = new DungeonRoom("Loot1", new Grindstone(GameConstants.Grindstone));
            var trapRoom = new DungeonRoom("Trap", new Goblin("Trap Goblin", 25, 25, 6));
            var finalRoom = new DungeonRoom("Final", new Goblin("Boss Goblin", 30, 30, 8));

            enter.TrySetDirection(Direction.Right, monsterRoom1);
            enter.TrySetDirection(Direction.Left, emptyRoom);

            monsterRoom1.TrySetDirection(Direction.Forward, lootRoom);
            monsterRoom1.TrySetDirection(Direction.Left, trapRoom);

            emptyRoom.TrySetDirection(Direction.Forward, lootStoneRoom);

            lootRoom.TrySetDirection(Direction.Forward, monsterRoom2);
            trapRoom.TrySetDirection(Direction.Forward, monsterRoom2);

            monsterRoom2.TrySetDirection(Direction.Forward, finalRoom);
            lootStoneRoom.TrySetDirection(Direction.Forward, finalRoom);

            return enter;
        }
    }
}

