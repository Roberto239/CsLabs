using System;
using System.Collections.Generic;
using System.IO;
using System.Diagnostics;

namespace sem_1_lab_10_game_server
{
    public class Player
    {
        private const int MaxHealth = 100;

        public string Login { get; }
        public int Level { get; private set; }
        public int Health { get; private set; }
        public bool IsOnline { get; private set; }

        public Player(string login, int level, int health, bool isOnline)
        {
            if (string.IsNullOrWhiteSpace(login))
            {
                throw new ArgumentException("Логин не может быть пустым");
            }

            if (level <= 0)
            {
                throw new ArgumentException("Уровень не может быть меньше либо равен нулю");
            }

            if (health < 0)
            {
                throw new ArgumentException("Здоровье не может быть меньше нуля");
            }

            if (health > MaxHealth)
            {
                throw new ArgumentException($"Здоровье не может быть больше {MaxHealth}");
            }

            Login = login;
            Level = level;
            Health = health;
            IsOnline = isOnline;
        }

        // Создание игрока из строки файла
        public static Player Parse(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                throw new FormatException("Строка пуста");
            }

            string[] playerInfo = line.Split('|');

            if (playerInfo.Length != 4)
            {
                throw new FormatException("Неверный формат строки");
            }

            return new Player(
                playerInfo[0],
                int.Parse(playerInfo[1]),
                int.Parse(playerInfo[2]),
                bool.Parse(playerInfo[3]));
        }

        // Подключение игрока
        public void Connect()
        {
            if (IsOnline)
            {
                throw new InvalidOperationException("Игрок уже в сети");
            }

            IsOnline = true;
        }

        // Отключение игрока
        public void Disconnect()
        {
            if (!IsOnline)
            {
                throw new InvalidOperationException("Игрок уже не в сети");
            }

            IsOnline = false;
        }

        // Получение урона
        public void TakeDamage(int damage)
        {
            if (damage < 0)
            {
                throw new ArgumentException("Урон не может быть отрицательным");
            }

            Health = Math.Max(0, Health - damage);
        }

        // Восстановление здоровья
        public void Heal(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Количество восполняемого здоровья не может быть отрицательным");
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

        // Повышение уровня
        public void LevelUp()
        {
            if (Level == int.MaxValue)
            {
                throw new InvalidOperationException("Невозможно повысить уровень");
            }

            Level++;
        }

        public override string ToString()
        {
            string onlineOrNot = "";

            if (!IsOnline)
            {
                onlineOrNot = "Не";
            }

            return $"{Login}(HP: {Health}/{MaxHealth}, Ур: {Level},{onlineOrNot} В сети )";
        }
    }

    public class GameServer
    {
        private readonly List<Player> _players = new();
        private readonly Dictionary<string, Player> _playersByLogin = new();

        // Добавление игрока
        public void AddPlayer(Player player)
        {
            if (player == null)
            {
                throw new ArgumentException("Игрок не может быть пустым");
            }

            if (_playersByLogin.ContainsKey(player.Login))
            {
                throw new ArgumentException("Такой игрок уже существует");
            }

            _players.Add(player);
            _playersByLogin.Add(player.Login, player);
        }

        // Подключение игрока
        public void Connect(string login)
        {
            FindByLogin(login).Connect();
        }

        // Отключение игрока
        public void Disconnect(string login)
        {
            FindByLogin(login).Disconnect();
        }

        // Поиск игрока по логину через словарь
        public Player FindByLogin(string login)
        {
            if (!_playersByLogin.TryGetValue(login, out Player player))
            {
                throw new ArgumentException("Такой игрок не найден");
            }

            return player;
        }

        // Поиск игрока по логину через список
        public Player FindPlayerByList(string login)
        {
            foreach (Player player in _players)
            {
                if (player.Login == login)
                {
                    return player;
                }
            }

            throw new ArgumentException("Такой игрок не найден");
        }

        // Вывод информации обо всех игроках
        public List<string> GetPlayersInfo()
        {
            List<string> playersList = new List<string>();

            foreach (Player player in _players)
            {
                playersList.Add(player.ToString());
            }

            return playersList;
        }

