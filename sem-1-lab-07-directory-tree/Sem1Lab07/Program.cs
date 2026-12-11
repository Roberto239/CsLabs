using System;
using System.Collections.Generic;
using System.IO;

public class TreeNode
{
    public string Name;
    public List<TreeNode> Children;

    public TreeNode(string name)
    {
        Name = name;
        Children = new List<TreeNode>();
    }
}

public static class TreeBuilder
{
    // Текущая строка
    private static int _lineIndex;

    // Текущая глубина
    private static int _depth;

    // Содержимое файла
    private static string[] _lines = new string[0];

    // Удаление пустых строк
    private static string[] Arr_Preparator(string[] lines)
    {
        var result = new List<string>();

        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].Trim() != "")
            {
                result.Add(lines[i].Trim());
            }
        }

        return result.ToArray();
    }

    // Построение дерева
    public static TreeNode Build(string[] lines)
    {
        _lines = Arr_Preparator(lines);
        _lineIndex = 0;

        if (_lines.Length == 0)
        {
            throw new ArgumentException("Файл пустой.");
        }

        TreeNode root = new TreeNode(_lines[0]);

        _lineIndex++;

        BuildChildren(root, true);

        return root;
    }

    // Добавление дочерних элементов
    private static void BuildChildren(TreeNode parent, bool isRoot)
    {
        while (_lineIndex < _lines.Length)
        {
            string line = _lines[_lineIndex];
            _lineIndex++;

            if (line == "END")
            {
                if (isRoot)
                {
                    throw new FormatException("Лишняя команда END.");
                }

                return;
            }

            if (line.StartsWith("BEGIN "))
            {
                string name = line.Substring(6).Trim();

                if (name == "")
                {
                    throw new FormatException("Не указано имя элемента.");
                }

                TreeNode child = new TreeNode(name);

                parent.Children.Add(child);

                BuildChildren(child, false);
            }
            else
            {
                throw new FormatException("Неизвестная команда: " + line);
            }
        }

        if (isRoot == false)
        {
            throw new FormatException("Отсутствует команда END.");
        }
    }

    // Получение отступа
    private static string GetIndent()
    {
        string result = "";

        for (int i = 0; i < _depth; i++)
        {
            result += "│ ";
        }

        return result;
    }

    // Вывод элемента дерева
    private static void TreeStick(int are_end, TreeNode node)
    {
        if (are_end == 1)
        {
            Console.Write(GetIndent());
            Console.WriteLine("└─" + node.Name);
        }
        else
        {
            Console.Write(GetIndent());
            Console.WriteLine("├─" + node.Name);
        }

        _depth++;

        for (int i = 0; i < node.Children.Count; i++)
        {
            if (i == node.Children.Count - 1)
            {
                TreeStick(1, node.Children[i]);
            }
            else
            {
                TreeStick(0, node.Children[i]);
            }
        }

        _depth--;
    }

    // Вывод всего дерева
    public static void PrintTree(TreeNode root)
    {
        _depth = 0;

        Console.WriteLine(root.Name);

        for (int i = 0; i < root.Children.Count; i++)
        {
            if (i == root.Children.Count - 1)
            {
                TreeStick(1, root.Children[i]);
            }
            else
            {
                TreeStick(0, root.Children[i]);
            }
        }
    }
}

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        try
        {
            string[] lines = File.ReadAllLines("tree.txt");

            TreeNode tree = TreeBuilder.Build(lines);

            TreeBuilder.PrintTree(tree);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Файл tree.txt не найден!");
        }
        catch (FormatException exception)
        {
            Console.WriteLine(exception.Message);
        }
        catch (ArgumentException exception)
        {
            Console.WriteLine(exception.Message);
        }
        catch (IOException)
        {
            Console.WriteLine("Ошибка чтения файла!");
        }

        Console.ReadLine();
    }
}