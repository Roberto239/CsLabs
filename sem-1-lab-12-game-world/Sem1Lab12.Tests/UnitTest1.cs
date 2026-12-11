using System;
using System.IO;
using System.Text;
using NUnit.Framework;
using GameReplay;

public class WorldTests
{
    private string _testDirectory;
    private string _worldPath;
    private string _interactionsPath;

    [SetUp]
    public void SetUp()
    {
        _testDirectory = Path.Combine(
            Path.GetTempPath(),
            "WorldTests-" + Guid.NewGuid());

        Directory.CreateDirectory(_testDirectory);

        _worldPath = Path.Combine(
            TestContext.CurrentContext.TestDirectory,
            "world.txt");

        _interactionsPath = Path.Combine(
            TestContext.CurrentContext.TestDirectory,
            "interactions.txt");
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_testDirectory))
        {
            Directory.Delete(_testDirectory, true);
        }
    }

    private static World LoadWorld()
    {
        string path = Path.Combine(
            TestContext.CurrentContext.TestDirectory,
            "world.txt");

        return World.Load(path);
    }


    [Test]
    public void Interact_ChangesPlayerHealthDependingOnObject()
    {
        World world = LoadWorld();

        GameObject monster = world.FindAt(5, 1)!;
        GameObject campfire = world.FindAt(5, 4)!;

        monster.Interact(world.Player);

        Assert.That(world.Player.Health, Is.EqualTo(20));

        campfire.Interact(world.Player);

        Assert.That(world.Player.Health, Is.EqualTo(25));
    }

    [Test]
    public void Interact_TwiceWithSameChest_ReportsDifferentResults()
    {
        World world = LoadWorld();

        GameObject chest = world.FindAt(7, 3)!;

        string firstResult = chest.Interact(world.Player);
        string secondResult = chest.Interact(world.Player);

        Assert.That(secondResult, Is.Not.EqualTo(firstResult));
    }

    // Проверка загрузки мира

    [Test]
    public void Load_CreatesCorrectWorldDimensions()
    {
        World world = LoadWorld();

        Assert.That(world.Width, Is.EqualTo(12));
        Assert.That(world.Height, Is.EqualTo(7));
    }

    [Test]
    public void Load_CreatesPlayerWithThirtyHealth()
    {
        World world = LoadWorld();

        Assert.That(world.Player.Health, Is.EqualTo(30));
    }

    [Test]
    public void Load_CreatesMonster()
    {
        World world = LoadWorld();

        GameObject monster = world.FindAt(5, 1);

        Assert.That(monster, Is.Not.Null);
        Assert.That(monster.MapSymbol, Is.EqualTo('M'));
    }

    [Test]
    public void Load_CreatesCampFire()
    {
        World world = LoadWorld();

        GameObject campfire = world.FindAt(5, 4);

        Assert.That(campfire, Is.Not.Null);
        Assert.That(campfire.MapSymbol, Is.EqualTo('F'));
    }

    [Test]
    public void Load_CreatesChest()
    {
        World world = LoadWorld();

        GameObject chest = world.FindAt(7, 3);

        Assert.That(chest, Is.Not.Null);
        Assert.That(chest.MapSymbol, Is.EqualTo('C'));
    }

    // Проверка поиска объектов

    [Test]
    public void FindAt_ReturnsNullForEmptyCell()
    {
        World world = LoadWorld();

        Assert.That(world.FindAt(2, 2), Is.Null);
    }

    [Test]
    public void FindAt_ReturnsNullOutsideMap()
    {
        World world = LoadWorld();

        Assert.That(world.FindAt(12, 2), Is.Null);
        Assert.That(world.FindAt(-1, 2), Is.Null);
        Assert.That(world.FindAt(2, -1), Is.Null);
    }

    // Проверка монстра

    [Test]
    public void Monster_DealsTenDamage()
    {
        World world = LoadWorld();

        world.FindAt(5, 1)!.Interact(world.Player);

        Assert.That(world.Player.Health, Is.EqualTo(20));
    }

    [Test]
    public void Monster_DoesNotMakeHealthNegative()
    {
        World world = LoadWorld();

        world.Player.TakeDamage(25);

        world.FindAt(5, 1)!.Interact(world.Player);

        Assert.That(world.Player.Health, Is.EqualTo(0));
    }

    // Проверка костра

    [Test]
    public void CampFire_RestoresFiveHealth()
    {
        World world = LoadWorld();

        world.Player.TakeDamage(10);

        world.FindAt(5, 4)!.Interact(world.Player);

        Assert.That(world.Player.Health, Is.EqualTo(25));
    }

    [Test]
    public void CampFire_DoesNotExceedMaximumHealth()
    {
        World world = LoadWorld();

        world.FindAt(5, 4)!.Interact(world.Player);

        Assert.That(world.Player.Health, Is.EqualTo(30));
    }

    [Test]
    public void CampFire_CanHealPlayerFromZeroHealth()
    {
        World world = LoadWorld();

        world.Player.TakeDamage(30);

        world.FindAt(5, 4)!.Interact(world.Player);

        Assert.That(world.Player.Health, Is.EqualTo(5));
    }

    // Проверка сундука

    [Test]
    public void Chest_ChangesSymbolAfterOpening()
    {
        World world = LoadWorld();

        GameObject chest = world.FindAt(7, 3)!;

        chest.Interact(world.Player);

        Assert.That(chest.MapSymbol, Is.EqualTo('c'));
    }

    [Test]
    public void Chest_DoesNotOpenAgain()
    {
        World world = LoadWorld();

        GameObject chest = world.FindAt(7, 3)!;

        string firstResult = chest.Interact(world.Player);
        string secondResult = chest.Interact(world.Player);

        Assert.That(firstResult, Is.Not.EqualTo(secondResult));
        Assert.That(chest.MapSymbol, Is.EqualTo('c'));
    }

    // Проверка строк карты

    [Test]
    public void GetMapRows_ReturnsSevenRows()
    {
        World world = LoadWorld();

        Assert.That(world.GetMapRows().Count, Is.EqualTo(7));
    }

    [Test]
    public void GetMapRows_ContainsObjects()
    {
        World world = LoadWorld();

        var rows = world.GetMapRows();

        Assert.That(rows[1][5], Is.EqualTo('M'));
        Assert.That(rows[3][7], Is.EqualTo('C'));
        Assert.That(rows[4][5], Is.EqualTo('F'));
        Assert.That(rows[2][3], Is.EqualTo('P'));
    }

    // Проверка GameSession

    [Test]
    public void GameSession_CreatesInitialFrame()
    {
        GameSession session = new GameSession(
            _worldPath,
            _interactionsPath);

        ReplayFrame frame = session.GetFrame();

        Assert.That(frame.Health, Is.EqualTo(30));
        Assert.That(frame.CompletedSteps, Is.EqualTo(0));
        Assert.That(frame.TotalSteps, Is.EqualTo(18));
        Assert.That(frame.LastTarget, Is.Null);
        Assert.That(frame.LogText, Is.EqualTo(""));
    }

    [Test]
    public void GameSession_FirstStepProcessesCampFire()
    {
        GameSession session = new GameSession(
            _worldPath,
            _interactionsPath);

        session.Step();

        ReplayFrame frame = session.GetFrame();

        Assert.That(frame.CompletedSteps, Is.EqualTo(1));
        Assert.That(frame.Health, Is.EqualTo(30));
        Assert.That(frame.LastTarget, Is.EqualTo(new ReplayCell(5, 4)));
        Assert.That(frame.LogText, Does.Contain("У игрока уже полное здоровье."));
    }

    [Test]
    public void GameSession_ProcessesSecondStep()
    {
        GameSession session = new GameSession(
            _worldPath,
            _interactionsPath);

        session.Step();
        session.Step();

        ReplayFrame frame = session.GetFrame();

        Assert.That(frame.CompletedSteps, Is.EqualTo(2));
        Assert.That(frame.Health, Is.EqualTo(20));
        Assert.That(
            frame.LastTarget,
            Is.EqualTo(new ReplayCell(5, 1)));
    }

    [Test]
    public void GameSession_UpdatesChestOnMap()
    {
        GameSession session = new GameSession(
            _worldPath,
            _interactionsPath);

        for (int i = 0; i < 5; i++)
        {
            session.Step();
        }

        ReplayFrame frame = session.GetFrame();

        Assert.That(frame.MapRows[3][7], Is.EqualTo('c'));
    }

    [Test]
    public void GameSession_PreservesTargetForEmptyCell()
    {
        GameSession session = new GameSession(
            _worldPath,
            _interactionsPath);

        for (int i = 0; i < 6; i++)
        {
            session.Step();
        }

        ReplayFrame frame = session.GetFrame();

        Assert.That(frame.LastTarget, Is.EqualTo(new ReplayCell(0, 1)));
        Assert.That(
            frame.LogText,
            Does.Contain("Объект для взаимодействия отсутствует."));
    }

    [Test]
    public void GameSession_PreservesTargetOutsideMap()
    {
        GameSession session = new GameSession(
            _worldPath,
            _interactionsPath);

        for (int i = 0; i < 16; i++)
        {
            session.Step();
        }

        ReplayFrame frame = session.GetFrame();

        Assert.That(frame.LastTarget, Is.EqualTo(new ReplayCell(12, 2)));
    }

    [Test]
    public void GameSession_ProcessesAllEighteenSteps()
    {
        GameSession session = new GameSession(
            _worldPath,
            _interactionsPath);

        for (int i = 0; i < 18; i++)
        {
            session.Step();
        }

        ReplayFrame frame = session.GetFrame();

        Assert.That(frame.CompletedSteps, Is.EqualTo(18));
        Assert.That(frame.Health, Is.EqualTo(10));
        Assert.That(frame.LogText, Does.Contain("Итоговое здоровье: 10."));
    }

    [Test]
    public void GameSession_DoesNotChangeAfterCompletion()
    {
        GameSession session = new GameSession(
            _worldPath,
            _interactionsPath);

        for (int i = 0; i < 18; i++)
        {
            session.Step();
        }

        ReplayFrame firstFrame = session.GetFrame();

        session.Step();

        ReplayFrame secondFrame = session.GetFrame();

        Assert.That(secondFrame.Health, Is.EqualTo(firstFrame.Health));
        Assert.That(
            secondFrame.CompletedSteps,
            Is.EqualTo(firstFrame.CompletedSteps));

        Assert.That(
            secondFrame.LogText,
            Is.EqualTo(firstFrame.LogText));
    }

    // Проверка сохранения журнала

    [Test]
    public void GameSession_SavesLogAfterLastStep()
    {
        string oldDirectory = Directory.GetCurrentDirectory();

        try
        {
            Directory.SetCurrentDirectory(_testDirectory);

            GameSession session = new GameSession(
                _worldPath,
                _interactionsPath);

            for (int i = 0; i < 18; i++)
            {
                session.Step();
            }

            string logPath = Path.Combine(_testDirectory, "game.log");

            Assert.That(File.Exists(logPath), Is.True);

            string log = File.ReadAllText(logPath);

            Assert.That(log, Does.Contain("Ход 1"));
            Assert.That(log, Does.Contain("Ход 18"));
            Assert.That(log, Does.Contain("Итоговое здоровье: 10."));
        }
        finally
        {
            Directory.SetCurrentDirectory(oldDirectory);
        }
    }

    // Проверка метода расширения

    [Test]
    public void AppendGameEvent_AddsCorrectLogEntry()
    {
        StringBuilder log = new StringBuilder();

        log.AppendGameEvent(
            1,
            5,
            4,
            "Костёр восстановил 5 здоровья. Здоровье: 25.");

        Assert.That(
            log.ToString(),
            Does.Contain("Ход 1 | (5, 4) | Костёр восстановил 5 здоровья. Здоровье: 25."));
    }
}