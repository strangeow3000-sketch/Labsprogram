using System;

public class Monitor
{
    internal const int GraphWidth = 20;
    private const int HighValueThreshold = 50;

    public static string RenderGraph(int[] values)
    {
        char[] graph = new char[GraphWidth];

        for (int i = 0; i < graph.Length; i++)
        {
            graph[i] = i < values.Length && values[i] >= HighValueThreshold ? '#' : '.';
        }

        return new string(graph);
    }
}

internal class Program
{
    private const int HistorySize = Monitor.GraphWidth;

    private readonly int[] _cpuHistory = new int[HistorySize];
    private readonly int[] _ramHistory = new int[HistorySize];
    private readonly int[] _temperatureHistory = new int[HistorySize];
    private int _count;

    private static void Main()
    {
        ServerMonitor monitor = new ServerMonitor();
        Program dashboard = new Program();
        monitor.DataReceived += dashboard.OnDataReceived;
        monitor.Start();

        Console.WriteLine("Мониторинг запущен.");
        Console.ReadLine();

        monitor.Stop();
    }

    private void OnDataReceived(double cpu, double ram, double temperature)
    {
        AddValue(_cpuHistory, (int)Math.Round(cpu));
        AddValue(_ramHistory, (int)Math.Round(ram));
        AddValue(_temperatureHistory, (int)Math.Round(temperature));

        if (_count < HistorySize)
        {
            _count++;
        }

        Console.Clear();
        PrintLine("CPU", cpu, _cpuHistory, "%");
        PrintLine("RAM", ram, _ramHistory, "%");
        PrintLine("TEMP", temperature, _temperatureHistory, " °C");
        Console.WriteLine();
        Console.WriteLine("Для завершения программы нажмите Enter.");
    }

    private void AddValue(int[] history, int value)
    {
        if (_count == HistorySize)
        {
            for (int i = 0; i < HistorySize - 1; i++)
            {
                history[i] = history[i + 1];
            }

            history[HistorySize - 1] = value;
        }
        else
        {
            history[_count] = value;
        }
    }

    private double Average(int[] history)
    {
        int sum = 0;

        for (int i = 0; i < _count; i++)
        {
            sum += history[i];
        }

        return (double)sum / _count;
    }

    private void PrintLine(string name, double value, int[] history, string unit)
    {
        string graph = Monitor.RenderGraph(history);
        double average = Math.Round(Average(history));

        Console.WriteLine($"{name,-5}|{graph}| {Math.Round(value)}{unit}, среднее: {average}{unit}");
    }
}