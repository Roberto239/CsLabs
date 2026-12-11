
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

        private Character(string name, string charClass, int maxHealth, int level, int experience, int gold, int strength, int defense)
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
        public static Character LoadFromFile(string path)
        {
            string line = File.ReadAllText(path).Trim();
            string[] charInfo = line.Split('|');
            if (charInfo.Length != 8)
            {
                throw new FormatException("Неправильный формат файла");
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
        public Character(string name, int maxHealth)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя не может быть пустым");
            }
            if (maxHealth <= 0)
            {
                throw new ArgumentException("Максимальное здоровье должно быть больше нуля");
            }
            Name = name;
            MaxHealth = maxHealth;
            Health = maxHealth;
        }
        public void TakeDamage(int damage)
        {
            if (damage < 0)
            {
                throw new ArgumentException("Урон не может быть отрицательным");
            }
            int effectiveDamage = Math.Max(0, damage - Defense);
            Health = Math.Max(0, Health - effectiveDamage);

        }
        public void Heal(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Количество восполняемого здоровья не может быть отрицательным");
            }
            Health = Math.Min(MaxHealth, Health + amount);
        }
        public void GainExperience(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Количество получаемого опыта не может быть отрицательным");
            }
            Experience += amount;
        }
        public void LevelUp()
        {
            if (Experience < ExperienceForLevelUp)
            {
                throw new InvalidOperationException("Недостаточно опыта");
            }
            Level++;
            Experience -= ExperienceForLevelUp;
            Strength++;
            Defense++;
        }
        public void GainGold(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Количество получаемого золота не может быть отрицательным");
            }
            Gold += amount;
        }
        public void SpendGold(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Количество тратимого золота не может быть отрицательным");
            }
            if (amount > Gold)
            {
                throw new InvalidOperationException("Нужно больше золота");
            }
            Gold -= amount;
        }
        public void ChooseClass(string charClass)
        {
            if (string.IsNullOrWhiteSpace(charClass))
                throw new ArgumentException("Класс не может быть пустым.");
            CharClass = charClass;
        }
        public override string ToString()
        {
            return $"{Name}(Класс: {CharClass}, HP: {Health}/{MaxHealth}, Ур: {Level}, Оп: {Experience}, Золото: {Gold}, Сила: {Strength}, Защита: {Defense})";
        }
    }
    internal class Program
    {
        static void MainMenu()
        {
            Console.WriteLine("Редактор персонажа\n1. Загрузить персонажа из файла\n2. Создать персонажа\n0. Выход");
            string choice = Console.ReadLine();
            if (choice == "1")
            {
                try
                {
                    CharacterMenu(Character.LoadFromFile("character.txt"));
                }
                catch (FileNotFoundException)
                {
                    Console.WriteLine("Файл не найден");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Файл поврежден");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }

            }
            if (choice == "2")
            {
                try
                {
                    Console.Write("Введите имя персонажа -> ");
                    string name = Console.ReadLine();
                    Console.Write("Введите класс персонажа -> ");
                    string charClass = Console.ReadLine();
                    Console.Write("Введите максимальный уровень здоровья персонажа -> ");
                    string maxHealth = Console.ReadLine();
                    Character currentCharacter = new Character(name, int.Parse(maxHealth));
                    currentCharacter.ChooseClass(charClass);
                    CharacterMenu(currentCharacter);
                }
                catch (ArgumentException)
                {
                    Console.WriteLine("Имя/Здоровье/Класс не могут быть пустыми/отрицательными");
                }
                catch (Exception)
                {
                    Console.WriteLine("Ошибка ввода");
                }
            }
            if (choice == "0")
            {
                Environment.Exit(0);
            }

        }
        static void CharacterMenu(Character currentCharacter)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine(
                        "1. Показать информацию о персонаже\n" +
                        "2. Выбрать класс персонажа\n" +
                        "3. Получить урон\n" +
                        "4. Восстановить здоровье\n" +
                        "5. Получить опыт\n" +
                        "6. Повысить уровень\n" +
                        "7. Получить золото\n" +
                        "8. Потратить золото\n" +
                        "0. Назад");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine(currentCharacter);
                            break;
                        case "2":
                            Console.Write("Введите класс персонажа -> ");
                            currentCharacter.ChooseClass(Console.ReadLine());
                            break;
                        case "3":
                            Console.Write("Введите кол-во урона -> ");
                            currentCharacter.TakeDamage(int.Parse(Console.ReadLine()));
                            break;
                        case "4":
                            Console.Write("Введите кол-во здоровья -> ");
                            currentCharacter.Heal(int.Parse(Console.ReadLine()));
                            break;
                        case "5":
                            Console.Write("Введите кол-во опыта -> ");
                            currentCharacter.GainExperience(int.Parse(Console.ReadLine()));
                            break;
                        case "6":
                            currentCharacter.LevelUp();
                            Console.WriteLine("Уровень повышен");
                            break;
                        case "7":
                            Console.Write("Введите кол-во золота -> ");
                            currentCharacter.GainGold(int.Parse(Console.ReadLine()));
                            break;
                        case "8":
                            Console.Write("Введите кол-во потраченного золота -> ");
                            currentCharacter.SpendGold(int.Parse(Console.ReadLine()));
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Неизвестная команда");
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
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка ввода");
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