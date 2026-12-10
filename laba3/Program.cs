using System;
using System.Globalization;
using System.IO; 

public class Program
{
    public static void Main()
    {
        string[] lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "event_server.log"));
        Console.WriteLine(BuildReport(lines));
    }
    public static string BuildReport(string[] lines)
    {
        var isEventRunning = false;
        var date = "";
        var win = "";
        var point = 0;
        var item = "";
        var consolationPoints = 0;
        var error = 0;
        var warnings = 0;

        foreach (string line in lines)
        {
            if (line.Contains("Событие началось:"))
            {
                isEventRunning = true;
                var day = DateTime.ParseExact(line.Substring(0, 10), "yyyy-MM-dd", CultureInfo.InvariantCulture);
                date = day.ToString("dd.MM.yyyy");
                continue;
            }
            if (line.Contains("Событие \"Восстание Ледяного Пламени\" закрыто"))
            {
                break;
            }
            if (!isEventRunning)
            {
                continue;
            }
            if (line.Contains("[Warning]")) warnings++;
            if (line.Contains("[Error]")) error++;
            
            if (line.Contains("объявлены победителями события"))
            {
                var messageStart = line.IndexOf("] ") + 2;
                int winnerEnd = line.IndexOf(" объявлены победителями");
                win = line.Substring(messageStart, winnerEnd - messageStart);
            }

            if (line.Contains("Ночные совы получили") && line.Contains("очков события"))
            {
                const string startText = "Ночные совы получили ";
                int start = line.IndexOf(startText) + startText.Length;
                int end = line.IndexOf(" очков", start);
                point = int.Parse(line.Substring(start, end - start));
            }

            if (line.Contains("Ночные совы получили ивентовый предмет:"))
            {
                const string startText = "ивентовый предмет:";
                int start = line.IndexOf(startText) + startText.Length;
                item = line.Substring(start).Trim();
            }

            if (line.Contains("утешительную награду:"))
            {
                const string startText = "утешительную награду:";
                int start = line.IndexOf(startText) + startText.Length;
                string rest = line.Substring(start).Trim();
                int spaceIndex = rest.IndexOf(' ');
                consolationPoints = int.Parse(rest.Substring(0, spaceIndex));
            }
        }

        return $"# Итоги события: Восстание Ледяного Пламени\n" +
               $"Дата: {date}\n" +
               $"Победитель: {win}\n" +
               $"Очки победителя: {point}\n" +
               $"Ивентовый предмет: {item}\n" +
               $"Утешительная награда Железных волков: {consolationPoints} очков\n" +
               $"Предупреждений во время события: {warnings}\n" +
               $"Ошибок во время события: {error}";
    }
}
