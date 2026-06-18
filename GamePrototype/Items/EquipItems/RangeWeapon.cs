using GamePrototype.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePrototype.Items.EquipItems
{
    public sealed class RangeWeapon : EquipItem
    {
        public uint Damage { get; }
        public uint Range { get; } // дополнительный параметр для дальнобойного оружия

        public RangeWeapon(uint damage, uint range, uint durability, string name) : base(durability, name)
        {
            Damage = damage;
            Range = range;
        }

        public override EquipSlot Slot => EquipSlot.RangeWeapon;
    }
}
