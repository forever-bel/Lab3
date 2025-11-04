using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class Robe : Armor
    {
        private double _defense;
        private GameLogger _logger;

        public Robe()
        {
            _logger = GameLogger.getInstance();
            _defense = 0.1;
        }

        public double getDefense() => _defense;

        public void use()
        {
            _logger.log("Роба блокирует немного урона");
        }
    }
}
