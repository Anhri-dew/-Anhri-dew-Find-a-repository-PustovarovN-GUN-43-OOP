using GamePrototype.Combat;
using GamePrototype.Dungeon;
using GamePrototype.Units;
using GamePrototype.Utils;

namespace GamePrototype.Game
{
    public sealed class GameLoop
    {
        private Unit _player;
        private DungeonRoom _dungeon;
        private readonly CombatManager _combatManager = new CombatManager();
        private DifficultyLevel _difficulty;
        public void StartGame() 
        {
            Initialize();
            Console.WriteLine("Entering the dungeon");
            StartGameLoop();
        }

        #region Game Loop

        private void Initialize()
        {
            Console.WriteLine("Welcome, player!");

          
            Console.WriteLine("Select difficulty: 1 - Easy, 2 - Hard");
            var input = Console.ReadLine();
            _difficulty = input == "2" ? DifficultyLevel.Hard : DifficultyLevel.Easy;

            
            UnitFactoryWithDifficulty.SetDifficulty(_difficulty);

            
            var unitFactory = UnitFactoryWithDifficulty.GetFactory();

            
            IDungeonFactory dungeonFactory;
            if (_difficulty == DifficultyLevel.Easy)
            {
                dungeonFactory = new EasyDungeonFactory(unitFactory);
            }
            else
            {
                dungeonFactory = new HardDungeonFactory(unitFactory);
            }

            _dungeon = DungeonBuilderWithFactory.BuildDungeon(dungeonFactory);

            Console.WriteLine("Enter your name");
            _player = UnitFactoryWithDifficulty.CreatePlayer(Console.ReadLine());
            Console.WriteLine($"Hello {_player.Name}");
        }

        private void StartGameLoop()
        {
            var currentRoom = _dungeon;
            
            while (currentRoom.IsFinal == false) 
            {
                StartRoomEncounter(currentRoom, out var success);
                if (!success) 
                {
                    Console.WriteLine("Game over!");
                    return;
                }
                DisplayRouteOptions(currentRoom);
                while (true) 
                {
                    if (Enum.TryParse<Direction>(Console.ReadLine(), out var direction) ) 
                    {
                        if (currentRoom.Rooms.TryGetValue(direction, out var nextRoom))
                        {
                            currentRoom = nextRoom;
                            break;
                        }
                    }
                    else 
                    {
                        Console.WriteLine("Wrong direction!");
                    }
                }
            }
            Console.WriteLine($"Congratulations, {_player.Name}");
            Console.WriteLine("Result: ");
            Console.WriteLine(_player.ToString());
        }

        private void StartRoomEncounter(DungeonRoom currentRoom, out bool success)
        {
            success = true;
            if (currentRoom.Loot != null) 
            {
                _player.AddItemToInventory(currentRoom.Loot);
                Console.WriteLine($"Found {currentRoom.Loot.Name}!");
            }
            if (currentRoom.Enemy != null) 
            {
                Console.WriteLine($"A wild {currentRoom.Enemy.Name} appears!");
                if (_combatManager.StartCombat(_player, currentRoom.Enemy) == _player)
                {
                    _player.HandleCombatComplete();
                    LootEnemy(currentRoom.Enemy);
                    Console.WriteLine($"Victory! {currentRoom.Enemy.Name} is defeated!");
                }
                else
                {
                    success = false;
                }
            }

            void LootEnemy(Unit enemy)
            {
                _player.AddItemsFromUnitToInventory(enemy);
            }
        }

        private void DisplayRouteOptions(DungeonRoom currentRoom)
        {
            Console.WriteLine("Where to go?");
            foreach (var room in currentRoom.Rooms)
            {
                Console.Write($"{room.Key} - {(int) room.Key}\t");
            }
            Console.WriteLine();
        }

        
        #endregion
    }
}
