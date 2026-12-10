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
    public string Name { get; set; } = "";

    [JsonProperty("file")]
    public string FileName { get; set; } = "";

    [JsonProperty("updatedAt")]
    public DateTime UpdatedAt { get; set; }
}

public class SaveData
{
    [JsonProperty("character")]
    public string Character { get; set; } = "";

    [JsonProperty("map")]
    public string Map { get; set; } = "";

    [JsonProperty("position")]
    public Position Position { get; set; } = new();

    [JsonProperty("health")]
    public int Health { get; set; }

    [JsonProperty("inventory")]
    public List<string> Inventory { get; set; } = new();
}

public class Program
{
    public static List<SaveEntry>? LoadIndex(string indexPath)
    {
        if (!File.Exists(indexPath))
        {
            Console.WriteLine("Файл индекса не найден: " + indexPath);
            return null;
        }

        try
        {
            string json = File.ReadAllText(indexPath);
            return JsonConvert.DeserializeObject<List<SaveEntry>>(json);
        }
        catch (JsonException)
        {
            Console.WriteLine("Индекс содержит некорректный JSON.");
            return null;
        }
    }

    public static SaveData? LoadSave(string savesDirectory, SaveEntry entry)
    {
        string path = Path.Combine(savesDirectory, entry.FileName);

        if (!File.Exists(path))
        {
            Console.WriteLine("Файл сохранения не найден: " + entry.FileName);
            return null;
        }

        try
        {
            string json = File.ReadAllText(path);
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

        foreach (string item in save.Inventory)
        {
            Console.WriteLine("- " + item);
        }
    }

    public static SaveEntry? FindByName(List<SaveEntry> entries, string? name)
    {
        foreach (SaveEntry entry in entries)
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
        string path = Path.Combine(savesDirectory, entry.FileName);
        string json = JsonConvert.SerializeObject(save, Formatting.Indented);
        File.WriteAllText(path, json);
    }

    public static void SaveIndex(string indexPath, List<SaveEntry> entries)
    {
        JsonSerializerSettings settings = new JsonSerializerSettings();
        settings.DateFormatString = "yyyy-MM-ddTHH:mm:ss";

        string json = JsonConvert.SerializeObject(entries, Formatting.Indented, settings);
        File.WriteAllText(indexPath, json);
    }

    public static void CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string sourcePath = Path.Combine(savesDirectory, entry.FileName);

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
        string backupPath = Path.Combine(backupsDirectory, entry.FileName);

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
        string path = Path.Combine(savesDirectory, entry.FileName);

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
    public static SaveEntry? AskEntry(List<SaveEntry> entries)
    {
        Console.Write("Введите имя сохранения: ");
        string? name = Console.ReadLine();
        SaveEntry? entry = FindByName(entries, name);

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
        string? map = Console.ReadLine();
        if (!string.IsNullOrEmpty(map))
        {
            save.Map = map;
        }

        Console.Write("Новая координата X (Enter - без изменений): ");
        if (int.TryParse(Console.ReadLine(), out int x))
        {
            save.Position.X = x;
        }

        Console.Write("Новая координата Y (Enter - без изменений): ");
        if (int.TryParse(Console.ReadLine(), out int y))
        {
            save.Position.Y = y;
        }

        Console.Write("Новое здоровье (Enter - без изменений): ");
        if (int.TryParse(Console.ReadLine(), out int health))
        {
            save.Health = health;
        }

        Console.Write("Новый инвентарь через запятую (Enter - без изменений): ");
        string? inventory = Console.ReadLine();
        if (!string.IsNullOrEmpty(inventory))
        {
            save.Inventory = new List<string>();
            foreach (string item in inventory.Split(','))
            {
                save.Inventory.Add(item.Trim());
            }
        }
    }

    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string indexPath = Path.Combine(AppContext.BaseDirectory, "index.json");
        string savesDirectory = Path.Combine(AppContext.BaseDirectory, "saves");
        string backupsDirectory = Path.Combine(AppContext.BaseDirectory, "backups");

        List<SaveEntry>? entries = LoadIndex(indexPath);
        if (entries == null)
        {
            return;
        }

        while (true)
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
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case null:
                case "0":
                    return;
                case "1":
                    foreach (SaveEntry entry in entries)
                    {
                        Console.WriteLine($"{entry.Name} ({entry.FileName}), изменено: {entry.UpdatedAt}");
                    }
                    break;
                case "2":
                case "3":
                case "4":
                case "5":
                case "6":
                    SaveEntry? selectedEntry = AskEntry(entries);
                    if (selectedEntry != null)
                    {
                        RunSaveCommand(choice, selectedEntry, entries, indexPath, savesDirectory, backupsDirectory);
                    }
                    break;
                default:
                    Console.WriteLine("Неизвестная команда.");
                    break;
            }
        }
    }

    private static void RunSaveCommand(string choice, SaveEntry entry, List<SaveEntry> entries,
        string indexPath, string savesDirectory, string backupsDirectory)
    {
        switch (choice)
        {
            case "2":
            case "3":
                SaveData? save = LoadSave(savesDirectory, entry);
                if (save == null)
                {
                    return;
                }
                if (choice == "2")
                {
                    PrintSave(entry, save);
                    return;
                }

                EditSave(save);
                SaveGame(savesDirectory, entry, save);
                entry.UpdatedAt = DateTime.Now;
                SaveIndex(indexPath, entries);
                Console.WriteLine("Изменения сохранены.");
                break;
            case "4":
                CreateBackup(savesDirectory, backupsDirectory, entry);
                break;
            case "5":
                RestoreBackup(savesDirectory, backupsDirectory, entry);
                break;
            case "6":
                DeleteSave(savesDirectory, indexPath, entries, entry);
                break;
        }
    }
}
