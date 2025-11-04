using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using System.Xml.Linq;

namespace Lab3
{
    public class Goblin : Enemy
    {
        private GameLogger _logger;

        public Goblin()
        {
            _logger = GameLogger.getInstance();
            _name = "Гоблин";
            _health = 50;
            _damage = 10;
        }
        public override void takeDamage(int damage)
        {
            _logger.log($"{_name} получает {damage} урона!");
            _health -= damage;
            if (_health > 0) _logger.log($"У {_name} осталось {_health} здоровья");
        }

        public override void attack(PlayableCharacter player)
        {
            _logger.log($"{_name} атакует {player.getName()}!");
            player.takeDamage(_damage);
        }
    }
}
