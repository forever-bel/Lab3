using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class HeavyArmor : Armor
    {
        private double _defense;
        private GameLogger _logger;

        public HeavyArmor()
        {
            _logger = GameLogger.getInstance();
            _defense = 0.3;
        }

        public double getDefense() => _defense;

        public void use()
        {
            _logger.log("Тяжелая броня блокирует значительную часть урона");
        }
    }
}
