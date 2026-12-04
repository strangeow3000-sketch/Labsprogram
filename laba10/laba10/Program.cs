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
    private readonly List<Player> _players;
    private readonly Dictionary<string, Player> _playersByLogin;

    public GameServer()
    {
        _players = new List<Player>();
        _playersByLogin = new Dictionary<string, Player>();
    }

    public static GameServer Load(string path)
    {
        var server = new GameServer();
        var lines = File.ReadAllLines(path);

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var data = line.Split('|');

            if (data.Length != 4)
            {
                throw new FormatException("Неверный формат строки в players.csv");
            }

            var player = new Player(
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
        var player = new Player(login, level, health, true);
        AddPlayer(player);
    }

    public void DisconnectPlayer(string login)
    {
        var player = FindByLogin(login);
        player.Disconnect();
    }

    public List<Player> GetAllPlayers()
    {
        return new List<Player>(_players);
    }

    public Player FindByLogin(string login)
    {
        if (!_playersByLogin.TryGetValue(login, out var player))
        {
            throw new KeyNotFoundException("Игрок не найден");
        }

        return player;
    }

    public void ChangeCharacteristics(string login, int level, int health)
    {
        var player = FindByLogin(login);
        player.SetCharacteristics(level, health);
    }

    public void PrintAllPlayers()
    {
        foreach (var player in _players)
        {
            Console.WriteLine($"{player.Login} | Уровень: {player.Level} | Здоровье: {player.Health} | В сети: {player.IsOnline}");
        }
    }

    public void BenchmarkSearch(string login)
    {
        var stopwatch = Stopwatch.StartNew();

        for (var i = 0; i < 10000; i++)
        {
            var player = _players.Find(p => p.Login == login);
        }

        stopwatch.Stop();
        Console.WriteLine($"Поиск списком: {stopwatch.Elapsed.TotalMilliseconds} мс");

        stopwatch.Restart();

        for (var i = 0; i < 10000; i++)
        {
            var player = _playersByLogin[login];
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
            server = GameServer.Load("players.csv");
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

            if (!int.TryParse(Console.ReadLine(), out var command))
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
                if (command == 1)
                {
                    Console.Write("Логин: ");
                    var login = Console.ReadLine();

                    var level = ReadInt("Уровень: ");
                    var health = ReadInt("Здоровье: ");

                    server.ConnectPlayer(login, level, health);
                }
                else if (command == 2)
                {
                    Console.Write("Логин: ");
                    server.DisconnectPlayer(Console.ReadLine());
                }
                else if (command == 3)
                {
                    server.PrintAllPlayers();
                }
                else if (command == 4)
                {
                    Console.Write("Логин: ");
                    var player = server.FindByLogin(Console.ReadLine());
                    player.PrintInfo();
                }
                else if (command == 5)
                {
                    Console.Write("Логин: ");
                    var login = Console.ReadLine();

                    var level = ReadInt("Новый уровень: ");
                    var health = ReadInt("Новое здоровье: ");

                    server.ChangeCharacteristics(login, level, health);
                }
                else if (command == 6)
                {
                    Console.Write("Логин: ");
                    var player = server.FindByLogin(Console.ReadLine());
                    player.PrintInfo();
                }
                else if (command == 7)
                {
                    Console.Write("Логин для проверки: ");
                    server.BenchmarkSearch(Console.ReadLine());
                }
                else
                {
                    Console.WriteLine("Неизвестная команда");
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine($"Ошибка: {exception.Message}");
            }
        }
    }

    private static int ReadInt(string message)
    {
        Console.Write(message);

        if (!int.TryParse(Console.ReadLine(), out var number))
        {
            throw new ArgumentException("Введите целое число");
        }

        return number;
    }
}