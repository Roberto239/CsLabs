using NUnit.Framework;
using Sem1Lab08;
using System;
using System.IO;
using System.Numerics;

public class MapTests
{
    private string testDirectory;

    [SetUp]
    public void SetUp()
    {
        testDirectory = Path.Combine(
            Path.GetTempPath(),
            "MapTests-" + Guid.NewGuid());

        Directory.CreateDirectory(testDirectory);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(testDirectory))
        {
            Directory.Delete(testDirectory, true);
        }
    }

    // Создание тестовой карты
    private Map CreateTestMap()
    {
        string path = Path.Combine(testDirectory, "test_map.txt");

        string[] lines =
        {
            "5|4",
            "#####",
            "#P..#",
            "#...#",
            "#####"
        };

        File.WriteAllLines(path, lines);

        return Map.Load(path);
    }

    // Оригинальный тест преподавателя
    [Test]
    public void Restore_ReturnsSavedPlayerPosition()
    {
        var map = Map.Load("map.txt");
        var snapshot = map.CreateSnapshot();

        map.MovePlayer(new Position(2, 2));

        map.Restore(snapshot);

        Assert.That(
            map.Player.Position,
            Is.EqualTo(snapshot.PlayerPosition));
    }

    // Проверка загрузки размеров карты
    [Test]
    public void Load_ReadsMapDimensions()
    {
        Map map = CreateTestMap();

        Assert.That(map.width, Is.EqualTo(5));
        Assert.That(map.height, Is.EqualTo(4));
    }

    // Проверка поиска игрока
    [Test]
    public void Load_FindsPlayerPosition()
    {
        Map map = CreateTestMap();

        Assert.That(map.Player.Position, Is.EqualTo(new Position(1, 1)));
    }

    // Проверка удаления символа игрока из массива клеток
    [Test]
    public void Load_ReplacesPlayerCellWithGround()
    {
        Map map = CreateTestMap();

        Assert.That(map.cells[1][1].cell_type, Is.EqualTo('.'));
    }

    // Проверка перемещения игрока
    [Test]
    public void MovePlayer_ChangesPlayerPosition()
    {
        Map map = CreateTestMap();

        map.MovePlayer(new Position(2, 1));

        Assert.That(map.Player.Position, Is.EqualTo(new Position(2, 1)));
    }

    // Проверка запрета перемещения в стену
    [Test]
    public void MovePlayer_ThrowsWhenMovingIntoWall()
    {
        Map map = CreateTestMap();

        Assert.Throws<InvalidOperationException>(() =>
            map.MovePlayer(new Position(0, 0)));
    }

    // Проверка выхода за границы карты
    [Test]
    public void MovePlayer_ThrowsWhenMovingOutsideMap()
    {
        Map map = CreateTestMap();

        Assert.Throws<InvalidOperationException>(() =>
            map.MovePlayer(new Position(10, 10)));
    }

    // Проверка создания снимка позиции игрока
    [Test]
    public void CreateSnapshot_SavesPlayerPosition()
    {
        Map map = CreateTestMap();

        MapSnapshot snapshot = map.CreateSnapshot();

        Assert.That(
            snapshot.PlayerPosition,
            Is.EqualTo(new Position(1, 1)));
    }

    // Проверка восстановления клеток карты
    [Test]
    public void Restore_ReturnsSavedCells()
    {
        Map map = CreateTestMap();

        MapSnapshot snapshot = map.CreateSnapshot();

        Map.ChangeCellType(map, new Position(2, 2), 'W');

        map.Restore(snapshot);

        Assert.That(map.cells[2][2].cell_type, Is.EqualTo('.'));
    }

    // Проверка независимости снимка от исходной карты
    [Test]
    public void CreateSnapshot_CreatesIndependentCells()
    {
        Map map = CreateTestMap();

        MapSnapshot snapshot = map.CreateSnapshot();

        Map.ChangeCellType(map, new Position(2, 2), 'W');

        Assert.That(snapshot.cells[2][2].cell_type, Is.EqualTo('.'));
    }

    // Проверка создания новой карты
    [Test]
    public void NewMap_CreatesCorrectDimensions()
    {
        string path = Path.Combine(testDirectory, "new_map.txt");

        Map.NewMap(path, 6, 5);

        Map map = Map.Load(path);

        Assert.That(map.width, Is.EqualTo(6));
        Assert.That(map.height, Is.EqualTo(5));
    }

    // Проверка стен по краям новой карты
    [Test]
    public void NewMap_CreatesWallsOnBorders()
    {
        string path = Path.Combine(testDirectory, "new_map.txt");

        Map.NewMap(path, 6, 5);

        Map map = Map.Load(path);

        for (int x = 0; x < map.width; x++)
        {
            Assert.That(map.cells[0][x].cell_type, Is.EqualTo('#'));
            Assert.That(map.cells[map.height - 1][x].cell_type, Is.EqualTo('#'));
        }
    }

    // Проверка сохранения и загрузки карты
    [Test]
    public void SaveMap_SavesPlayerPosition()
    {
        Map map = CreateTestMap();

        map.MovePlayer(new Position(2, 1));

        string path = Path.Combine(testDirectory, "saved_map.txt");

        Map.SaveMap(path, map, map.Player);

        Map loadedMap = Map.Load(path);

        Assert.That(
            loadedMap.Player.Position,
            Is.EqualTo(new Position(2, 1)));
    }

    // Проверка изменения клетки
    [Test]
    public void ChangeCellType_ChangesCell()
    {
        Map map = CreateTestMap();

        Map.ChangeCellType(map, new Position(2, 2), 'W');

        Assert.That(map.cells[2][2].cell_type, Is.EqualTo('W'));
    }

    // Проверка запрета создания стены под игроком
    [Test]
    public void ChangeCellType_ThrowsWhenChangingPlayerCellToWall()
    {
        Map map = CreateTestMap();

        Assert.Throws<InvalidOperationException>(() =>
            Map.ChangeCellType(map, new Position(1, 1), '#'));
    }

    // Проверка правильности типов клеток
    [Test]
    public void IsCell_ChecksCellTypes()
    {
        Assert.That(Cell.IsCell('.'), Is.True);
        Assert.That(Cell.IsCell('#'), Is.True);
        Assert.That(Cell.IsCell('W'), Is.True);
        Assert.That(Cell.IsCell('A'), Is.False);
    }

    // Проверка размещения игрока
    [Test]
    public void CreatePlayer_ChangesPlayerPosition()
    {
        Map map = CreateTestMap();

        Player.CreatePlayer(map, new Position(2, 2));

        Assert.That(
            map.Player.Position,
            Is.EqualTo(new Position(2, 2)));
    }

    // Проверка независимости двух снимков
    [Test]
    public void Snapshots_DoNotChangeEachOther()
    {
        Map map = CreateTestMap();

        MapSnapshot firstSnapshot = map.CreateSnapshot();

        Map.ChangeCellType(map, new Position(2, 2), 'W');

        MapSnapshot secondSnapshot = map.CreateSnapshot();

        Map.ChangeCellType(map, new Position(2, 2), '^');

        map.Restore(firstSnapshot);

        Assert.That(firstSnapshot.cells[2][2].cell_type, Is.EqualTo('.'));
        Assert.That(secondSnapshot.cells[2][2].cell_type, Is.EqualTo('W'));
    }

    // Проверка неправильного размера новой карты
    [Test]
    public void NewMap_ThrowsWhenDimensionsAreTooSmall()
    {
        string path = Path.Combine(testDirectory, "small_map.txt");

        Assert.Throws<ArgumentException>(() =>
            Map.NewMap(path, 2, 2));
    }
}