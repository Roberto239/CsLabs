using System;
using System.IO;

namespace sem_1_lab_09_rpg_character
{
    public class Character
    {
        public string Name { get; }
        public int MaxHealth { get; }
        public int Health { get; private set; }
        public string CharClass { get; private set; }
        public int Level { get; private set; }
        public int Experience { get; private set; }
        public int Gold { get; private set; }
        public int Strength { get; private set; }
        public int Defense { get; private set; }

        private const int ExperienceForLevelUp = 100;

        // Конструктор загрузки персонажа
        private Character(
            string name,
            string charClass,
            int maxHealth,
            int level,
            int experience,
            int gold,
            int strength,
            int defense)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя не может быть пустым.");

            if (string.IsNullOrWhiteSpace(charClass))
                throw new ArgumentException("Класс не может быть пустым.");

            if (maxHealth <= 0)
                throw new ArgumentException("Максимальное здоровье должно быть больше нуля.");

            if (level < 1)
                throw new ArgumentException("Уровень не может быть меньше 1.");

            if (experience < 0 || gold < 0 || strength < 0 || defense < 0)
                throw new ArgumentException("Характеристики не могут быть отрицательными.");

            Name = name;
            CharClass = charClass;
            MaxHealth = maxHealth;
            Health = maxHealth;
            Level = level;
            Experience = experience;
            Gold = gold;
            Strength = strength;
            Defense = defense;
        }

        // Загрузка персонажа из файла
        public static Character LoadFromFile(string path)
        {
            string line = File.ReadAllText(path).Trim();

            string[] charInfo = line.Split('|');

            if (charInfo.Length != 8)
            {
                throw new FormatException("Неправильный формат файла.");
            }

            return new Character(
                charInfo[0],
                charInfo[1],
                int.Parse(charInfo[2]),
                int.Parse(charInfo[3]),
                int.Parse(charInfo[4]),
                int.Parse(charInfo[5]),
                int.Parse(charInfo[6]),
                int.Parse(charInfo[7]));
        }

