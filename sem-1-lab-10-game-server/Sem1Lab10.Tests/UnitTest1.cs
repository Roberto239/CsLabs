using System;
using System.IO;
using System.Collections.Generic;
using NUnit.Framework;
using sem_1_lab_10_game_server;

[TestFixture]
public class GameServerTests
{
    private string testDirectory;
    private string playersPath;

    [SetUp]
    public void SetUp()
    {
        testDirectory = Path.Combine(
            Path.GetTempPath(),
            "GameServerTests-" + Guid.NewGuid());

        Directory.CreateDirectory(testDirectory);

        playersPath = Path.Combine(testDirectory, "players.csv");

        File.WriteAllLines(playersPath, new string[]
        {
            "NorthernFox|18|100|true",
            "PixelMage|12|75|true",
            "StoneWolf|9|0|false",
            "RiverPilot|21|100|true",
            "OldMiner|4|30|false"
        });
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(testDirectory))
        {
            Directory.Delete(testDirectory, true);
        }
    }


    [Test]
    public void FindByLogin_ReturnsExpectedPlayer()
    {
        var server = GameServer.Load("players.csv");

        Assert.That(server.FindByLogin("PixelMage").Level, Is.EqualTo(12));
    }

    // Проверка создания игрока

    [Test]
    public void Player_CreatesCorrectly()
    {
        Player player = new Player("TestPlayer", 5, 80, true);

        Assert.That(player.Login, Is.EqualTo("TestPlayer"));
        Assert.That(player.Level, Is.EqualTo(5));
        Assert.That(player.Health, Is.EqualTo(80));
        Assert.That(player.IsOnline, Is.True);
    }

    [Test]
    public void Player_ThrowsWhenLoginIsEmpty()
    {
        Assert.Throws<ArgumentException>(() =>
            new Player("", 5, 80, true));
    }

    [Test]
    public void Player_ThrowsWhenLevelIsInvalid()
    {
        Assert.Throws<ArgumentException>(() =>
            new Player("TestPlayer", 0, 80, true));
    }

    [Test]
    public void Player_ThrowsWhenHealthIsNegative()
    {
        Assert.Throws<ArgumentException>(() =>
            new Player("TestPlayer", 5, -1, true));
    }

    [Test]
    public void Player_ThrowsWhenHealthIsAboveMaximum()
    {
        Assert.Throws<ArgumentException>(() =>
            new Player("TestPlayer", 5, 101, true));
    }

    // Проверка Parse

    [Test]
    public void Parse_CreatesPlayerFromString()
    {
        Player player = Player.Parse("PixelMage|12|75|true");

        Assert.That(player.Login, Is.EqualTo("PixelMage"));
        Assert.That(player.Level, Is.EqualTo(12));
        Assert.That(player.Health, Is.EqualTo(75));
        Assert.That(player.IsOnline, Is.True);
    }

    [Test]
    public void Parse_ThrowsWhenFormatIsInvalid()
    {
        Assert.Throws<FormatException>(() =>
            Player.Parse("PixelMage|12|75"));
    }

    // Проверка подключения и отключения

    [Test]
    public void Connect_ChangesOnlineStatus()
    {
        Player player = new Player("TestPlayer", 1, 100, false);

        player.Connect();

        Assert.That(player.IsOnline, Is.True);
    }

    [Test]
    public void Connect_ThrowsWhenPlayerIsAlreadyOnline()
    {
        Player player = new Player("TestPlayer", 1, 100, true);

        Assert.Throws<InvalidOperationException>(() =>
            player.Connect());
    }

    [Test]
    public void Disconnect_ChangesOnlineStatus()
    {
        Player player = new Player("TestPlayer", 1, 100, true);

        player.Disconnect();

        Assert.That(player.IsOnline, Is.False);
    }

    [Test]
    public void Disconnect_ThrowsWhenPlayerIsAlreadyOffline()
    {
        Player player = new Player("TestPlayer", 1, 100, false);

        Assert.Throws<InvalidOperationException>(() =>
            player.Disconnect());
    }

    // Проверка здоровья

    [Test]
    public void TakeDamage_ReducesHealth()
    {
        Player player = new Player("TestPlayer", 1, 100, true);

        player.TakeDamage(30);

        Assert.That(player.Health, Is.EqualTo(70));
    }

    [Test]
    public void TakeDamage_DoesNotMakeHealthNegative()
    {
        Player player = new Player("TestPlayer", 1, 100, true);

        player.TakeDamage(150);

        Assert.That(player.Health, Is.EqualTo(0));
    }

    [Test]
    public void TakeDamage_ThrowsWhenDamageIsNegative()
    {
        Player player = new Player("TestPlayer", 1, 100, true);

        Assert.Throws<ArgumentException>(() =>
            player.TakeDamage(-10));
    }

    [Test]
    public void Heal_IncreasesHealth()
    {
        Player player = new Player("TestPlayer", 1, 100, true);

        player.TakeDamage(40);
        player.Heal(20);

        Assert.That(player.Health, Is.EqualTo(80));
    }

    [Test]
    public void Heal_DoesNotExceedMaximumHealth()
    {
        Player player = new Player("TestPlayer", 1, 100, true);

        player.Heal(50);

        Assert.That(player.Health, Is.EqualTo(100));
    }

    [Test]
    public void Heal_ThrowsWhenAmountIsNegative()
    {
        Player player = new Player("TestPlayer", 1, 100, true);

        Assert.Throws<ArgumentException>(() =>
            player.Heal(-10));
    }

    // Проверка уровня

    [Test]
    public void LevelUp_IncreasesLevel()
    {
        Player player = new Player("TestPlayer", 1, 100, true);

        player.LevelUp();

        Assert.That(player.Level, Is.EqualTo(2));
    }

    // Проверка GameServer

    [Test]
    public void AddPlayer_AddsPlayerToServer()
    {
        GameServer server = new GameServer();

        Player player = new Player("TestPlayer", 1, 100, true);

        server.AddPlayer(player);

        Assert.That(
            server.FindByLogin("TestPlayer"),
            Is.SameAs(player));
    }

    [Test]
    public void AddPlayer_ThrowsWhenLoginAlreadyExists()
    {
        GameServer server = new GameServer();

        server.AddPlayer(
            new Player("TestPlayer", 1, 100, true));

        Assert.Throws<ArgumentException>(() =>
            server.AddPlayer(
                new Player("TestPlayer", 2, 80, false)));
    }

    [Test]
    public void FindByLogin_ReturnsCorrectPlayer()
    {
        GameServer server = new GameServer();

        server.AddPlayer(
            new Player("TestPlayer", 7, 90, true));

        Assert.That(
            server.FindByLogin("TestPlayer").Level,
            Is.EqualTo(7));
    }

    [Test]
    public void FindByLogin_ThrowsWhenPlayerDoesNotExist()
    {
        GameServer server = new GameServer();

        Assert.Throws<ArgumentException>(() =>
            server.FindByLogin("MissingPlayer"));
    }

    [Test]
    public void FindPlayerByList_ReturnsCorrectPlayer()
    {
        GameServer server = new GameServer();

        server.AddPlayer(
            new Player("TestPlayer", 8, 70, true));

        Assert.That(
            server.FindPlayerByList("TestPlayer").Level,
            Is.EqualTo(8));
    }

    [Test]
    public void GetPlayersInfo_ReturnsAllPlayers()
    {
        GameServer server = new GameServer();

        server.AddPlayer(
            new Player("FirstPlayer", 1, 100, true));

        server.AddPlayer(
            new Player("SecondPlayer", 2, 80, false));

        List<string> players = server.GetPlayersInfo();

        Assert.That(players.Count, Is.EqualTo(2));
        Assert.That(players[0], Does.Contain("FirstPlayer"));
        Assert.That(players[1], Does.Contain("SecondPlayer"));
    }

    [Test]
    public void LoadFromFile_LoadsAllPlayers()
    {
        GameServer server = GameServer.Load(playersPath);

        Assert.That(
            server.FindByLogin("PixelMage").Level,
            Is.EqualTo(12));

        Assert.That(
            server.FindByLogin("StoneWolf").Health,
            Is.EqualTo(0));
    }

    [Test]
    public void LoadFromFile_ThrowsWhenFileDoesNotExist()
    {
        Assert.Throws<FileNotFoundException>(() =>
            GameServer.Load(Path.Combine(testDirectory, "missing.csv")));
    }

    [Test]
    public void GameServerConnect_ChangesPlayerStatus()
    {
        GameServer server = new GameServer();

        server.AddPlayer(
            new Player("TestPlayer", 1, 100, false));

        server.Connect("TestPlayer");

        Assert.That(
            server.FindByLogin("TestPlayer").IsOnline,
            Is.True);
    }

    [Test]
    public void GameServerDisconnect_ChangesPlayerStatus()
    {
        GameServer server = new GameServer();

        server.AddPlayer(
            new Player("TestPlayer", 1, 100, true));

        server.Disconnect("TestPlayer");

        Assert.That(
            server.FindByLogin("TestPlayer").IsOnline,
            Is.False);
    }
}