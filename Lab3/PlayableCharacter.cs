using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class PlayableCharacter
    {

        private GameLogger _logger;
        private string _name;
        private CharacterClass _characterClass;
        private Weapon _weapon;
        private Armor _armor;
        private int _health;

        private PlayableCharacter(Builder builder)
        {
            _logger = GameLogger.getInstance();
            _name = builder.Name;
            _characterClass = builder.CharacterClass;
            _weapon = builder.Weapon;
            _armor = builder.Armor;
            _health = (int)_characterClass;
        }

        public class Builder
        {
            private string _name;
            private CharacterClass _characterClass;
            private Weapon _weapon;
            private Armor _armor;

            public string Name => _name;
            public CharacterClass CharacterClass => _characterClass;
            public Weapon Weapon => _weapon;
            public Armor Armor => _armor;

            public Builder setName(String name)
            {
                _name = name;
                return this;
            }

            public Builder setCharacterClass(CharacterClass characterClass)
            {
                _characterClass = characterClass;
                return this;
            }

            public Builder setWeapon(Weapon weapon)
            {
                _weapon = weapon;
                return this;
            }

            public Builder setArmor(Armor armor)
            {
                _armor = armor;
                return this;
            }

            public PlayableCharacter build()
            {
                return new PlayableCharacter(this);
            }

        }

        public void takeDamage(int damage)
        {
            int reducedDamage = (int)Math.Round(damage * (1 - _armor.getDefense()));
            if (reducedDamage < 0) reducedDamage = 0;

            _health -= reducedDamage;
            _armor.use();
            _logger.log(_name + " получил урон: " + reducedDamage);

            if (_health > 0) _logger.log($"У {_name} осталось {_health} здоровья");
        }

        public void attack(Enemy enemy)
        {
            _logger.log($"{_name} атакует врага {enemy.getName()}");
            _weapon.use();
            enemy.takeDamage(_weapon.getDamage());
        }

        public bool isAlive()
        {
            return _health > 0;
        }
        public string getName() => _name;
    }
}
