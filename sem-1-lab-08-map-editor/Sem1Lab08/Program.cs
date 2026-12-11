using System;
using System.Collections.Generic;
using System.IO;

namespace Sem1Lab08
{
    public struct Position
    {
        public int x;
        public int y;

        public Position(int x, int y)
        {
            this.x = x;
            this.y = y;
        }
    }

    public struct Cell
    {
        public char cell_type;

        public static bool IsCell(char c)
        {
            if (c == '.' || c == '#' || c == 'W' || c == '~' || c == '^')
            {
                return true;
            }

            return false;
        }

        public static bool IsPlayerOnCell(Position cell_pos, Position player_cell)
        {
            if (cell_pos.x == player_cell.x && cell_pos.y == player_cell.y)
            {
                return true;
            }

            return false;
        }
    }

    public struct Player
    {
        public Position player_pos;

        // Позиция игрока для тестов преподавателя
        public Position Position
        {
            get { return player_pos; }
            set { player_pos = value; }
        }

        public static Player FindPlayer(Map map)
        {
            int p_x = 1;
            int p_y = 1;
            bool found = false;

            for (int y = 0; y < map.cells.Length; y++)
            {
                for (int x = 0; x < map.cells[y].Length; x++)
                {
                    if (map.cells[y][x].cell_type == 'P')
                    {
                        if (found)
                        {
                            throw new FormatException("На карте несколько игроков!");
                        }

                        p_x = x;
                        p_y = y;
                        found = true;

                        map.cells[y][x].cell_type = '.';
                    }
                }
            }

            return new Player
            {
                player_pos = new Position(p_x, p_y)
            };
        }

        public static Player MovePlayer(Player player, Position new_pos)
        {
            player.player_pos.x = new_pos.x;
            player.player_pos.y = new_pos.y;

            return player;
        }

        public static void CreatePlayer(Map map, Position pos)
        {
            if (WallCheck(map, pos))
            {
                throw new ArgumentException("Нельзя разместить игрока на стене или за картой.");
            }

            Player player = map.Player;
            player.player_pos = pos;
            map.Player = player;
        }

        public static bool WallCheck(Map map, Position pos)
        {
            if (pos.x < 0 || pos.y < 0 ||
                pos.y >= map.height || pos.x >= map.width)
            {
                return true;
            }

            if (map.cells[pos.y][pos.x].cell_type == '#')
            {
                return true;
            }

            return false;
        }
    }

    public class MapSnapshot
    {
        public int width;
        public int height;
        public string name;
        public Cell[][] cells;
        public Position PlayerPosition;
    }

    public class Map
    {
        public string name;
        public int width;
        public int height;
        public Cell[][] cells;
        public Player Player;

        // Загрузка карты
        public static Map Load(string path)
        {
            Map res = new Map();

            string[] file = File.ReadAllLines(path);

            if (file.Length == 0)
            {
                throw new FormatException("Файл карты пустой!");
            }

            int d_index = file[0].IndexOf('|');

            if (d_index <= 0)
            {
                throw new FormatException("Неправильный формат размера карты!");
            }

            if (!int.TryParse(file[0].Substring(0, d_index), out res.width) ||
                !int.TryParse(file[0].Substring(d_index + 1), out res.height))
            {
                throw new FormatException("Неправильные размеры карты!");
            }

            if (res.width < 3 || res.height < 3)
            {
                throw new FormatException("Размер карты должен быть не меньше 3x3!");
            }

            if (file.Length < res.height + 1)
            {
                throw new FormatException("В файле недостаточно строк карты!");
            }

            res.name = Path.GetFileNameWithoutExtension(path);

            Cell[][] cells = new Cell[res.height][];

            for (int y = 0; y < res.height; y++)
            {
                cells[y] = new Cell[res.width];

                if (file[y + 1].Length != res.width)
                {
                    throw new FormatException("Неправильная длина строки карты!");
                }

                for (int x = 0; x < res.width; x++)
                {
                    char c = file[y + 1][x];

                    if (c != 'P' && !Cell.IsCell(c))
                    {
                        throw new FormatException("Неизвестный тип клетки!");
                    }

                    cells[y][x].cell_type = c;
                }
            }

            res.cells = cells;
            res.Player = Player.FindPlayer(res);

            return res;
        }

        // Загрузка карты по имени
        public static Map LoadMap(string name)
        {
            if (File.Exists(name))
            {
                return Load(name);
            }

            return Load(name + ".txt");
        }

        // Перемещение игрока
        public void MovePlayer(Position new_pos)
        {
            if (Player.WallCheck(this, new_pos))
            {
                throw new InvalidOperationException("Нельзя переместиться в эту клетку!");
            }

            Player player = this.Player;
            player = Sem1Lab08.Player.MovePlayer(player, new_pos);
            this.Player = player;
        }