        // Загрузка игроков из файла
        public void LoadFromFile(string path)
        {
            string[] lines = File.ReadAllLines(path);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                AddPlayer(Player.Parse(line));
            }
        }

        // Создание сервера и загрузка игроков
        public static GameServer Load(string path)
        {
            GameServer server = new GameServer();

            server.LoadFromFile(path);

            return server;
        }
    }

    internal class Program
    {
        static Player CreateNewPlayerMenu()
        {
            Console.Write("Введите логин -> ");

            string login = Console.ReadLine();

            return new Player(login, 1, 100, true);
        }

        static void PlayerMenu(Player player)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine(
                        $"{player}\n" +
                        "1. Изменить характеристики игрока\n" +
                        "2. Отключить игрока\n" +
                        "3. Подключить игрока\n" +
                        "0. Назад");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            ChangePlayerStatsMenu(player);
                            break;

                        case "2":
                            player.Disconnect();
                            Console.WriteLine("Успешно");
                            break;

                        case "3":
                            player.Connect();
                            Console.WriteLine("Успешно");
                            break;

                        case "0":
                            return;

                        default:
                            Console.WriteLine("Неизвестная команда");
                            break;
                    }
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        static void ChangePlayerStatsMenu(Player player)
        {
            while (true)
            {
                try
                {
                    Console.WriteLine(
                        $"{player}\n" +
                        "1. Получить урон\n" +
                        "2. Восстановить здоровье\n" +
                        "3. Поднять уровень\n" +
                        "0. Назад");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            Console.Write("Введите количество полученного урона -> ");

                            int damage = int.Parse(Console.ReadLine());

                            player.TakeDamage(damage);
                            break;

                        case "2":
                            Console.Write("Введите количество восстановленного здоровья -> ");

                            int heal = int.Parse(Console.ReadLine());

                            player.Heal(heal);
                            break;

                        case "3":
                            player.LevelUp();

                            Console.WriteLine("Уровень повышен");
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

        // Сравнение скорости поиска через список и словарь
        static void SpeedTest(GameServer server)
        {
            Console.Write("Введите логин игрока для поиска -> ");

            string login = Console.ReadLine();

            const int iterations = 10000;

            Stopwatch stopwatch1 = Stopwatch.StartNew();

            for (int i = 0; i < iterations; i++)
            {
                server.FindByLogin(login);
            }

            stopwatch1.Stop();

            Stopwatch stopwatch2 = Stopwatch.StartNew();

            for (int i = 0; i < iterations; i++)
            {
                server.FindPlayerByList(login);
            }

            stopwatch2.Stop();

            Console.WriteLine(
                $"Поиск завершен:\n" +
                $"По словарю: {stopwatch1.Elapsed.TotalMilliseconds} миллисекунд\n" +
                $"По списку: {stopwatch2.Elapsed.TotalMilliseconds} миллисекунд");
        }

        static void Main(string[] args)
        {
            GameServer server = new GameServer();

            while (true)
            {
                try
                {
                    Console.WriteLine(
                        "\nИгровой сервер\n" +
                        "1. Вывести список всех игроков\n" +
                        "2. Загрузить игроков из файла\n" +
                        "3. Подключить нового игрока\n" +
                        "4. Найти игрока по логину\n" +
                        "5. Тест скорости\n" +
                        "0. Выход");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            foreach (string line in server.GetPlayersInfo())
                            {
                                Console.WriteLine(line);
                            }

                            break;

                        case "2":
                            server.LoadFromFile("players.csv");
                            Console.WriteLine("Успешно");
                            break;

                        case "3":
                            server.AddPlayer(CreateNewPlayerMenu());
                            Console.WriteLine("Успешно");
                            break;

                        case "4":
                            Console.Write("Введите логин -> ");

                            string login = Console.ReadLine();

                            PlayerMenu(server.FindByLogin(login));
                            break;

                        case "5":
                            SpeedTest(server);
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
                catch (FormatException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (FileNotFoundException)
                {
                    Console.WriteLine("Файл не найден");
                }
            }
        }
    }
}