        // Создание нового персонажа
        public Character(string name, int maxHealth)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя не может быть пустым.");
            }

            if (maxHealth <= 0)
            {
                throw new ArgumentException("Максимальное здоровье должно быть больше нуля.");
            }

            Name = name;
            MaxHealth = maxHealth;
            Health = maxHealth;
            CharClass = "Не выбран";
            Level = 1;
            Experience = 0;
            Gold = 0;
            Strength = 0;
            Defense = 0;
        }

        // Получение урона
        public void TakeDamage(int damage)
        {
            if (damage < 0)
            {
                throw new ArgumentException("Урон не может быть отрицательным.");
            }

            int effectiveDamage = Math.Max(0, damage - Defense);

            Health = Math.Max(0, Health - effectiveDamage);
        }

        // Восстановление здоровья
        public void Heal(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Количество здоровья не может быть отрицательным.");
            }

            if (amount > MaxHealth - Health)
            {
                Health = MaxHealth;
            }
            else
            {
                Health += amount;
            }
        }

        // Получение опыта
        public void GainExperience(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Количество опыта не может быть отрицательным.");
            }

            if (amount > int.MaxValue - Experience)
            {
                throw new InvalidOperationException("Слишком большое количество опыта.");
            }

            Experience += amount;
        }

        // Повышение уровня
        public void LevelUp()
        {
            if (Experience < ExperienceForLevelUp)
            {
                throw new InvalidOperationException("Недостаточно опыта.");
            }

            if (Level == int.MaxValue ||
                Strength == int.MaxValue ||
                Defense == int.MaxValue)
            {
                throw new InvalidOperationException("Невозможно повысить характеристики.");
            }

            Level++;
            Experience -= ExperienceForLevelUp;
            Strength++;
            Defense++;
        }

        // Получение золота
        public void GainGold(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Количество золота не может быть отрицательным.");
            }

            if (amount > int.MaxValue - Gold)
            {
                throw new InvalidOperationException("Слишком большое количество золота.");
            }

            Gold += amount;
        }

        // Трата золота
        public void SpendGold(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Количество золота не может быть отрицательным.");
            }

            if (amount > Gold)
            {
                throw new InvalidOperationException("Нужно больше золота.");
            }

            Gold -= amount;
        }

        // Выбор класса персонажа
        public void ChooseClass(string charClass)
        {
            if (string.IsNullOrWhiteSpace(charClass))
            {
                throw new ArgumentException("Класс не может быть пустым.");
            }

            CharClass = charClass;
        }

        // Информация о персонаже
        public override string ToString()
        {
            return $"{Name}(Класс: {CharClass}, HP: {Health}/{MaxHealth}, Ур: {Level}, Оп: {Experience}, Золото: {Gold}, Сила: {Strength}, Защита: {Defense})";
        }
    }

    internal class Program
    {
        static void MainMenu()
        {
            Console.WriteLine(
                "Редактор персонажа\n" +
                "1. Загрузить персонажа из файла\n" +
                "2. Создать персонажа\n" +
                "0. Выход");

            string choice = Console.ReadLine() ?? "";

            if (choice == "1")
            {
                try
                {
                    CharacterMenu(Character.LoadFromFile("character.txt"));
                }
                catch (FileNotFoundException)
                {
                    Console.WriteLine("Файл не найден.");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Файл поврежден.");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Число слишком большое.");
                }
            }
            else if (choice == "2")
            {
                try
                {
                    Console.Write("Введите имя персонажа -> ");
                    string name = Console.ReadLine() ?? "";

                    Console.Write("Введите класс персонажа -> ");
                    string charClass = Console.ReadLine() ?? "";

                    Console.Write("Введите максимальное здоровье -> ");
                    string maxHealth = Console.ReadLine() ?? "";

                    if (!int.TryParse(maxHealth, out int health))
                    {
                        Console.WriteLine("Ошибка ввода здоровья.");
                        return;
                    }

                    Character currentCharacter = new Character(name, health);

                    currentCharacter.ChooseClass(charClass);

                    CharacterMenu(currentCharacter);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            else if (choice == "0")
            {
                Environment.Exit(0);
            }
            else
            {
                Console.WriteLine("Неизвестная команда.");
            }
        }

        static void CharacterMenu(Character currentCharacter)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine(
                        "\n1. Показать информацию о персонаже\n" +
                        "2. Выбрать класс персонажа\n" +
                        "3. Получить урон\n" +
                        "4. Восстановить здоровье\n" +
                        "5. Получить опыт\n" +
                        "6. Повысить уровень\n" +
                        "7. Получить золото\n" +
                        "8. Потратить золото\n" +
                        "0. Назад");

                    string choice = Console.ReadLine() ?? "";

                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine(currentCharacter);
                            break;

                        case "2":
                            Console.Write("Введите класс персонажа -> ");
                            currentCharacter.ChooseClass(Console.ReadLine() ?? "");
                            break;

                        case "3":
                            Console.Write("Введите количество урона -> ");

                            if (int.TryParse(Console.ReadLine(), out int damage))
                            {
                                currentCharacter.TakeDamage(damage);
                            }
                            else
                            {
                                Console.WriteLine("Ошибка ввода.");
                            }

                            break;

                        case "4":
                            Console.Write("Введите количество здоровья -> ");

                            if (int.TryParse(Console.ReadLine(), out int heal))
                            {
                                currentCharacter.Heal(heal);
                            }
                            else
                            {
                                Console.WriteLine("Ошибка ввода.");
                            }

                            break;

                        case "5":
                            Console.Write("Введите количество опыта -> ");

                            if (int.TryParse(Console.ReadLine(), out int experience))
                            {
                                currentCharacter.GainExperience(experience);
                            }
                            else
                            {
                                Console.WriteLine("Ошибка ввода.");
                            }

                            break;

                        case "6":
                            currentCharacter.LevelUp();
                            Console.WriteLine("Уровень повышен.");
                            break;

                        case "7":
                            Console.Write("Введите количество золота -> ");

                            if (int.TryParse(Console.ReadLine(), out int gold))
                            {
                                currentCharacter.GainGold(gold);
                            }
                            else
                            {
                                Console.WriteLine("Ошибка ввода.");
                            }

                            break;

                        case "8":
                            Console.Write("Введите количество потраченного золота -> ");

                            if (int.TryParse(Console.ReadLine(), out int spendGold))
                            {
                                currentCharacter.SpendGold(spendGold);
                            }
                            else
                            {
                                Console.WriteLine("Ошибка ввода.");
                            }

                            break;

                        case "0":
                            return;

                        default:
                            Console.WriteLine("Неизвестная команда.");
                            break;
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        static void Main(string[] args)
        {
            while (true)
            {
                MainMenu();
            }
        }
    }
}