        // Создание снимка карты
        public MapSnapshot CreateSnapshot()
        {
            MapSnapshot snapshot = new MapSnapshot();

            snapshot.width = width;
            snapshot.height = height;
            snapshot.name = name;
            snapshot.PlayerPosition = Player.Position;

            snapshot.cells = new Cell[height][];

            for (int y = 0; y < height; y++)
            {
                snapshot.cells[y] = new Cell[width];

                for (int x = 0; x < width; x++)
                {
                    snapshot.cells[y][x] = cells[y][x];
                }
            }

            return snapshot;
        }

        // Восстановление снимка
        public void Restore(MapSnapshot snapshot)
        {
            width = snapshot.width;
            height = snapshot.height;
            name = snapshot.name;

            cells = new Cell[height][];

            for (int y = 0; y < height; y++)
            {
                cells[y] = new Cell[width];

                for (int x = 0; x < width; x++)
                {
                    cells[y][x] = snapshot.cells[y][x];
                }
            }

            Player player = this.Player;
            player.player_pos = snapshot.PlayerPosition;
            this.Player = player;
        }

        // Сохранение карты
        public static void SaveMap(string path, Map map, Player player)
        {
            string[] str_map = new string[map.height + 1];

            str_map[0] = $"{map.width}|{map.height}";

            for (int y = 0; y < map.height; y++)
            {
                string row = "";

                for (int x = 0; x < map.width; x++)
                {
                    if (Cell.IsPlayerOnCell(
                        new Position(x, y),
                        player.player_pos))
                    {
                        row += 'P';
                    }
                    else
                    {
                        row += map.cells[y][x].cell_type;
                    }
                }

                str_map[y + 1] = row;
            }

            File.WriteAllLines(path, str_map);
        }

        // Отображение карты
        public static void RenderMap(Map map, Player player)
        {
            for (int y = 0; y < map.cells.Length; y++)
            {
                for (int x = 0; x < map.cells[y].Length; x++)
                {
                    if (Cell.IsPlayerOnCell(
                        new Position(x, y),
                        player.player_pos))
                    {
                        Console.Write('P');
                    }
                    else
                    {
                        Console.Write(map.cells[y][x].cell_type);
                    }
                }

                Console.WriteLine();
            }
        }

        // Создание новой карты
        public static void NewMap(string path, int width, int height)
        {
            if (width < 3 || height < 3)
            {
                throw new ArgumentException("Размер карты должен быть не меньше 3x3!");
            }

            string[] emptyMap = new string[height + 1];

            emptyMap[0] = $"{width}|{height}";

            for (int y = 0; y < height; y++)
            {
                if (y == 0 || y == height - 1)
                {
                    emptyMap[y + 1] = new string('#', width);
                }
                else
                {
                    emptyMap[y + 1] = "#" + new string('.', width - 2) + "#";
                }
            }

            File.WriteAllLines(path, emptyMap);
        }

        // Изменение типа клетки
        public static void ChangeCellType(Map map, Position pos, char cellType)
        {
            if (pos.x < 0 || pos.y < 0 ||
                pos.x >= map.width || pos.y >= map.height)
            {
                throw new ArgumentOutOfRangeException();
            }

            if (!Cell.IsCell(cellType))
            {
                throw new ArgumentException("Неизвестный тип клетки!");
            }

            if (cellType == '#' &&
                Cell.IsPlayerOnCell(pos, map.Player.Position))
            {
                throw new InvalidOperationException("Игрок не может находиться в стене!");
            }

            map.cells[pos.y][pos.x].cell_type = cellType;
        }

