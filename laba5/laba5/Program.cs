using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;

public class Position
{
    [JsonProperty("x")]
    public int X { get; set; }

    [JsonProperty("y")]
    public int Y { get; set; }
}

public class SaveEntry
{
    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("file")]
    public string FileName { get; set; }

    [JsonProperty("updatedAt")]
    public DateTime UpdatedAt { get; set; }
}

public class SaveData
{
    [JsonProperty("character")]
    public string Character { get; set; }

    [JsonProperty("map")]
    public string Map { get; set; }

    [JsonProperty("position")]
    public Position Position { get; set; }

    [JsonProperty("health")]
    public int Health { get; set; }

    [JsonProperty("inventory")]
    public List<string> Inventory { get; set; }
}

public class Program
{
    public static List<SaveEntry> LoadIndex(string indexPath)
    {
        if (!File.Exists(indexPath))
        {
            Console.WriteLine("Файл индекса не найден: " + indexPath);
            return null;
        }

        try
        {
            var json = File.ReadAllText(indexPath);
            return JsonConvert.DeserializeObject<List<SaveEntry>>(json);
        }
        catch (JsonException)
        {
            Console.WriteLine("Индекс содержит некорректный JSON.");
            return null;
        }
    }

    public static SaveData LoadSave(string savesDirectory, SaveEntry entry)
    {
        var path = Path.Combine(savesDirectory, entry.FileName);

        if (!File.Exists(path))
        {
            Console.WriteLine("Файл сохранения не найден: " + entry.FileName);
            return null;
        }

        try
        {
            var json = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<SaveData>(json);
        }
        catch (JsonException)
        {
            Console.WriteLine("Файл " + entry.FileName + " содержит некорректный JSON.");
            return null;
        }
    }

    public static void PrintSave(SaveEntry entry, SaveData save)
    {
        Console.WriteLine("Сохранение: " + entry.Name);
        Console.WriteLine("Персонаж: " + save.Character);
        Console.WriteLine("Карта: " + save.Map);
        Console.WriteLine("Координаты: " + save.Position.X + ", " + save.Position.Y);
        Console.WriteLine("Здоровье: " + save.Health);
        Console.WriteLine("Инвентарь:");

        foreach (var item in save.Inventory)
        {
            Console.WriteLine("- " + item);
        }
    }

    public static SaveEntry FindByName(List<SaveEntry> entries, string name)
    {
        foreach (var entry in entries)
        {
            if (string.Equals(entry.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return entry;
            }
        }

        return null;
    }

    public static void SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
    {
        var path = Path.Combine(savesDirectory, entry.FileName);
        var json = JsonConvert.SerializeObject(save, Formatting.Indented);
        File.WriteAllText(path, json);
    }

    public static void SaveIndex(string indexPath, List<SaveEntry> entries)
    {
        var settings = new JsonSerializerSettings();
        settings.DateFormatString = "yyyy-MM-ddTHH:mm:ss";

        var json = JsonConvert.SerializeObject(entries, Formatting.Indented, settings);
        File.WriteAllText(indexPath, json);
    }

    public static void CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        var sourcePath = Path.Combine(savesDirectory, entry.FileName);

        if (!File.Exists(sourcePath))
        {
            Console.WriteLine("Файл сохранения не найден, копия не создана.");
            return;
        }

        Directory.CreateDirectory(backupsDirectory);
        File.Copy(sourcePath, Path.Combine(backupsDirectory, entry.FileName), true);
        Console.WriteLine("Резервная копия создана.");
    }

    public static void RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        var backupPath = Path.Combine(backupsDirectory, entry.FileName);

        if (!File.Exists(backupPath))
        {
            Console.WriteLine("Резервная копия не найдена.");
            return;
        }

