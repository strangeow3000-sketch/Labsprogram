using NUnit.Framework;
using System.IO;

[TestFixture]
public class ProgramTests
{
    private string[] _lines = null!;

    [SetUp]
    public void SetUp() => _lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "event_server.log"));

    [Test]
    public void Build_UsesOnlyTheEventTimeRange()
    {
        string report = Program.BuildReport(_lines);
        Assert.That(report, Does.Not.Contain("ежедневное техническое обслуживание"));
    }

    [Test]
    public void Build_ReportsWinnerAndEventItem()
    {
        string report = Program.BuildReport(_lines);
        Assert.That(report, Does.Contain("Победитель: Ночные совы"));
        Assert.That(report, Does.Contain("Очки победителя: 2500"));
    }

    [Test]
    public void Build_ReportsClanWithoutEventItem()
    {
        string report = Program.BuildReport(_lines);
        Assert.That(report, Does.Contain("Ивентовый предмет: Сердце Эмберфанга"));
        Assert.That(report, Does.Contain("Утешительная награда (Железные волки): 800 очков"));
    }

    [Test]
    public void Build_ReportsTechnicalCounters()
    {
        string report = Program.BuildReport(_lines);
        Assert.That(report, Does.Contain("Предупреждений во время события: 6"));
        Assert.That(report, Does.Contain("Ошибок во время события: 1"));
    }

    [Test]
    public void BuildReport_ReadsNamesAndEarlierRewardsFromTheLog()
    {
        string[] lines =
        {
            "2026-09-02 12:00:00.000 [Warning][Server] До соревнования",
            "2026-09-02 12:01:00.000 [Info][Event] Событие началось: Большой турнир",
            "2026-09-02 12:02:00.000 [Info][Loot] Север получили ивентовый предмет: Меч",
            "2026-09-02 12:03:00.000 [Info][Reward] Юг получили утешительную награду: 12 очков события",
            "2026-09-02 12:04:00.000 [Info][Reward] Север получили 40 очков события",
            "2026-09-02 12:05:00.000 [Info][Reward] Север объявлены победителями события",
            "2026-09-02 12:06:00.000 [Warning][Event] Событие \"Большой турнир\" закрыто",
            "2026-09-02 12:07:00.000 [Error][Server] После соревнования"
        };

        string report = Program.BuildReport(lines);

        Assert.That(report, Does.StartWith("# Итоги события: Большой турнир\n\nДата: 02.09.2026"));
        Assert.That(report, Does.Contain("Победитель: Север"));
        Assert.That(report, Does.Contain("Очки победителя: 40"));
        Assert.That(report, Does.Contain("Ивентовый предмет: Меч"));
        Assert.That(report, Does.Contain("Утешительная награда (Юг): 12 очков"));
        Assert.That(report, Does.Contain("Предупреждений во время события: 1"));
        Assert.That(report, Does.Contain("Ошибок во время события: 0"));
    }
}
