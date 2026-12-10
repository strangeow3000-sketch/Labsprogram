using System;
using System.IO;

public class Character
{
    private readonly string _name;
    private readonly int _maxHealth;
    private string _class;
    private int _level;
    private int _experience;
    private int _health;
    private int _gold;
    private int _strength;
    private int _defense;

    public string Name
    {
        get { return _name; }
    }

    public string Class
    {
        get { return _class; }
    }

    public int Level
    {
        get { return _level; }
    }

    public int Experience
    {
        get { return _experience; }
    }

    public int Health
    {
        get { return _health; }
    }

    public int MaxHealth
    {
        get { return _maxHealth; }
    }

    public int Gold
    {
        get { return _gold; }
    }

    public int Strength
    {
        get { return _strength; }
    }

    public int Defense
    {
        get { return _defense; }
    }

    public Character(string name, int maxHealth)
        : this(name, "Unknown", maxHealth, 1, 0, 0, 0, 0)
    {
    }

    public Character(string name, string characterClass, int maxHealth, int level,
        int experience, int gold, int strength, int defense)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя не может быть пустым");
        }

        if (string.IsNullOrWhiteSpace(characterClass))
        {
            throw new ArgumentException("Класс персонажа не может быть пустым");
        }

        if (maxHealth <= 0 || level <= 0 || experience < 0 ||
            gold < 0 || strength < 0 || defense < 0)
        {
            throw new ArgumentException("Некорректные начальные характеристики");
        }

        _name = name;
        _class = characterClass;
        _maxHealth = maxHealth;
        _health = maxHealth;
        _level = level;
        _experience = experience;
        _gold = gold;
        _strength = strength;
        _defense = defense;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0)
        {
            throw new ArgumentException("Урон должен быть положительным");
        }

        _health -= damage;

        if (_health < 0)
        {
            _health = 0;
        }
    }

    public void RestoreHealth(int amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Количество лечения должно быть положительным");
        }

        _health += Math.Min(amount, _maxHealth - _health);
    }

    public void AddExperience(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Опыт не может быть отрицательным");
        }

        if (_experience > int.MaxValue - amount)
        {
            throw new ArgumentException("Слишком большое количество опыта");
        }

        _experience += amount;
    }

    public void AddGold(int amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Количество золота должно быть положительным");
        }

        if (_gold > int.MaxValue - amount)
        {
            throw new ArgumentException("Слишком большое количество золота");
        }

        _gold += amount;
    }

    public void SpendGold(int amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Количество золота должно быть положительным");
        }

        if (amount > _gold)
        {
            throw new InvalidOperationException("Недостаточно золота");
        }

        _gold -= amount;
    }

    public void LevelUp()
    {
        if (_level == int.MaxValue)
        {
            throw new InvalidOperationException("Достигнут максимальный уровень");
        }

        _level++;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Имя: {Name}");
        Console.WriteLine($"Класс: {Class}");
        Console.WriteLine($"Уровень: {Level}");
        Console.WriteLine($"Опыт: {Experience}");
        Console.WriteLine($"Здоровье: {Health}/{MaxHealth}");
        Console.WriteLine($"Золото: {Gold}");
        Console.WriteLine($"Сила: {Strength}");
        Console.WriteLine($"Защита: {Defense}");
    }
}

public class Program
{
    public static void Main()
    {
        Character character;

        try
        {
            string[] data = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "character.txt")).Trim().Split('|');

            if (data.Length != 8)
            {
                throw new FormatException("В character.txt должно быть 8 значений");
            }

            character = new Character(
                data[0],
                data[1],
                int.Parse(data[2]),
                int.Parse(data[3]),
                int.Parse(data[4]),
                int.Parse(data[5]),
                int.Parse(data[6]),
                int.Parse(data[7])
            );
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Ошибка загрузки персонажа: {exception.Message}");
            return;
        }

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - Показать информацию о персонаже");
            Console.WriteLine("2 - Получить урон");
            Console.WriteLine("3 - Восстановить здоровье");
            Console.WriteLine("4 - Получить опыт");
            Console.WriteLine("5 - Получить золото");
            Console.WriteLine("6 - Потратить золото");
            Console.WriteLine("7 - Повысить уровень");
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
                        character.PrintInfo();
                        break;
                    case 2:
                        if (TryReadInt("Введите количество урона: ", out int takeDamageAmount))
                        {
                            character.TakeDamage(takeDamageAmount);
                        }
                        break;
                    case 3:
                        if (TryReadInt("Введите количество лечения: ", out int restoreHealthAmount))
                        {
                            character.RestoreHealth(restoreHealthAmount);
                        }
                        break;
                    case 4:
                        if (TryReadInt("Введите количество опыта: ", out int addExperienceAmount))
                        {
                            character.AddExperience(addExperienceAmount);
                        }
                        break;
                    case 5:
                        if (TryReadInt("Введите количество полученного золота: ", out int addGoldAmount))
                        {
                            character.AddGold(addGoldAmount);
                        }
                        break;
                    case 6:
                        if (TryReadInt("Введите количество золота для траты: ", out int spendGoldAmount))
                        {
                            character.SpendGold(spendGoldAmount);
                        }
                        break;
                    case 7:
                        character.LevelUp();
                        Console.WriteLine("Уровень повышен");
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