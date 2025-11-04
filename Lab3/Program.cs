using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Lab3
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Создайте своего персонажа:");
            Console.WriteLine("Введите имя:");
            string name = Console.ReadLine();

            Console.WriteLine("Выберите класс из списка: " + string.Join(", ", Enum.GetNames(typeof(CharacterClass))));
            CharacterClass characterClass = (CharacterClass)Enum.Parse(typeof(CharacterClass), Console.ReadLine());

            EquipmentChest startingEquipmentChest = getChest(characterClass);
            Armor startingArmor = startingEquipmentChest.getArmor();
            Weapon startingWeapon = startingEquipmentChest.getWeapon();

            PlayableCharacter player =
                new PlayableCharacter.Builder()
                    .setName(name)
                    .setCharacterClass(characterClass)
                    .setArmor(startingArmor)
                    .setWeapon(startingWeapon)
                    .build();

            GameLogger gameLogger = GameLogger.getInstance();
            gameLogger.log($"{player.getName()} очнулся на распутье!");

            Console.WriteLine($"Куда вы двинетесь? Выберите локацию: {Forest._name}, {DragonBarrow._name}");
            string locationName = Console.ReadLine();
            Location location = getLocation(locationName);

            Enemy enemy = location.enterLocation(player);

            Random random = new Random();
            while (player.isAlive() && enemy.isAlive())
            {
                Console.WriteLine("Введите что-нибудь чтобы атаковать!");
                Console.ReadLine();
                player.attack(enemy);

                if (!enemy.isAlive()) break;

                bool stunned = random.Next(2) == 0;
                if (stunned)
                {
                    gameLogger.log($"{enemy.getName()} был оглушен атакой {player.getName()}!");
                    continue;
                }
                enemy.attack(player);
            }

            if (!player.isAlive())
            {
                gameLogger.log($"{player.getName()} был убит...");
                return;
            }

            gameLogger.log($"Злой {enemy.getName()} был побежден! {player.getName()} отправился дальше по тропе судьбы...");
        }

        private static EquipmentChest getChest(CharacterClass characterClass)
        {
            switch (characterClass)
            {
                case CharacterClass.MAGE:
                    return new MagicalEquipmentChest();
                case CharacterClass.WARRIOR:
                    return new WarriorEquipmentChest();
                case CharacterClass.THIEF:
                    return new ThiefEquipmentChest();
                default:
                    throw new ArgumentException();
            }
        }

        private static Location getLocation(string locationName)
        {
            switch (locationName.ToLower(CultureInfo.InvariantCulture))
            {
                case Forest._name:
                    return new Forest();
                case DragonBarrow._name:
                    return new DragonBarrow();
                default:
                    throw new ArgumentException();
            }
        }
    }
}
