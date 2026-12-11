using NUnit.Framework;

namespace Sem1Lab06.Tests;

public class MonitorTests
{
    // Проверка из методички преподавателя
    [Test]
    public void RenderGraph_HasTwentyColumns()
    {
        Assert.That(
            Monitor.RenderGraph(new[] { 0, 50, 100 }).Length,
            Is.EqualTo(20));
    }

    // Проверка пустого массива
    [Test]
    public void RenderGraph_EmptyArray_ReturnsTwentySpaces()
    {
        string result = Monitor.RenderGraph(new int[0]);

        Assert.That(result, Is.EqualTo(new string(' ', 20)));
    }

    // Проверка массива с положительными значениями
    [Test]
    public void RenderGraph_PositiveValues_AreMarked()
    {
        int[] data = { 0, 50, 100 };

        string expected = " ✞✞" + new string(' ', 17);

        Assert.That(Monitor.RenderGraph(data), Is.EqualTo(expected));
    }

    // Проверка нулевых значений
    [Test]
    public void RenderGraph_ZeroValues_ReturnsSpaces()
    {
        int[] data = new int[20];

        string result = Monitor.RenderGraph(data);

        Assert.That(result, Is.EqualTo(new string(' ', 20)));
    }

    // Проверка отрицательных значений
    [Test]
    public void RenderGraph_NegativeValues_ReturnsSpaces()
    {
        int[] data = { -10, -5, -1 };

        string result = Monitor.RenderGraph(data);

        Assert.That(result, Is.EqualTo(new string(' ', 20)));
    }

    // Проверка массивов разной длины
    [TestCase(0)]
    [TestCase(1)]
    [TestCase(3)]
    [TestCase(10)]
    [TestCase(20)]
    [TestCase(25)]
    public void RenderGraph_AlwaysReturnsTwentyColumns(int size)
    {
        int[] data = new int[size];

        string result = Monitor.RenderGraph(data);

        Assert.That(result.Length, Is.EqualTo(20));
    }

    // Проверка, что исходный массив не изменяется
    [Test]
    public void RenderGraph_DoesNotChangeOriginalArray()
    {
        int[] data = { 10, 20, 30 };
        int[] original = { 10, 20, 30 };

        Monitor.RenderGraph(data);

        Assert.That(data, Is.EqualTo(original));
    }

    // Проверка, что значения после двадцатого элемента игнорируются
    [Test]
    public void RenderGraph_IgnoresElementsAfterTwentieth()
    {
        int[] data = new int[21];
        data[20] = 100;

        string result = Monitor.RenderGraph(data);

        Assert.That(result, Is.EqualTo(new string(' ', 20)));
    }
}