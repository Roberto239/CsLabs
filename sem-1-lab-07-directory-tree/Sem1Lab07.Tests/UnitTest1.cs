using System;
using NUnit.Framework;

namespace Sem1Lab07.Tests;

[TestFixture]
public class TreeBuilderTests
{
    // Проверка вложенности из задания преподавателя
    [Test]
    public void Build_PreservesNesting()
    {
        string[] lines =
        {
            "A",
            "BEGIN B",
            "BEGIN C",
            "END",
            "BEGIN D",
            "END",
            "END",
            "BEGIN E",
            "END"
        };

        TreeNode tree = TreeBuilder.Build(lines);

        Assert.That(
            tree.Children[0].Children[0].Name,
            Is.EqualTo("C"));
    }

    // Проверка корня
    [Test]
    public void Build_CreatesCorrectRoot()
    {
        string[] lines =
        {
            "A",
            "BEGIN B",
            "END"
        };

        TreeNode tree = TreeBuilder.Build(lines);

        Assert.That(tree.Name, Is.EqualTo("A"));
    }

    // Проверка количества дочерних элементов
    [Test]
    public void Build_PreservesChildrenCount()
    {
        string[] lines =
        {
            "A",
            "BEGIN B",
            "END",
            "BEGIN C",
            "END",
            "BEGIN D",
            "END"
        };

        TreeNode tree = TreeBuilder.Build(lines);

        Assert.That(tree.Children.Count, Is.EqualTo(3));
    }

    // Проверка порядка элементов
    [Test]
    public void Build_PreservesChildrenOrder()
    {
        string[] lines =
        {
            "A",
            "BEGIN B",
            "END",
            "BEGIN C",
            "END",
            "BEGIN D",
            "END"
        };

        TreeNode tree = TreeBuilder.Build(lines);

        Assert.That(tree.Children[0].Name, Is.EqualTo("B"));
        Assert.That(tree.Children[1].Name, Is.EqualTo("C"));
        Assert.That(tree.Children[2].Name, Is.EqualTo("D"));
    }

    // Проверка глубокой вложенности
    [Test]
    public void Build_HandlesDeepNesting()
    {
        string[] lines =
        {
            "A",
            "BEGIN B",
            "BEGIN C",
            "BEGIN D",
            "END",
            "END",
            "END"
        };

        TreeNode tree = TreeBuilder.Build(lines);

        Assert.That(
            tree.Children[0].Children[0].Children[0].Name,
            Is.EqualTo("D"));
    }

    // Проверка пустых строк
    [Test]
    public void Build_IgnoresEmptyLines()
    {
        string[] lines =
        {
            "A",
            "",
            "BEGIN B",
            "",
            "END",
            ""
        };

        TreeNode tree = TreeBuilder.Build(lines);

        Assert.That(tree.Children.Count, Is.EqualTo(1));
    }

    // Проверка дерева без дочерних элементов
    [Test]
    public void Build_HandlesTreeWithoutChildren()
    {
        string[] lines =
        {
            "A"
        };

        TreeNode tree = TreeBuilder.Build(lines);

        Assert.That(tree.Name, Is.EqualTo("A"));
        Assert.That(tree.Children.Count, Is.EqualTo(0));
    }

    // Проверка пустого входного массива
    [Test]
    public void Build_ThrowsWhenInputIsEmpty()
    {
        string[] lines = new string[0];

        Assert.Throws<ArgumentException>(
            () => TreeBuilder.Build(lines));
    }

    // Проверка отсутствующего END
    [Test]
    public void Build_ThrowsWhenEndIsMissing()
    {
        string[] lines =
        {
            "A",
            "BEGIN B",
            "BEGIN C",
            "END"
        };

        Assert.Throws<FormatException>(
            () => TreeBuilder.Build(lines));
    }

    // Проверка лишнего END
    [Test]
    public void Build_ThrowsWhenEndIsUnexpected()
    {
        string[] lines =
        {
            "A",
            "END"
        };

        Assert.Throws<FormatException>(
            () => TreeBuilder.Build(lines));
    }

    // Проверка неизвестной команды
    [Test]
    public void Build_ThrowsWhenCommandIsUnknown()
    {
        string[] lines =
        {
            "A",
            "UNKNOWN B"
        };

        Assert.Throws<FormatException>(
            () => TreeBuilder.Build(lines));
    }

    // Проверка повторного построения
    [Test]
    public void Build_ResetsPositionForNextTree()
    {
        string[] firstLines =
        {
            "A",
            "BEGIN B",
            "END"
        };

        string[] secondLines =
        {
            "X",
            "BEGIN Y",
            "END"
        };

        TreeBuilder.Build(firstLines);

        TreeNode tree = TreeBuilder.Build(secondLines);

        Assert.That(tree.Name, Is.EqualTo("X"));
        Assert.That(tree.Children[0].Name, Is.EqualTo("Y"));
    }

    // Проверка отсутствующего имени
    [Test]
    public void Build_ThrowsWhenNameIsMissing()
    {
        string[] lines =
        {
            "A",
            "BEGIN ",
            "END"
        };

        Assert.Throws<FormatException>(
            () => TreeBuilder.Build(lines));
    }
}