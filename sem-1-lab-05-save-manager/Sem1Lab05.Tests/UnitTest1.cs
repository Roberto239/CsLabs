using System;
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using Sem1Lab05;

namespace Sem1Lab05.Tests;

[TestFixture]
public class SaveManagerTests
{
    private string _testDirectory;
    private string _indexPath;
    private string _savesDirectory;
    private string _backupsDirectory;

    [SetUp]
    public void SetUp()
    {
        _testDirectory = Path.Combine(
            Path.GetTempPath(),
            "SaveManagerTests-" + Guid.NewGuid());

        _indexPath = Path.Combine(_testDirectory, "index.json");
        _savesDirectory = Path.Combine(_testDirectory, "saves");
        _backupsDirectory = Path.Combine(_testDirectory, "backups");

        Directory.CreateDirectory(_savesDirectory);
        Directory.CreateDirectory(_backupsDirectory);

        File.WriteAllText(
            _indexPath,
            "[{\"name\":\"slot-01\",\"file\":\"save-01.json\",\"updatedAt\":\"2026-04-18T10:15:00\"}]");

        File.WriteAllText(
            Path.Combine(_savesDirectory, "save-01.json"),
            "{\"character\":\"Mira\",\"map\":\"Ashen Coast\",\"position\":{\"x\":128,\"y\":47},\"health\":76,\"inventory\":[\"iron sword\"]}");
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_testDirectory))
        {
            Directory.Delete(_testDirectory, true);
        }
    }

    // Тесты преподавателя

    [Test]
    public void LoadIndex_ReadsSaveEntry()
    {
        List<SaveEntry> entries = Program.LoadIndex(_indexPath);

        Assert.That(entries, Has.Count.EqualTo(1));
        Assert.That(entries[0].Name, Is.EqualTo("slot-01"));
        Assert.That(entries[0].FileName, Is.EqualTo("save-01.json"));
    }

    [Test]
    public void FindByName_IsCaseInsensitive()
    {
        List<SaveEntry> entries = Program.LoadIndex(_indexPath);

        SaveEntry entry = Program.FindByName(entries, "SLOT-01");

        Assert.That(entry, Is.Not.Null);
        Assert.That(entry.Name, Is.EqualTo("slot-01"));
    }

    [Test]
    public void FindByName_ReturnsNullWhenSaveDoesNotExist()
    {
        List<SaveEntry> entries = Program.LoadIndex(_indexPath);

        Assert.That(Program.FindByName(entries, "missing"), Is.Null);
    }

    [Test]
    public void LoadSave_ReadsCharacterAndWorldData()
    {
        SaveEntry entry = Program.LoadIndex(_indexPath)[0];

        SaveData save = Program.LoadSave(_savesDirectory, entry);

        Assert.That(save.Character, Is.EqualTo("Mira"));
        Assert.That(save.Map, Is.EqualTo("Ashen Coast"));
        Assert.That(save.Position.X, Is.EqualTo(128));
        Assert.That(save.Position.Y, Is.EqualTo(47));
        Assert.That(save.Health, Is.EqualTo(76));
        Assert.That(save.Inventory, Does.Contain("iron sword"));
    }

    [Test]
    public void SaveGame_WritesEditedDataThatCanBeLoadedAgain()
    {
        SaveEntry entry = Program.LoadIndex(_indexPath)[0];

        SaveData save = Program.LoadSave(_savesDirectory, entry);

        save.Map = "Crystal Cavern";
        save.Position.X = 10;
        save.Position.Y = 25;
        save.Health = 50;
        save.Inventory.Add("crystal key");

        Program.SaveGame(_savesDirectory, entry, save);

        SaveData loaded = Program.LoadSave(_savesDirectory, entry);

        Assert.That(loaded.Map, Is.EqualTo("Crystal Cavern"));
        Assert.That(loaded.Position.X, Is.EqualTo(10));
        Assert.That(loaded.Position.Y, Is.EqualTo(25));
        Assert.That(loaded.Health, Is.EqualTo(50));
        Assert.That(loaded.Inventory, Does.Contain("crystal key"));
    }

    [Test]
    public void SaveIndex_WritesEntriesThatCanBeLoadedAgain()
    {
        List<SaveEntry> entries = Program.LoadIndex(_indexPath);

        entries.Add(new SaveEntry
        {
            Name = "manual",
            FileName = "manual.json",
            UpdatedAt = new DateTime(2026, 5, 1, 12, 30, 0)
        });

        Program.SaveIndex(_indexPath, entries);

        List<SaveEntry> loaded = Program.LoadIndex(_indexPath);

        Assert.That(loaded, Has.Count.EqualTo(2));
        Assert.That(loaded[1].Name, Is.EqualTo("manual"));
        Assert.That(
            loaded[1].UpdatedAt,
            Is.EqualTo(new DateTime(2026, 5, 1, 12, 30, 0)));
    }

    [Test]
    public void CreateBackup_CopiesSaveFile()
    {
        SaveEntry entry = Program.LoadIndex(_indexPath)[0];

        Program.CreateBackup(_savesDirectory, _backupsDirectory, entry);

        string backupPath = Path.Combine(_backupsDirectory, entry.FileName);

        Assert.That(File.Exists(backupPath), Is.True);

        Assert.That(
            File.ReadAllText(backupPath),
            Is.EqualTo(File.ReadAllText(
                Path.Combine(_savesDirectory, entry.FileName))));
    }

    [Test]
    public void RestoreBackup_ReplacesCurrentSaveWithBackup()
    {
        SaveEntry entry = Program.LoadIndex(_indexPath)[0];

        Program.CreateBackup(_savesDirectory, _backupsDirectory, entry);

        File.WriteAllText(
            Path.Combine(_savesDirectory, entry.FileName),
            "changed");

        Program.RestoreBackup(_savesDirectory, _backupsDirectory, entry);

        Assert.That(
            File.ReadAllText(
                Path.Combine(_savesDirectory, entry.FileName)),
            Does.Contain("Ashen Coast"));
    }

    [Test]
    public void DeleteSave_RemovesFileAndIndexEntry()
    {
        List<SaveEntry> entries = Program.LoadIndex(_indexPath);
        SaveEntry entry = entries[0];

        Program.DeleteSave(_savesDirectory, _indexPath, entries, entry);

        Assert.That(
            File.Exists(Path.Combine(_savesDirectory, entry.FileName)),
            Is.False);

        Assert.That(Program.LoadIndex(_indexPath), Is.Empty);
    }

    // Дополнительные тесты

    [Test]
    public void LoadIndex_ReturnsNullWhenFileDoesNotExist()
    {
        string missingPath = Path.Combine(
            _testDirectory,
            "missing.json");

        Assert.That(Program.LoadIndex(missingPath), Is.Null);
    }

    [Test]
    public void LoadIndex_ReturnsNullWhenJsonIsInvalid()
    {
        File.WriteAllText(_indexPath, "{ invalid json");

        Assert.That(Program.LoadIndex(_indexPath), Is.Null);
    }

    [Test]
    public void LoadSave_ReturnsNullWhenFileDoesNotExist()
    {
        SaveEntry entry = new SaveEntry
        {
            Name = "missing",
            FileName = "missing.json"
        };

        Assert.That(
            Program.LoadSave(_savesDirectory, entry),
            Is.Null);
    }

    [Test]
    public void LoadSave_ReturnsNullWhenJsonIsInvalid()
    {
        SaveEntry entry = Program.LoadIndex(_indexPath)[0];

        File.WriteAllText(
            Path.Combine(_savesDirectory, entry.FileName),
            "{ invalid json");

        Assert.That(
            Program.LoadSave(_savesDirectory, entry),
            Is.Null);
    }

    [Test]
    public void RestoreBackup_DoesNotChangeSaveWhenBackupIsMissing()
    {
        SaveEntry entry = Program.LoadIndex(_indexPath)[0];

        string savePath = Path.Combine(
            _savesDirectory,
            entry.FileName);

        File.WriteAllText(savePath, "current data");

        Program.RestoreBackup(
            _savesDirectory,
            _backupsDirectory,
            entry);

        Assert.That(
            File.ReadAllText(savePath),
            Is.EqualTo("current data"));
    }

    [Test]
    public void DeleteSave_RemovesIndexEntryWhenFileIsMissing()
    {
        List<SaveEntry> entries = Program.LoadIndex(_indexPath);
        SaveEntry entry = entries[0];

        File.Delete(Path.Combine(_savesDirectory, entry.FileName));

        Program.DeleteSave(
            _savesDirectory,
            _indexPath,
            entries,
            entry);

        Assert.That(Program.LoadIndex(_indexPath), Is.Empty);
    }

    [Test]
    public void CreateBackup_OverwritesExistingBackup()
    {
        SaveEntry entry = Program.LoadIndex(_indexPath)[0];

        string backupPath = Path.Combine(
            _backupsDirectory,
            entry.FileName);

        string savePath = Path.Combine(
            _savesDirectory,
            entry.FileName);

        File.WriteAllText(backupPath, "old backup");

        Program.CreateBackup(
            _savesDirectory,
            _backupsDirectory,
            entry);

        Assert.That(
            File.ReadAllText(backupPath),
            Is.EqualTo(File.ReadAllText(savePath)));
    }

    [Test]
    public void SaveIndex_UsesRequiredDateFormat()
    {
        List<SaveEntry> entries = Program.LoadIndex(_indexPath);

        Program.SaveIndex(_indexPath, entries);

        string json = File.ReadAllText(_indexPath);

        Assert.That(
            json,
            Does.Contain("2026-04-18T10:15:00"));
    }

    [Test]
    public void SaveGame_WritesExpectedJsonPropertyNames()
    {
        SaveEntry entry = Program.LoadIndex(_indexPath)[0];

        SaveData save = Program.LoadSave(_savesDirectory, entry);

        Program.SaveGame(_savesDirectory, entry, save);

        string json = File.ReadAllText(
            Path.Combine(_savesDirectory, entry.FileName));

        Assert.That(json, Does.Contain("\"character\""));
        Assert.That(json, Does.Contain("\"map\""));
        Assert.That(json, Does.Contain("\"position\""));
        Assert.That(json, Does.Contain("\"health\""));
        Assert.That(json, Does.Contain("\"inventory\""));
    }
}