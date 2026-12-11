using System;
using System.Collections.Generic;
using System.IO;

namespace sem_1_lab_11_inventory_stacks
{
    public class ItemStack
    {
        public string Item { get; }
        public int Count { get; }

        public ItemStack(string item, int count)
        {
            if (string.IsNullOrWhiteSpace(item))
            {
                throw new ArgumentException("Название предмета не может быть пустым");
            }

            if (count <= 0)
            {
                throw new ArgumentException("Количество должно быть больше нуля");
            }

            Item = item;
            Count = count;
        }

        public override string ToString()
        {
            return $"{Item} x{Count}";
        }

        public static ItemStack Parse(string line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                throw new ArgumentException("Пустая строка");
            }

            string[] stackInfo = line.Split('|');

            if (stackInfo.Length != 2)
            {
                throw new FormatException("Неправильный формат строки");
            }

            return new ItemStack(
                stackInfo[0],
                int.Parse(stackInfo[1]));
        }

        public ItemStack Add(ItemStack other)
        {
            if (Item != other.Item)
            {
                throw new ArgumentException("Стопки разных предметов");
            }

            if (other.Count > int.MaxValue - Count)
            {
                throw new ArgumentException("Слишком большое количество предметов");
            }

            return new ItemStack(Item, Count + other.Count);
        }

        public ItemStack? Subtract(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentException("Нельзя вычитать отрицательное число");
            }

            if (amount > Count)
            {
                throw new ArgumentException("Недостаточно предметов");
            }

            if (amount == Count)
            {
                return null;
            }

            return new ItemStack(Item, Count - amount);
        }

        public List<ItemStack> Split(int parts)
        {
            if (parts < 2)
            {
                throw new ArgumentException("Количество частей должно быть не меньше двух");
            }

            if (parts > Count)
            {
                throw new ArgumentException("Частей больше, чем предметов");
            }

            int baseCount = Count / parts;
            int remainder = Count % parts;

            List<ItemStack> result = new List<ItemStack>();

            for (int i = 0; i < parts; i++)
            {
                int currentCount = baseCount;

                if (i == 0)
                {
                    currentCount += remainder;
                }

                result.Add(new ItemStack(Item, currentCount));
            }

            return result;
        }

        public static ItemStack operator +(ItemStack a, ItemStack b)
        {
            return a.Add(b);
        }

        public static ItemStack? operator -(ItemStack a, int b)
        {
            return a.Subtract(b);
        }

        public static ItemStack? operator -(ItemStack a, ItemStack b)
        {
            if (a.Item != b.Item)
            {
                throw new ArgumentException("Стопки разных предметов");
            }

            return a - b.Count;
        }

        public static List<ItemStack> operator /(ItemStack a, int b)
        {
            return a.Split(b);
        }

        public static bool operator ==(ItemStack? a, ItemStack? b)
        {
            if (ReferenceEquals(a, b))
            {
                return true;
            }

            if (a is null || b is null)
            {
                return false;
            }

            return a.Item == b.Item && a.Count == b.Count;
        }

        public static bool operator !=(ItemStack? a, ItemStack? b)
        {
            return !(a == b);
        }

        public override bool Equals(object? obj)
        {
            return obj is ItemStack other && this == other;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Item, Count);
        }
    }

    internal class Program
    {
        static void ShowInventory(List<ItemStack> inventory)
        {
            for (int i = 0; i < inventory.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {inventory[i]}");
            }
        }

        static void Main(string[] args)
        {
            try
            {
                List<ItemStack> inventory = new List<ItemStack>();

                foreach (string line in File.ReadAllLines("stacks.txt"))
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    inventory.Add(ItemStack.Parse(line));
                }

                while (true)
                {
                    ShowInventory(inventory);

                    Console.WriteLine(
                        "\nИнвентарь:\n" +
                        "1. Создать стопку\n" +
                        "2. Объединить стопки\n" +
                        "3. Разделить стопку\n" +
                        "4. Сравнить стопки\n" +
                        "0. Выход");

                    string choice = Console.ReadLine() ?? "";

                    try
                    {
                        switch (choice)
                        {
                            case "1":
                                Console.Write("Название предмета: ");
                                string item = Console.ReadLine() ?? "";

                                Console.Write("Количество: ");
                                int count = int.Parse(Console.ReadLine() ?? "");

                                inventory.Add(new ItemStack(item, count));
                                break;

                            case "2":
                                Console.Write("Номер первой стопки: ");
                                int first = int.Parse(Console.ReadLine() ?? "") - 1;

                                Console.Write("Номер второй стопки: ");
                                int second = int.Parse(Console.ReadLine() ?? "") - 1;

                                if (first == second)
                                {
                                    throw new ArgumentException("Выбрана одна стопка дважды");
                                }

                                ItemStack merged = inventory[first] + inventory[second];

                                inventory.RemoveAt(Math.Max(first, second));
                                inventory.RemoveAt(Math.Min(first, second));
                                inventory.Add(merged);
                                break;

                            case "3":
                                Console.Write("Номер стопки: ");
                                int index = int.Parse(Console.ReadLine() ?? "") - 1;

                                Console.Write("Количество частей: ");
                                int parts = int.Parse(Console.ReadLine() ?? "");

                                List<ItemStack> divided = inventory[index].Split(parts);

                                inventory.RemoveAt(index);
                                inventory.AddRange(divided);
                                break;

                            case "4":
                                Console.Write("Номер первой стопки: ");
                                int firstCompare = int.Parse(Console.ReadLine() ?? "") - 1;

                                Console.Write("Номер второй стопки: ");
                                int secondCompare = int.Parse(Console.ReadLine() ?? "") - 1;

                                if (inventory[firstCompare] == inventory[secondCompare])
                                {
                                    Console.WriteLine("Стопки равны");
                                }
                                else
                                {
                                    Console.WriteLine("Стопки различны");
                                }

                                break;

                            case "0":
                                return;

                            default:
                                Console.WriteLine("Неизвестная команда");
                                break;
                        }
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        Console.WriteLine("Такой стопки нет в инвентаре");
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Ошибка ввода");
                    }
                    catch (OverflowException)
                    {
                        Console.WriteLine("Переполнение числа");
                    }
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Файл стартовых предметов не найден");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (FormatException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}