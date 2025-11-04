using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class Staff : Weapon
    {
        private int _damage;
        private double _scatter;
        private GameLogger _logger;

        public Staff()
        {
            _damage = 25;
            _scatter = 0.2;
            _logger = GameLogger.getInstance();
        }

        public int getDamage()
        {
            double roll = new Random().NextDouble();
            double factor = 1 + _scatter * (roll * 2 - 1);

            return (int)Math.Round(_damage * factor);
        }

        public void use()
        {
            _logger.log("Воздух накаляется, из посоха вылетает огненный шар!");
        }
    }
}
