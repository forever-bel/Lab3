using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class LightArmor : Armor
    {
        private double _defense;
        private GameLogger _logger;

        public LightArmor()
        {
            _logger = GameLogger.getInstance();
            _defense = 0.2;
        }

        public double getDefense() => _defense;

        public void use()
        {
            _logger.log("Легкая броня блокирует урон");
        }
    }
}