        Directory.CreateDirectory(savesDirectory);
        File.Copy(backupPath, Path.Combine(savesDirectory, entry.FileName), true);
        Console.WriteLine("Сохранение восстановлено.");
    }

    public static void DeleteSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
    {
        var path = Path.Combine(savesDirectory, entry.FileName);

        if (File.Exists(path))
        {
            File.Delete(path);
        }
        else
        {
            Console.WriteLine("Файл сохранения уже отсутствует.");
        }

        entries.Remove(entry);
        SaveIndex(indexPath, entries);
        Console.WriteLine("Запись удалена из индекса.");
    }

    // Asks the user for a save name and returns the entry or null if it is not found
    public static SaveEntry AskEntry(List<SaveEntry> entries)
    {
        Console.Write("Введите имя сохранения: ");
        var name = Console.ReadLine();
        var entry = FindByName(entries, name);

        if (entry == null)
        {
            Console.WriteLine("Сохранение не найдено.");
        }

        return entry;
    }

    // Empty input means "leave the field unchanged"
    public static void EditSave(SaveData save)
    {
        Console.Write("Новая карта (Enter - без изменений): ");
        var map = Console.ReadLine();
        if (map != "")
        {
            save.Map = map;
        }

        Console.Write("Новая координата X (Enter - без изменений): ");
        if (int.TryParse(Console.ReadLine(), out var x))
        {
            save.Position.X = x;
        }

        Console.Write("Новая координата Y (Enter - без изменений): ");
        if (int.TryParse(Console.ReadLine(), out var y))
        {
            save.Position.Y = y;
        }

        Console.Write("Новое здоровье (Enter - без изменений): ");
        if (int.TryParse(Console.ReadLine(), out var health))
        {
            save.Health = health;
        }

        Console.Write("Новый инвентарь через запятую (Enter - без изменений): ");
        var inventory = Console.ReadLine();
        if (inventory != "")
        {
            save.Inventory = new List<string>();
            foreach (var item in inventory.Split(','))
            {
                save.Inventory.Add(item.Trim());
            }
        }
    }

    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var indexPath = "index.json";
        var savesDirectory = "saves";
        var backupsDirectory = "backups";

        Directory.CreateDirectory(savesDirectory);
        Directory.CreateDirectory(backupsDirectory);

        var entries = LoadIndex(indexPath);
        if (entries == null)
        {
            return;
        }

        var exit = false;
        while (!exit)
        {
            Console.WriteLine();
            Console.WriteLine("1. Список сохранений");
            Console.WriteLine("2. Посмотреть данные");
            Console.WriteLine("3. Изменить данные");
            Console.WriteLine("4. Создать резервную копию");
            Console.WriteLine("5. Восстановить резервную копию");
            Console.WriteLine("6. Удалить сохранение");
            Console.WriteLine("0. Выйти");
            Console.Write("Выбор: ");
            var choice = Console.ReadLine();

            if (choice == "1")
            {
                foreach (var item in entries)
                {
                    Console.WriteLine(item.Name + " (" + item.FileName + "), изменено: " + item.UpdatedAt);
                }
            }
            else if (choice == "2")
            {
                var entry = AskEntry(entries);
                if (entry != null)
                {
                    var save = LoadSave(savesDirectory, entry);
                    if (save != null)
                    {
                        PrintSave(entry, save);
                    }
                }
            }
            else if (choice == "3")
            {
                var entry = AskEntry(entries);
                if (entry != null)
                {
                    var save = LoadSave(savesDirectory, entry);
                    if (save != null)
                    {
                        EditSave(save);
                        SaveGame(savesDirectory, entry, save);
                        entry.UpdatedAt = DateTime.Now;
                        SaveIndex(indexPath, entries);
                        Console.WriteLine("Изменения сохранены.");
                    }
                }
            }
            else if (choice == "4")
            {
                var entry = AskEntry(entries);
                if (entry != null)
                {
                    CreateBackup(savesDirectory, backupsDirectory, entry);
                }
            }
            else if (choice == "5")
            {
                var entry = AskEntry(entries);
                if (entry != null)
                {
                    RestoreBackup(savesDirectory, backupsDirectory, entry);
                }
            }
            else if (choice == "6")
            {
                var entry = AskEntry(entries);
                if (entry != null)
                {
                    DeleteSave(savesDirectory, indexPath, entries, entry);
                }
            }
            else if (choice == "0")
            {
                exit = true;
            }
        }
    }
}