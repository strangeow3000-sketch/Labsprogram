using System;
using System.IO;

public enum CellType
{
    Ground,
    Wall,
    Water,
    Lava
}

public struct Position
{
    public int X;
    public int Y;

    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }
}

public struct Cell
{
    public CellType Type;

    public Cell(CellType type)
    {
        Type = type;
    }
}

public struct Player
{
    public Position Position;
    public bool IsPlaced;
}

public class MapSnapshot
{
    public Cell[,] Cells;
    public Position PlayerPosition;
    public bool PlayerIsPlaced;

    public MapSnapshot(Cell[,] cells, Position playerPosition, bool playerIsPlaced)
    {
        Cells = cells;
        PlayerPosition = playerPosition;
        PlayerIsPlaced = playerIsPlaced;
    }
}

public class Map
{
    private Cell[,] _cells;

    public int Width { get; }
    public int Height { get; }
    public Player Player { get; private set; }

    public Map(int width, int height)
    {
        if (width <= 0 || height <= 0)
        {
            throw new ArgumentException("Размеры карты должны быть положительными");
        }

        Width = width;
        Height = height;
        _cells = new Cell[height, width];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                _cells[y, x] = new Cell(CellType.Ground);
            }
        }
    }

    public static Map Load(string path)
    {
        Map map = Load(path, out Player player);
        map.Player = player;
        return map;
    }

    public static Map Load(string path, out Player player)
    {
        string[] lines = File.ReadAllLines(path);
        string[] size = lines[0].Split('|');

        int width = int.Parse(size[0]);
        int height = int.Parse(size[1]);

        if (lines.Length != height + 1)
        {
            throw new FormatException("Неверное количество строк");
        }

        Map map = new Map(width, height);
        player = new Player();

        for (int y = 0; y < height; y++)
        {
            if (lines[y + 1].Length != width)
            {
                throw new FormatException("Неверная ширина строки");
            }

            for (int x = 0; x < width; x++)
            {
                char symbol = lines[y + 1][x];

                if (symbol == 'P')
                {
                    player.Position = new Position(x, y);
                    player.IsPlaced = true;
                    map._cells[y, x] = new Cell(CellType.Ground);
                }
                else
                {
                    map._cells[y, x] = new Cell(map.GetCellType(symbol));
                }
            }
        }

        map.Player = player;
        return map;
    }

    private CellType GetCellType(char symbol)
    {
        if (symbol == '#')
        {
            return CellType.Wall;
        }

        if (symbol == '~' || symbol == 'W')
        {
            return CellType.Water;
        }

        if (symbol == '^')
        {
            return CellType.Lava;
        }

        if (symbol == '.')
        {
            return CellType.Ground;
        }

        throw new FormatException("Неизвестный символ карты");
    }

    private char GetSymbol(CellType type)
    {
        if (type == CellType.Wall)
        {
            return '#';
        }

        if (type == CellType.Water)
        {
            return '~';
        }

        if (type == CellType.Lava)
        {
            return '^';
        }

        return '.';
    }

    private bool IsInside(Position position)
    {
        return position.X >= 0 && position.X < Width &&
               position.Y >= 0 && position.Y < Height;
    }

    public void ChangeCell(Position position, CellType type)
    {
        if (!IsInside(position))
        {
            throw new ArgumentException("Координаты вне карты");
        }

        _cells[position.Y, position.X] = new Cell(type);
    }

    public void MovePlayer(Position position)
    {
        if (!IsInside(position))
        {
            throw new ArgumentException("Координаты вне карты");
        }

        if (_cells[position.Y, position.X].Type == CellType.Wall)
        {
            throw new InvalidOperationException("Нельзя пройти сквозь стену");
        }

        Player = new Player
        {
            Position = position,
            IsPlaced = true
        };
    }

    public void MovePlayer(ref Player player, Position position)
    {
        MovePlayer(position);
        player = Player;
    }

    public MapSnapshot CreateSnapshot()
    {
        return new MapSnapshot(
            (Cell[,])_cells.Clone(),
            Player.Position,
            Player.IsPlaced
        );
    }

    public void Restore(MapSnapshot snapshot)
    {
        if (snapshot.Cells.GetLength(0) != Height ||
            snapshot.Cells.GetLength(1) != Width)
        {
            throw new ArgumentException("Размеры снимка не совпадают");
        }

        _cells = (Cell[,])snapshot.Cells.Clone();

        Player = new Player
        {
            Position = snapshot.PlayerPosition,
            IsPlaced = snapshot.PlayerIsPlaced
        };
    }

    public void RestoreSnapshot(Cell[,] snapshot)
    {
        if (snapshot.GetLength(0) != Height ||
            snapshot.GetLength(1) != Width)
        {
            throw new ArgumentException("Размеры снимка не совпадают");
        }

        _cells = (Cell[,])snapshot.Clone();
    }

    public void Print(Player player)
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (player.IsPlaced &&
                    player.Position.X == x &&
                    player.Position.Y == y)
                {
                    Console.Write('P');
                }
                else
                {
                    Console.Write(GetSymbol(_cells[y, x].Type));
                }
            }

            Console.WriteLine();
        }
    }
}

public class Program
{
    public static void Main()
    {
        Map map;

        string mapPath = Path.Combine(AppContext.BaseDirectory, "map.txt");
        if (File.Exists(mapPath))
        {
            map = Map.Load(mapPath);
        }
        else
        {
            map = new Map(10, 6);
        }

        MapSnapshot? snapshot = null;

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - Показать карту");
            Console.WriteLine("2 - Изменить клетку");
            Console.WriteLine("3 - Переместить игрока");
            Console.WriteLine("4 - Создать снимок карты");
            Console.WriteLine("5 - Восстановить снимок");
            Console.WriteLine("0 - Выход");

            Console.Write("Команда: ");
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

            try
            {
                switch (command)
                {
                    case 0:
                        return;
                    case 1:
                        map.Print(map.Player);
                        break;
                    case 2:
                    {
                        if (!TryReadPosition(out Position position))
                        {
                            break;
                        }

                        Console.WriteLine("1 - Земля, 2 - Стена, 3 - Вода, 4 - Лава");

                        if (!TryReadInt("Тип клетки: ", out int type))
                        {
                            break;
                        }

                        if (type < 1 || type > 4)
                        {
                            throw new ArgumentException("Неверный тип клетки");
                        }

                        map.ChangeCell(position, (CellType)(type - 1));
                        break;
                    }
                    case 3:
                    {
                        if (!TryReadPosition(out Position position))
                        {
                            break;
                        }
                        map.MovePlayer(position);
                        break;
                    }
                    case 4:
                        snapshot = map.CreateSnapshot();
                        Console.WriteLine("Снимок создан");
                        break;
                    case 5:
                        if (snapshot == null)
                        {
                            Console.WriteLine("Сначала создайте снимок");
                        }
                        else
                        {
                            map.Restore(snapshot);
                            Console.WriteLine("Снимок восстановлен");
                        }
                        break;
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception.Message);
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

    private static bool TryReadPosition(out Position position)
    {
        position = default;
        if (!TryReadInt("X: ", out int x) || !TryReadInt("Y: ", out int y))
        {
            return false;
        }

        position = new Position(x, y);
        return true;
    }
}