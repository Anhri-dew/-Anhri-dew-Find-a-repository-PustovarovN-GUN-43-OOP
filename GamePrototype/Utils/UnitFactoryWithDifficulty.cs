using GamePrototype.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePrototype.Utils
{
    public static class UnitFactoryWithDifficulty
    {
        private static IUnitFactory _currentFactory;

        public static void SetDifficulty(DifficultyLevel difficulty)
        {
            _currentFactory = difficulty switch
            {
                DifficultyLevel.Easy => new EasyUnitFactory(),
                DifficultyLevel.Hard => new HardUnitFactory(),
                _ => new EasyUnitFactory()
            };
        }

        public static IUnitFactory GetFactory() => _currentFactory;

        public static Unit CreatePlayer(string name) => _currentFactory.CreatePlayer(name);
        public static Unit CreateGoblinEnemy() => _currentFactory.CreateGoblinEnemy();
    }
}