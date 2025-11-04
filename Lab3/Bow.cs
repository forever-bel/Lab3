using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class Bow : Weapon
    {
        private int _damage;
        private double _criticalChance;
        private int _criticalModifier;
        private GameLogger _logger;

        public Bow()
        {
            _damage = 15;
            _criticalChance = 0.3;
            _criticalModifier = 2;
            _logger = GameLogger.getInstance();
        }

        public int getDamage()
        {
            double roll = new Random().NextDouble();
            if (roll <= _criticalChance)
            {
                _logger.log("Критический урон!");
                return _damage * _criticalModifier;
            }

            return _damage;
        }

        public void use()
        {
            _logger.log("Выстрел из лука!");
        }
    }
}
