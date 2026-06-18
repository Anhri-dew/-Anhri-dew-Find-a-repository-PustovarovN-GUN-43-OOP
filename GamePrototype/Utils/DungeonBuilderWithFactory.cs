using GamePrototype.Dungeon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePrototype.Utils
{
    public static class DungeonBuilderWithFactory
    {
        public static DungeonRoom BuildDungeon(IDungeonFactory factory)
        {
            return factory.CreateDungeon();
        }
    }
}
