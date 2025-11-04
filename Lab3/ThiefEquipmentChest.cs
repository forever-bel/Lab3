using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class ThiefEquipmentChest : EquipmentChest
    {
        public Weapon getWeapon() => new Bow();
        public Armor getArmor() => new LightArmor();
    }
}
