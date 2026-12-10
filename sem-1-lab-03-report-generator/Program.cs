using System.Globalization;

public class Program
{
    private const string EventStart = "Событие началось: ";
    private const string WinnerAnnouncement = " объявлены победителями события";
    private const string EventPoints = " очков события";

    public static void Main()
    {
        string[] lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "event_server.log"));
        Console.WriteLine(BuildReport(lines));
    }

    public static string BuildReport(string[] lines)
    {
        string eventName = "";
        string date = "";
        string winner = "";
        int startIndex = 0;
        int endIndex = lines.Length;
        int warningCount = 0;
        int errorCount = 0;

        for (int i = 0; i < lines.Length; i++)
        {
            string message = GetMessage(lines[i]);
            if (eventName.Length == 0)
            {
                if (message.StartsWith(EventStart, StringComparison.Ordinal))
                {
                    eventName = message[EventStart.Length..];
                    DateTime startDate = DateTime.ParseExact(lines[i][..10], "yyyy-MM-dd", CultureInfo.InvariantCulture);
                    date = startDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
                    startIndex = i;
                }
                else
                {
                    continue;
                }
            }

            if (HasMarker(lines[i], "[Warning]"))
            {
                warningCount++;
            }
            if (HasMarker(lines[i], "[Error]"))
            {
                errorCount++;
            }

            int announcementIndex = message.IndexOf(WinnerAnnouncement, StringComparison.Ordinal);
            if (announcementIndex >= 0 && HasMarker(lines[i], "[Reward]"))
            {
                winner = message[..announcementIndex];
            }
            if (message == $"Событие \"{eventName}\" закрыто")
            {
                endIndex = i + 1;
                break;
            }
        }

        string winnerPoints = "";
        string eventItem = "";
        string consolationClan = "";
        string consolationPoints = "";
        string winnerReward = winner + " получили ";
        string itemPrefix = winnerReward + "ивентовый предмет: ";
        const string consolationReward = " получили утешительную награду: ";

        for (int i = startIndex; eventName.Length > 0 && i < endIndex; i++)
        {
            string message = GetMessage(lines[i]);
            if (HasMarker(lines[i], "[Reward]") && message.EndsWith(EventPoints, StringComparison.Ordinal))
            {
                int consolationIndex = message.IndexOf(consolationReward, StringComparison.Ordinal);
                if (consolationIndex >= 0)
                {
                    consolationClan = message[..consolationIndex];
                    consolationPoints = message[(consolationIndex + consolationReward.Length)..^EventPoints.Length];
                }
                else if (winner.Length > 0 && message.StartsWith(winnerReward, StringComparison.Ordinal))
                {
                    winnerPoints = message[winnerReward.Length..^EventPoints.Length];
                }
            }
            if (winner.Length > 0 && HasMarker(lines[i], "[Loot]") && message.StartsWith(itemPrefix, StringComparison.Ordinal))
            {
                eventItem = message[itemPrefix.Length..];
            }
        }

        return $"# Итоги события: {eventName}\n\n" +
               $"Дата: {date}\n" +
               $"Победитель: {winner}\n" +
               $"Очки победителя: {winnerPoints}\n" +
               $"Ивентовый предмет: {eventItem}\n" +
               $"Утешительная награда ({consolationClan}): {consolationPoints} очков\n" +
               $"Предупреждений во время события: {warningCount}\n" +
               $"Ошибок во время события: {errorCount}";
    }

    private static string GetMessage(string line)
    {
        int messageIndex = line.IndexOf("] ", StringComparison.Ordinal);
        return messageIndex < 0 ? "" : line[(messageIndex + 2)..];
    }

    private static bool HasMarker(string line, string marker)
    {
        int markerIndex = line.IndexOf(marker, StringComparison.Ordinal);
        return markerIndex >= 0 && markerIndex < line.IndexOf("] ", StringComparison.Ordinal);
    }
}
