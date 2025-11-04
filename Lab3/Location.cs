using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public abstract class Location
    {
        GameLogger _gameLogger = GameLogger.getInstance();

        public Enemy enterLocation(PlayableCharacter player)
        {
            _gameLogger.log($"{player.getName()} отправился в {getLocationName()}");

            Enemy enemy = spawnEnemy();
            _gameLogger.log($"У {player.getName()} на пути возникает {enemy.getName()}, начинается бой!");

            return enemy;
        }

        protected abstract Enemy spawnEnemy();

        protected abstract string getLocationName();
    }
}
