using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class WarriorEquipmentChest : EquipmentChest
    {
        public Weapon getWeapon() => new Sword();
        public Armor getArmor() => new HeavyArmor();
    }
}
