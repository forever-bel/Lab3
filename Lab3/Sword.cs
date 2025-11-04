using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class Sword : Weapon
    {
        private int _damage;
        private GameLogger _logger;

        public Sword()
        {
            _damage = 20;
            _logger = GameLogger.getInstance();
        }

        public int getDamage() => _damage;

        public void use()
        {
            _logger.log("Удар мечом!");
        }
    }
}
