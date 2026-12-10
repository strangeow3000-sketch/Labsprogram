using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

public class Player
{
    public string Login { get; private set; }
    public int Level { get; private set; }
    public int Health { get; private set; }
    public bool IsOnline { get; private set; }

    public Player(string login, int level, int health, bool isOnline)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException("Логин не может быть пустым");
        }

        if (level < 1 || health < 0)
        {
            throw new ArgumentException("Некорректные характеристики игрока");
        }

        Login = login;
        Level = level;
        Health = health;
        IsOnline = isOnline;
    }

    public void SetCharacteristics(int level, int health)
    {
        if (level < 1 || health < 0)
        {
            throw new ArgumentException("Некорректные характеристики игрока");
        }

        Level = level;
        Health = health;
    }

    public void Connect()
    {
        IsOnline = true;
    }

    public void Disconnect()
    {
        IsOnline = false;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Логин: {Login}");
        Console.WriteLine($"Уровень: {Level}");
        Console.WriteLine($"Здоровье: {Health}");
        Console.WriteLine($"В сети: {IsOnline}");
    }
}

public class GameServer
{
    private const int SearchIterations = 10_000;

    private readonly List<Player> _players;
    private readonly Dictionary<string, Player> _playersByLogin;

    public GameServer()
    {
        _players = new List<Player>();
        _playersByLogin = new Dictionary<string, Player>();
    }

    public static GameServer Load(string path)
    {
        GameServer server = new GameServer();
        string[] lines = File.ReadAllLines(path);

        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] data = line.Split('|');

            if (data.Length != 4)
            {
                throw new FormatException("Неверный формат строки в players.csv");
            }

            Player player = new Player(
                data[0],
                int.Parse(data[1]),
                int.Parse(data[2]),
                bool.Parse(data[3])
            );

            server.AddPlayer(player);
        }

        return server;
    }

    public void AddPlayer(Player player)
    {
        if (_playersByLogin.ContainsKey(player.Login))
        {
            throw new InvalidOperationException("Игрок с таким логином уже существует");
        }

        _players.Add(player);
        _playersByLogin.Add(player.Login, player);
    }

    public void ConnectPlayer(string login, int level, int health)
    {
        Player player = new Player(login, level, health, true);
        AddPlayer(player);
    }

    public void DisconnectPlayer(string login)
    {
        Player player = FindByLogin(login);
        player.Disconnect();
    }

    public List<Player> GetAllPlayers()
    {
        return new List<Player>(_players);
    }

    public Player FindByLogin(string login)
    {
        if (!_playersByLogin.TryGetValue(login, out Player? player))
        {
            throw new KeyNotFoundException("Игрок не найден");
        }

        return player;
    }

    public void ChangeCharacteristics(string login, int level, int health)
    {
        Player player = FindByLogin(login);
        player.SetCharacteristics(level, health);
    }

    public void PrintAllPlayers()
    {
        foreach (Player player in _players)
        {
            Console.WriteLine($"{player.Login} | Уровень: {player.Level} | Здоровье: {player.Health} | В сети: {player.IsOnline}");
        }
    }

    public void BenchmarkSearch(string login)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();

        for (int i = 0; i < SearchIterations; i++)
        {
            _ = _players.Find(p => p.Login == login);
        }

        stopwatch.Stop();
        Console.WriteLine($"Поиск списком: {stopwatch.Elapsed.TotalMilliseconds} мс");

        stopwatch.Restart();

        for (int i = 0; i < SearchIterations; i++)
        {
            _ = _playersByLogin[login];
        }

        stopwatch.Stop();
        Console.WriteLine($"Поиск словарём: {stopwatch.Elapsed.TotalMilliseconds} мс");
    }
}

public class Program
{
    public static void Main()
    {
        GameServer server;

        try
        {
            server = GameServer.Load(Path.Combine(AppContext.BaseDirectory, "players.csv"));
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Ошибка загрузки игроков: {exception.Message}");
            return;
        }

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - Подключить игрока");
            Console.WriteLine("2 - Отключить игрока");
            Console.WriteLine("3 - Показать всех игроков");
            Console.WriteLine("4 - Найти игрока");
            Console.WriteLine("5 - Изменить характеристики");
            Console.WriteLine("6 - Показать информацию");
            Console.WriteLine("7 - Сравнить скорость поиска");
            Console.WriteLine("0 - Выход");

            string? input = Console.ReadLine();
            if (input == null)
            {
                return;
            }
            if (!int.TryParse(input, out int command))
            {
                Console.WriteLine("Введите номер команды");
                continue;
            }

            if (command == 0)
            {
                break;
            }

            try
            {
                switch (command)
                {
                    case 1:
                    {
                        Console.Write("Логин: ");
                        string login = Console.ReadLine() ?? "";

                        if (!TryReadInt("Уровень: ", out int level))
                        {
                            break;
                        }
                        if (!TryReadInt("Здоровье: ", out int health))
                        {
                            break;
                        }

                        server.ConnectPlayer(login, level, health);
                        break;
                    }
                    case 2:
                        Console.Write("Логин: ");
                        server.DisconnectPlayer(Console.ReadLine() ?? "");
                        break;
                    case 3:
                        server.PrintAllPlayers();
                        break;
                    case 4:
                    case 6:
                    {
                        Console.Write("Логин: ");
                        Player player = server.FindByLogin(Console.ReadLine() ?? "");
                        player.PrintInfo();
                        break;
                    }
                    case 5:
                    {
                        Console.Write("Логин: ");
                        string login = Console.ReadLine() ?? "";

                        if (!TryReadInt("Новый уровень: ", out int level))
                        {
                            break;
                        }
                        if (!TryReadInt("Новое здоровье: ", out int health))
                        {
                            break;
                        }

                        server.ChangeCharacteristics(login, level, health);
                        break;
                    }
                    case 7:
                        Console.Write("Логин для проверки: ");
                        server.BenchmarkSearch(Console.ReadLine() ?? "");
                        break;
                    default:
                        Console.WriteLine("Неизвестная команда");
                        break;
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine($"Ошибка: {exception.Message}");
            }
        }
    }

    private static bool TryReadInt(string message, out int number)
    {
        Console.Write(message);
        if (int.TryParse(Console.ReadLine(), out number))
        {
            return true;
        }

        Console.WriteLine("Введите целое число");
        return false;
    }
}