        // Проверка совпадения двух карт
        public static bool MapCheck(Map map2, Map map, Player player, Player player2)
        {
            if (map.width != map2.width ||
                map.height != map2.height ||
                player.player_pos.x != player2.player_pos.x ||
                player.player_pos.y != player2.player_pos.y)
            {
                return false;
            }

            for (int y = 0; y < map.height; y++)
            {
                for (int x = 0; x < map.width; x++)
                {
                    if (map.cells[y][x].cell_type != map2.cells[y][x].cell_type)
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }

    internal class Program
    {
        private static MapSnapshot snapshot;

        static void LoadMenu()
        {
            while (true)
            {
                Console.WriteLine("\nРедактор карт");
                Console.WriteLine("1. Загрузить карту");
                Console.WriteLine("2. Создать пустую карту");
                Console.WriteLine("0. Выйти");
                Console.Write("Ввод: ");

                string c = Console.ReadLine();

                if (c == "0")
                {
                    return;
                }
                else if (c == "1")
                {
                    MapMenu();
                }
                else if (c == "2")
                {
                    NewMapMenu();
                }
                else
                {
                    Console.WriteLine("Неправильный ввод!");
                }
            }
        }

        static void MapMenu()
        {
            try
            {
                Console.WriteLine("Введите название карты:");
                string name = Console.ReadLine();

                Map map = Map.LoadMap(name);

                MapRedMenu(map);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Карта не найдена!");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка чтения файла карты!");
            }
        }

        static void NewMapMenu()
        {
            try
            {
                Console.WriteLine("Введите название карты:");
                string name = Console.ReadLine();

                Console.WriteLine("Введите высоту:");
                int height = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Введите ширину:");
                int width = Convert.ToInt32(Console.ReadLine());

                Map.NewMap(name + ".txt", width, height);

                Map map = Map.LoadMap(name);

                CreatePlayerMenu(map);
            }
            catch (FormatException)
            {
                Console.WriteLine("Неправильный формат ввода!");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Слишком большое значение!");
            }
            catch (ArgumentException exception)
            {
                Console.WriteLine(exception.Message);
            }
        }

        static void CreatePlayerMenu(Map map)
        {
            try
            {
                Console.WriteLine("Разместите игрока:");
                Console.Write("Координата X: ");

                int player_x = Convert.ToInt32(Console.ReadLine());

                Console.Write("Координата Y: ");

                int player_y = Convert.ToInt32(Console.ReadLine());

                Position player_pos = new Position(player_x - 1, player_y - 1);

                Player.CreatePlayer(map, player_pos);

                Map.RenderMap(map, map.Player);

                MapRedMenu(map);
            }
            catch (FormatException)
            {
                Console.WriteLine("Неправильный формат ввода!");
            }
            catch (ArgumentException exception)
            {
                Console.WriteLine(exception.Message);
            }
            catch (InvalidOperationException exception)
            {
                Console.WriteLine(exception.Message);
            }
        }

        static void MapRedMenu(Map map)
        {
            while (true)
            {
                Console.WriteLine("\nВыберите действие:");
                Console.WriteLine("0. Назад");
                Console.WriteLine("1. Переместить игрока");
                Console.WriteLine("2. Изменить клетку");
                Console.WriteLine("3. Сохранить изменения");
                Console.WriteLine("4. Сделать снимок карты");
                Console.WriteLine("5. Загрузить снимок");
                Console.WriteLine("6. Отобразить карту");
                Console.Write("Ввод: ");

                string c = Console.ReadLine();

                try
                {
                    if (c == "0")
                    {
                        return;
                    }
                    else if (c == "1")
                    {
                        MovePlayerMenu(map);
                    }
                    else if (c == "2")
                    {
                        ChangeCellMenu(map);
                    }
                    else if (c == "3")
                    {
                        Map.SaveMap(map.name + ".txt", map, map.Player);
                        Console.WriteLine("Сохранено.");
                    }
                    else if (c == "4")
                    {
                        snapshot = map.CreateSnapshot();
                        Console.WriteLine("Снимок сделан.");
                    }
                    else if (c == "5")
                    {
                        if (snapshot == null)
                        {
                            Console.WriteLine("Снимок не найден!");
                        }
                        else
                        {
                            map.Restore(snapshot);
                            Console.WriteLine("Снимок загружен.");
                        }
                    }
                    else if (c == "6")
                    {
                        Map.RenderMap(map, map.Player);
                    }
                    else
                    {
                        Console.WriteLine("Неправильный ввод!");
                    }
                }
                catch (Exception exception)
                {
                    Console.WriteLine(exception.Message);
                }
            }
        }

        static void MovePlayerMenu(Map map)
        {
            try
            {
                Console.WriteLine("Введите новые координаты игрока:");

                Console.Write("X: ");
                int x = Convert.ToInt32(Console.ReadLine());

                Console.Write("Y: ");
                int y = Convert.ToInt32(Console.ReadLine());

                Position new_pos = new Position(x - 1, y - 1);

                map.MovePlayer(new_pos);

                Map.RenderMap(map, map.Player);
            }
            catch (FormatException)
            {
                Console.WriteLine("Неправильный формат ввода!");
            }
            catch (InvalidOperationException exception)
            {
                Console.WriteLine(exception.Message);
            }
        }

        static void ChangeCellMenu(Map map)
        {
            try
            {
                Console.WriteLine("Введите координаты клетки:");

                Console.Write("X: ");
                int x = Convert.ToInt32(Console.ReadLine());

                Console.Write("Y: ");
                int y = Convert.ToInt32(Console.ReadLine());

                Position cell_pos = new Position(x - 1, y - 1);

                Console.WriteLine("Доступные типы клеток: . # W ~ ^");
                Console.Write("Новый тип: ");

                string input = Console.ReadLine();

                if (input == null || input.Length != 1)
                {
                    Console.WriteLine("Неправильный тип клетки!");
                    return;
                }

                Map.ChangeCellType(map, cell_pos, input[0]);

                Map.RenderMap(map, map.Player);
            }
            catch (FormatException)
            {
                Console.WriteLine("Неправильный формат ввода!");
            }
            catch (ArgumentException exception)
            {
                Console.WriteLine(exception.Message);
            }
            catch (InvalidOperationException exception)
            {
                Console.WriteLine(exception.Message);
            }
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            LoadMenu();
        }
    }
}