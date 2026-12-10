public class MonitorTests
{
    [Test]
    public void RenderGraph_UsesTwentyColumnsAndMarksHighValues()
    {
        string graph = Monitor.RenderGraph(new[] { 0, 50, 100 });

        Assert.That(graph, Is.EqualTo(".##" + new string('.', 17)));
    }
}
