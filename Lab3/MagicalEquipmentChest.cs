using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class MagicalEquipmentChest : EquipmentChest
    {
        public Weapon getWeapon() => new Staff();
        public Armor getArmor() => new Robe();
    }
}
