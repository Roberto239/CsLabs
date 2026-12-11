using System;
using System.Linq;
using System.Collections.Generic;
using NUnit.Framework;

public class ItemStackTests
{

    [Test]
    public void Split_DistributesRemainderToFirstStack()
    {
        var result = new ItemStack("Камень", 10).Split(3);

        Assert.That(
            result.Select(x => x.Count),
            Is.EqualTo(new[] { 4, 3, 3 }));
    }

    // Проверка создания стопки

    [Test]
    public void Constructor_CreatesItemStack()
    {
        ItemStack stack = new ItemStack("Камень", 25);

        Assert.That(stack.Item, Is.EqualTo("Камень"));
        Assert.That(stack.Count, Is.EqualTo(25));
    }

    [Test]
    public void Constructor_ThrowsWhenItemIsEmpty()
    {
        Assert.Throws<ArgumentException>(() =>
            new ItemStack("", 10));
    }

    [Test]
    public void Constructor_ThrowsWhenCountIsZero()
    {
        Assert.Throws<ArgumentException>(() =>
            new ItemStack("Камень", 0));
    }

    // Проверка Parse

    [Test]
    public void Parse_CreatesStackFromString()
    {
        ItemStack stack = ItemStack.Parse("Камень|25");

        Assert.That(stack.Item, Is.EqualTo("Камень"));
        Assert.That(stack.Count, Is.EqualTo(25));
    }

    [Test]
    public void Parse_ThrowsWhenFormatIsInvalid()
    {
        Assert.Throws<FormatException>(() =>
            ItemStack.Parse("Камень|25|10"));
    }

    // Проверка ToString

    [Test]
    public void ToString_ReturnsCorrectString()
    {
        ItemStack stack = new ItemStack("Факел", 40);

        Assert.That(stack.ToString(), Is.EqualTo("Факел x40"));
    }

    // Проверка объединения

    [Test]
    public void Add_CombinesStacks()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack second = new ItemStack("Камень", 40);

        ItemStack result = first + second;

        Assert.That(result.Item, Is.EqualTo("Камень"));
        Assert.That(result.Count, Is.EqualTo(65));
    }

    [Test]
    public void Add_ThrowsWhenItemsAreDifferent()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack second = new ItemStack("Факел", 40);

        Assert.Throws<ArgumentException>(() =>
        {
            var result = first + second;
        });
    }

    // Проверка вычитания

    [Test]
    public void Subtract_RemovesItems()
    {
        ItemStack stack = new ItemStack("Камень", 25);

        ItemStack result = stack - 10;

        Assert.That(result.Count, Is.EqualTo(15));
    }

    [Test]
    public void Subtract_ReturnsNullWhenAllItemsAreRemoved()
    {
        ItemStack stack = new ItemStack("Камень", 25);

        ItemStack? result = stack - 25;

        Assert.That(result, Is.Null);
    }

    [Test]
    public void Subtract_ThrowsWhenAmountIsGreaterThanCount()
    {
        ItemStack stack = new ItemStack("Камень", 25);

        Assert.Throws<ArgumentException>(() =>
        {
            var result = stack - 30;
        });
    }

    [Test]
    public void Subtract_ThrowsWhenAmountIsNegative()
    {
        ItemStack stack = new ItemStack("Камень", 25);

        Assert.Throws<ArgumentException>(() =>
        {
            var result = stack - (-5);
        });
    }

    [Test]
    public void SubtractStack_RemovesAnotherStack()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack second = new ItemStack("Камень", 10);

        ItemStack result = first - second;

        Assert.That(result.Count, Is.EqualTo(15));
    }

    [Test]
    public void SubtractStack_ThrowsWhenItemsAreDifferent()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack second = new ItemStack("Факел", 10);

        Assert.Throws<ArgumentException>(() =>
        {
            var result = first - second;
        });
    }

    // Проверка разделения

    [Test]
    public void Split_DividesWithoutRemainder()
    {
        ItemStack stack = new ItemStack("Факел", 40);

        List<ItemStack> result = stack.Split(4);

        Assert.That(
            result.Select(x => x.Count),
            Is.EqualTo(new[] { 10, 10, 10, 10 }));
    }

    [Test]
    public void Split_DistributesRemainderToFirstStack()
    {
        ItemStack stack = new ItemStack("Камень", 11);

        List<ItemStack> result = stack.Split(3);

        Assert.That(
            result.Select(x => x.Count),
            Is.EqualTo(new[] { 5, 3, 3 }));
    }

    [Test]
    public void Split_ThrowsWhenPartsAreLessThanTwo()
    {
        ItemStack stack = new ItemStack("Камень", 10);

        Assert.Throws<ArgumentException>(() =>
            stack.Split(1));
    }

    [Test]
    public void Split_ThrowsWhenPartsAreGreaterThanCount()
    {
        ItemStack stack = new ItemStack("Камень", 5);

        Assert.Throws<ArgumentException>(() =>
            stack.Split(10));
    }

    // Проверка оператора /

    [Test]
    public void Divide_UsesSplit()
    {
        ItemStack stack = new ItemStack("Камень", 10);

        List<ItemStack> result = stack / 3;

        Assert.That(
            result.Select(x => x.Count),
            Is.EqualTo(new[] { 4, 3, 3 }));
    }

    // Проверка сравнения

    [Test]
    public void Equality_ReturnsTrueForEqualStacks()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack second = new ItemStack("Камень", 25);

        Assert.That(first == second, Is.True);
    }

    [Test]
    public void Inequality_ReturnsTrueForDifferentStacks()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack second = new ItemStack("Камень", 30);

        Assert.That(first != second, Is.True);
    }

    [Test]
    public void Equality_ReturnsFalseForDifferentItems()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack second = new ItemStack("Факел", 25);

        Assert.That(first == second, Is.False);
    }

    [Test]
    public void Equals_ReturnsTrueForEqualStacks()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack second = new ItemStack("Камень", 25);

        Assert.That(first.Equals(second), Is.True);
    }

    [Test]
    public void GetHashCode_ReturnsSameValueForEqualStacks()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack second = new ItemStack("Камень", 25);

        Assert.That(first.GetHashCode(), Is.EqualTo(second.GetHashCode()));
    }
}