using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Xml;

namespace Sem1Lab05
{
    public class Position
    {
        public int X { get; set; }
        public int Y { get; set; }
    }

    public class SaveEntry
    {
        public string Name { get; set; }
        public string FileName { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class SaveData
    {
        public string Character { get; set; }
        public string Map { get; set; }
        public Position Position { get; set; }
        public int Health { get; set; }
        public List<string> Inventory { get; set; }
    }

    public class Program
    {
        public static List<SaveEntry> LoadIndex(string indexPath)
        {
            try
            {
                string jsonindex = File.ReadAllText(indexPath);

                List<SaveEntry> listindex =
                    JsonConvert.DeserializeObject<List<SaveEntry>>(jsonindex);

                return listindex;
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Файл индекса не найден!");
                return null;
            }
            catch (Newtonsoft.Json.JsonException)
            {
                Console.WriteLine("Ошибка чтения файла индекса!");
                return null;
            }
            catch (IOException)
            {
                Console.WriteLine("Ошибка доступа к файлу индекса!");
                return null;
            }
        }

        public static SaveData LoadSave(string savesDirectory, SaveEntry entry)
        {
            try
            {
                string jsonsave = File.ReadAllText(
                    Path.Combine(savesDirectory, entry.FileName));

                SaveData save = JsonConvert.DeserializeObject<SaveData>(jsonsave);

                if (save.Position == null)
                {
                    save.Position = new Position();
                }

                if (save.Inventory == null)
                {
                    save.Inventory = new List<string>();
                }

                return save;
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Файл сохранения не найден!");
                return null;
            }
            catch (Newtonsoft.Json.JsonException)
            {
                Console.WriteLine("Ошибка чтения файла сохранения!");
                return null;
            }
            catch (IOException)
            {
                Console.WriteLine("Ошибка доступа к файлу сохранения!");
                return null;
            }
            catch (NullReferenceException)
            {
                Console.WriteLine("Файл сохранения содержит пустые данные!");
                return null;
            }
        }

        public static void PrintSave(SaveEntry entry, SaveData save)
        {
            Console.Write(
                $"Имя сохранения - {entry.Name}\n" +
                $"Персонаж - {save.Character}\n" +
                $"Карта - {save.Map}\n" +
                $"Координаты - ({save.Position.X},{save.Position.Y})\n" +
                $"Здоровье - {save.Health}\n" +
                $"Предметы инвентаря - {string.Join(", ", save.Inventory)}\n");
        }

        public static SaveEntry FindByName(List<SaveEntry> entries, string name)
        {
            foreach (SaveEntry entry in entries)
            {
                if (string.Equals(
                    entry.Name,
                    name,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return entry;
                }
            }

            return null;
        }

        public static void SaveGame(
            string savesDirectory,
            SaveEntry entry,
            SaveData save)
        {
            Directory.CreateDirectory(savesDirectory);

            string jsonsave = JsonConvert.SerializeObject(
                save,
                Newtonsoft.Json.Formatting.Indented);

            File.WriteAllText(
                Path.Combine(savesDirectory, entry.FileName),
                jsonsave);
        }

        public static void SaveIndex(string indexPath, List<SaveEntry> entries)
        {
            string jsonindex = JsonConvert.SerializeObject(
                entries,
                Newtonsoft.Json.Formatting.Indented);

            File.WriteAllText(indexPath, jsonindex);
        }

        public static void CreateBackup(
            string savesDirectory,
            string backupsDirectory,
            SaveEntry entry)
        {
            string savePath = Path.Combine(savesDirectory, entry.FileName);
            string backupPath = Path.Combine(backupsDirectory, entry.FileName);

            if (File.Exists(savePath) == false)
            {
                Console.WriteLine("Файл сохранения не найден!");
                return;
            }

            try
            {
                Directory.CreateDirectory(backupsDirectory);

                File.Copy(savePath, backupPath, overwrite: true);

                WarningColor("Бэкап создан", ConsoleColor.Green);
            }
            catch (IOException)
            {
                WarningColor("Ошибка создания бэкапа!", ConsoleColor.Red);
            }
        }

        public static void RestoreBackup(
            string savesDirectory,
            string backupsDirectory,
            SaveEntry entry)
        {
            string backupPath = Path.Combine(backupsDirectory, entry.FileName);
            string savePath = Path.Combine(savesDirectory, entry.FileName);

            if (File.Exists(backupPath) == false)
            {
                WarningColor("Резервная копия не найдена!", ConsoleColor.Red);
                return;
            }

            try
            {
                Directory.CreateDirectory(savesDirectory);

                File.Copy(backupPath, savePath, overwrite: true);

                WarningColor("Бэкап восстановлен", ConsoleColor.Green);
            }
            catch (IOException)
            {
                WarningColor("Ошибка восстановления бэкапа!", ConsoleColor.Red);
            }
        }

        public static void DeleteSave(
            string savesDirectory,
            string indexPath,
            List<SaveEntry> entries,
            SaveEntry entry)
        {
            string savePath = Path.Combine(savesDirectory, entry.FileName);

            if (File.Exists(savePath))
            {
                File.Delete(savePath);
            }
            else
            {
                WarningColor("Файл сохранения не найден!", ConsoleColor.Red);
            }

            entries.Remove(entry);

            SaveIndex(indexPath, entries);

            WarningColor("Сохранение удалено", ConsoleColor.Green);
        }

        static void SavesMenu(List<SaveEntry> indexes, string choice)
        {
            if (choice == "1")
            {
                if (indexes.Count == 0)
                {
                    Console.WriteLine("Сохранений нет.");
                    return;
                }

                Console.WriteLine("\nСписок сохранений:");

                int i = 1;

                foreach (SaveEntry index in indexes)
                {
                    Console.WriteLine(
                        $"{i}. {index.Name} {index.FileName} {index.UpdatedAt}");

                    i++;
                }
            }
            else
            {
                WarningColor("Некорректный ввод!", ConsoleColor.Red);
            }
        }

        static SaveEntry SelectSave(List<SaveEntry> indexes)
        {
            Console.WriteLine("\nВведите имя сохранения:");
            Console.Write("Ввод: ");

            string saveName = Console.ReadLine();

            SaveEntry entry = FindByName(indexes, saveName);

            if (entry == null)
            {
                WarningColor("Сохранение не найдено!", ConsoleColor.Red);
            }

            return entry;
        }

        static void SaveActionsMenu(
            string saveAction,
            List<SaveEntry> indexes,
            string savesDirectory,
            string backupsDirectory,
            string indexPath)
        {
            SaveEntry entry = SelectSave(indexes);

            if (entry == null)
            {
                return;
            }

            SaveData save = LoadSave(savesDirectory, entry);

            if (save == null && saveAction != "6")
            {
                return;
            }

            switch (saveAction)
            {
                case "2":
                    PrintSave(entry, save);
                    break;

                case "3":
                    ChangeSave(indexes, savesDirectory, indexPath, entry, save);
                    break;

                case "4":
                    CreateBackup(savesDirectory, backupsDirectory, entry);
                    break;

                case "5":
                    RestoreBackup(savesDirectory, backupsDirectory, entry);
                    break;

                case "6":
                    DeleteSave(savesDirectory, indexPath, indexes, entry);
                    break;
            }
        }

        static void ChangeSave(
            List<SaveEntry> indexes,
            string savesDirectory,
            string indexPath,
            SaveEntry entry,
            SaveData currentSave)
        {
            Console.WriteLine(
                "\nИзменение данных сохранения:\n" +
                "Оставьте поле пустым, если не хотите его менять.");

            Console.WriteLine($"Текущая карта: {currentSave.Map}");
            Console.Write("Новая карта: ");

            string newMap = Console.ReadLine();

            if (newMap != "")
            {
                currentSave.Map = newMap;
            }

            Console.WriteLine($"Текущий X: {currentSave.Position.X}");
            Console.Write("Новый X: ");

            string newX = Console.ReadLine();

            if (newX != "")
            {
                if (int.TryParse(newX, out int x))
                {
                    currentSave.Position.X = x;
                }
                else
                {
                    WarningColor("Некорректный ввод X!", ConsoleColor.Red);
                }
            }

            Console.WriteLine($"Текущий Y: {currentSave.Position.Y}");
            Console.Write("Новый Y: ");

            string newY = Console.ReadLine();

            if (newY != "")
            {
                if (int.TryParse(newY, out int y))
                {
                    currentSave.Position.Y = y;
                }
                else
                {
                    WarningColor("Некорректный ввод Y!", ConsoleColor.Red);
                }
            }

            Console.WriteLine($"Текущее здоровье: {currentSave.Health}");
            Console.Write("Новое здоровье: ");

            string newHealth = Console.ReadLine();

            if (newHealth != "")
            {
                if (int.TryParse(newHealth, out int health))
                {
                    currentSave.Health = health;
                }
                else
                {
                    WarningColor("Некорректный ввод здоровья!", ConsoleColor.Red);
                }
            }

            Console.WriteLine(
                "Текущий инвентарь: " +
                string.Join(", ", currentSave.Inventory));

            Console.Write("Новый инвентарь через запятую: ");

            string newInventory = Console.ReadLine();

            if (newInventory != "")
            {
                List<string> newList = new List<string>();

                string[] items = newInventory.Split(',');

                foreach (string item in items)
                {
                    if (item.Trim() != "")
                    {
                        newList.Add(item.Trim());
                    }
                }

                currentSave.Inventory = newList;
            }

            try
            {
                SaveGame(savesDirectory, entry, currentSave);

                entry.UpdatedAt = DateTime.Now;

                SaveIndex(indexPath, indexes);

                WarningColor("Сохранение изменено!", ConsoleColor.Green);
            }
            catch (IOException)
            {
                WarningColor("Ошибка записи сохранения!", ConsoleColor.Red);
            }
        }

        static void WarningColor(string text, ConsoleColor color)
        {
            Console.ForegroundColor = color;

            Console.WriteLine($"\n{text}\n");

            Console.ForegroundColor = ConsoleColor.White;
        }

        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string savesDirectory = "saves";
            string backupsDirectory = "backups";
            string indexPath = "index.json";

            if (Directory.Exists(savesDirectory) == false)
            {
                Directory.CreateDirectory(savesDirectory);
            }

            if (Directory.Exists(backupsDirectory) == false)
            {
                Directory.CreateDirectory(backupsDirectory);
            }

            List<SaveEntry> indexes = LoadIndex(indexPath);

            if (indexes == null)
            {
                return;
            }

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Blue;

                Console.WriteLine("||===================||");
                Console.WriteLine("||Менеджер сохранений||");
                Console.WriteLine("||===================||\n");

                Console.ForegroundColor = ConsoleColor.White;

                Console.WriteLine(
                    "Выберите действие:\n" +
                    "1. Просмотр списка сохранений\n" +
                    "2. Просмотр сохранения\n" +
                    "3. Изменение сохранения\n" +
                    "4. Создание резервной копии\n" +
                    "5. Восстановление резервной копии\n" +
                    "6. Удаление сохранения\n" +
                    "0. Выйти");

                Console.Write("Ввод: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    SavesMenu(indexes, choice);
                }
                else if (choice == "0")
                {
                    return;
                }
                else if (choice == "2" ||
                         choice == "3" ||
                         choice == "4" ||
                         choice == "5" ||
                         choice == "6")
                {
                    SaveActionsMenu(
                        choice,
                        indexes,
                        savesDirectory,
                        backupsDirectory,
                        indexPath);
                }
                else
                {
                    WarningColor("Некорректный ввод!", ConsoleColor.Red);
                }
            }
        }
    }
}