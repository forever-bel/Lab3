using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using System.Xml.Linq;

namespace Lab3
{
    public class Dragon : Enemy
    {
        private GameLogger _gameLogger;
        private double _resistance;

        public Dragon()
        {
            _gameLogger = GameLogger.getInstance();
            _name = "Дракон";
            _resistance = 0.2;
            _health = 100;
            _damage = 30;
        }

        public override void takeDamage(int damage)
        {
            damage = (int)Math.Round(damage * (1 - _resistance));
            _gameLogger.log($"{_name} получает {damage} урона!");
            _health -= damage;
            if (_health > 0) _gameLogger.log($"У {_name} осталось {_health} здоровья");
        }

        public override void attack(PlayableCharacter player)
        {
            _gameLogger.log("Дракон дышит огнем!");
            player.takeDamage(_damage);
        }
    }
}
