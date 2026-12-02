using System;
using System.Collections.Generic;

public class LogEntry
{
    public DateTime Timestamp;
    public string Level;
    public string Category;
    public string Message;
}

public class Program
{
    public static LogEntry[] ParseLog(string[] lines)
    {
        var result = new LogEntry[lines.Length];

        for (var i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            var entry = new LogEntry();

            entry.Timestamp = DateTime.Parse(line.Substring(0, 23));

            var firstOpen = line.IndexOf('[');
            var firstClose = line.IndexOf(']', firstOpen);
            var secondOpen = line.IndexOf('[', firstClose);
            var secondClose = line.IndexOf(']', secondOpen);

            entry.Level = line.Substring(firstOpen + 1, firstClose - firstOpen - 1);
            entry.Category = line.Substring(secondOpen + 1, secondClose - secondOpen - 1);
            entry.Message = line.Substring(secondClose + 2);

            result[i] = entry;
        }

        return result;
    }
    private static LogEntry[] Filter(LogEntry[] entries, Func<LogEntry, bool> condition)
    {
        var result = new List<LogEntry>();

        for (var i = 0; i < entries.Length; i++)
        {
            if (condition(entries[i]))
            {
                result.Add(entries[i]);
            }
        }

        return result.ToArray();
    }

    public static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
    {
        return Filter(entries, e => e.Timestamp.Date == date.Date);
    }

    public static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
    {
        return Filter(entries, e => e.Level == level);
    }

    public static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
    {
        return Filter(entries, e => e.Category == category);
    }

    public static LogEntry[] Search(LogEntry[] entries, string text)
    {
        return Filter(entries, e => e.Message.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);
    }

    public static int CountByLevel(LogEntry[] entries, string level)
    {
        return FilterByLevel(entries, level).Length;
    }

    public static string GetServerStatus(LogEntry[] entries)
    {
        var fatalServer = FilterByCategory(FilterByLevel(entries, "Fatal"), "Server");

        if (fatalServer.Length > 0)
        {
            return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";
        }

        if (CountByLevel(entries, "Error") > 0 || CountByLevel(entries, "Fatal") > 0)
        {
            return "Есть ошибки: требуется проверка";
        }

        return "Сервер работает штатно";
    }

    public static void Main()
    {
        var entries = ParseLog(System.IO.File.ReadAllLines("event_server.log"));
        Console.WriteLine(GetServerStatus(entries));
    }
}