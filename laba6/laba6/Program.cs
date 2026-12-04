using System;

public class Monitor
{
    private const int Width = 20;

    public static string RenderGraph(int[] values)
    {
        var graph = "";

        for (var i = 0; i < Width; i++)
        {
            if (i < values.Length && values[i] >= 50)
            {
                graph += "#";
            }
            else
            {
                graph += ".";
            }
        }

        return graph;
    }
}

internal class Program
{
    private const int HistorySize = 20;

    private static int[] cpuHistory = new int[HistorySize];
    private static int[] ramHistory = new int[HistorySize];
    private static int[] temperatureHistory = new int[HistorySize];
    private static int count = 0;

    private static void Main()
    {
        var monitor = new ServerMonitor();
        monitor.DataReceived += OnDataReceived;
        monitor.Start();

        Console.WriteLine("Мониторинг запущен.");
        Console.ReadLine();

        monitor.Stop();
    }

    private static void OnDataReceived(double cpu, double ram, double temperature)
    {
        AddValue(cpuHistory, (int)Math.Round(cpu));
        AddValue(ramHistory, (int)Math.Round(ram));
        AddValue(temperatureHistory, (int)Math.Round(temperature));

        if (count < HistorySize)
        {
            count++;
        }

        Console.Clear();
        PrintLine("CPU", cpu, cpuHistory, "%");
        PrintLine("RAM", ram, ramHistory, "%");
        PrintLine("TEMP", temperature, temperatureHistory, " °C");
        Console.WriteLine();
        Console.WriteLine("Для завершения программы нажмите Enter.");
    }
    private static void AddValue(int[] history, int value)
    {
        if (count == HistorySize)
        {
            for (var i = 0; i < HistorySize - 1; i++)
            {
                history[i] = history[i + 1];
            }

            history[HistorySize - 1] = value;
        }
        else
        {
            history[count] = value;
        }
    }

    private static double Average(int[] history)
    {
        var sum = 0;

        for (var i = 0; i < count; i++)
        {
            sum += history[i];
        }

        return (double)sum / count;
    }

    private static void PrintLine(string name, double value, int[] history, string unit)
    {
        var graph = Monitor.RenderGraph(history);
        var average = Math.Round(Average(history));

        Console.WriteLine($"{name,-5}|{graph}| {Math.Round(value)}{unit}, среднее: {average}{unit}");
    }
}