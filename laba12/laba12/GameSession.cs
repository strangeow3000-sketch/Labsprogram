using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GameReplay;

public static class GameLogExtensions
{
    public static void AppendGameEvent(this StringBuilder builder, int step, int x, int y,
        string result, int? health)
    {
        builder.Append($"Ход {step} | ({x}, {y}) | {result}");

        if (health.HasValue)
        {
            builder.Append($". Здоровье: {health.Value}");
        }

        builder.AppendLine(".");
    }
}

public class GameSession : IReplaySession
{
    private readonly World _world;
    private readonly List<ReplayCell> _targets;
    private readonly StringBuilder _log;
    private int _completedSteps;
    private ReplayCell? _lastTarget;

    private GameSession(World world, List<ReplayCell> targets)
    {
        _world = world;
        _targets = targets;
        _log = new StringBuilder();
    }

    public static GameSession Load(string worldPath, string interactionsPath)
    {
        var world = World.Load(worldPath);
        var lines = File.ReadAllLines(interactionsPath);
        var targets = new List<ReplayCell>();

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var data = line.Split('|');
            targets.Add(new ReplayCell(int.Parse(data[0]), int.Parse(data[1])));
        }

        return new GameSession(world, targets);
    }

    public ReplayFrame GetFrame()
    {
        return new ReplayFrame(
            _world.GetMapRows(),
            _world.Player.Health,
            _completedSteps,
            _targets.Count,
            _lastTarget,
            _log.ToString()
        );
    }

    public void Step()
    {
        if (_completedSteps >= _targets.Count)
        {
            return;
        }

        var target = _targets[_completedSteps];
        var stepNumber = _completedSteps + 1;
        var healthBefore = _world.Player.Health;
        var gameObject = _world.FindAt(target.X, target.Y);
        var result = gameObject == null
            ? "Объект для взаимодействия отсутствует"
            : gameObject.Interact(_world.Player);

        var healthChanged = healthBefore != _world.Player.Health;

        _log.AppendGameEvent(
            stepNumber,
            target.X,
            target.Y,
            result,
            healthChanged ? _world.Player.Health : null
        );

        _lastTarget = target;
        _completedSteps++;

        if (_completedSteps == _targets.Count)
        {
            _log.AppendLine($"Итоговое здоровье: {_world.Player.Health}.");
            File.WriteAllText("game.log", _log.ToString(), Encoding.UTF8);
        }
    }
}