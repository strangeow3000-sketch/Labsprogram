using System;
using System.Collections.Generic;
using System.IO;

public class ItemStack
{
    public string Item { get; private set; }
    public int Count { get; private set; }

    public ItemStack(string item, int count)
    {
        if (string.IsNullOrWhiteSpace(item))
        {
            throw new ArgumentException("Название предмета не может быть пустым");
        }

        if (count <= 0)
        {
            throw new ArgumentException("Количество предметов должно быть положительным");
        }

        Item = item;
        Count = count;
    }

    public static ItemStack operator +(ItemStack first, ItemStack second)
    {
        if (first.Item != second.Item)
        {
            throw new InvalidOperationException("Нельзя объединить разные предметы");
        }

        if (first.Count > int.MaxValue - second.Count)
        {
            throw new InvalidOperationException("Слишком большое количество предметов");
        }

        return new ItemStack(first.Item, first.Count + second.Count);
    }

    public static ItemStack operator -(ItemStack stack, int amount)
    {
        if (amount <= 0 || amount >= stack.Count)
        {
            throw new ArgumentException("Нельзя убрать такое количество предметов");
        }

        return new ItemStack(stack.Item, stack.Count - amount);
    }

    public List<ItemStack> Split(int parts)
    {
        if (parts <= 0 || parts > Count)
        {
            throw new ArgumentException("Недопустимое количество частей");
        }

        List<ItemStack> result = new List<ItemStack>();
        int baseCount = Count / parts;
        int remainder = Count % parts;

        for (int i = 0; i < parts; i++)
        {
            int count = baseCount;

            if (i == 0)
            {
                count += remainder;
            }

            result.Add(new ItemStack(Item, count));
        }

        return result;
    }

    public static bool operator ==(ItemStack? first, ItemStack? second)
    {
        if (ReferenceEquals(first, second))
        {
            return true;
        }

        if (first is null || second is null)
        {
            return false;
        }

        return first.Item == second.Item && first.Count == second.Count;
    }

    public static bool operator !=(ItemStack? first, ItemStack? second)
    {
        return !(first == second);
    }

    public override bool Equals(object? obj)
    {
        if (obj is ItemStack stack)
        {
            return this == stack;
        }

        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Item, Count);
    }

    public override string ToString()
    {
        return $"{Item} x{Count}";
    }
}

public class Program
{
    public static void Main()
    {
        List<ItemStack> stacks = new List<ItemStack>();

        try
        {
            string[] lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "stacks.txt"));

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] data = line.Split('|');

                if (data.Length != 2)
                {
                    throw new FormatException("Неверный формат строки в stacks.txt");
                }

                stacks.Add(new ItemStack(data[0], int.Parse(data[1])));
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Ошибка загрузки стопок: {exception.Message}");
            return;
        }

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - Создать стопку");
            Console.WriteLine("2 - Объединить стопки");
            Console.WriteLine("3 - Разделить стопку");
            Console.WriteLine("4 - Сравнить стопки");
            Console.WriteLine("5 - Показать все стопки");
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
                        Console.Write("Название предмета: ");
                        string item = Console.ReadLine() ?? "";
                        if (!TryReadInt("Количество: ", out int count))
                        {
                            break;
                        }

                        stacks.Add(new ItemStack(item, count));
                        break;
                    }
                    case 2:
                    {
                        ShowStacks(stacks);

                        if (!TryReadInt("Номер первой стопки: ", out int firstIndex))
                        {
                            break;
                        }
                        firstIndex--;
                        if (!TryReadInt("Номер второй стопки: ", out int secondIndex))
                        {
                            break;
                        }
                        secondIndex--;

                        if (firstIndex < 0 || firstIndex >= stacks.Count ||
                            secondIndex < 0 || secondIndex >= stacks.Count ||
                            firstIndex == secondIndex)
                        {
                            throw new ArgumentException("Неверные номера стопок");
                        }

                        ItemStack result = stacks[firstIndex] + stacks[secondIndex];

                        stacks.RemoveAt(Math.Max(firstIndex, secondIndex));
                        stacks.RemoveAt(Math.Min(firstIndex, secondIndex));
                        stacks.Add(result);

                        Console.WriteLine($"Результат: {result}");
                        break;
                    }
                    case 3:
                    {
                        ShowStacks(stacks);

                        if (!TryReadInt("Номер стопки: ", out int index))
                        {
                            break;
                        }
                        index--;
                        if (!TryReadInt("На сколько частей разделить: ", out int parts))
                        {
                            break;
                        }

                        if (index < 0 || index >= stacks.Count)
                        {
                            throw new ArgumentException("Неверный номер стопки");
                        }

                        List<ItemStack> result = stacks[index].Split(parts);
                        stacks.RemoveAt(index);
                        stacks.InsertRange(index, result);

                        foreach (ItemStack stack in result)
                        {
                            Console.WriteLine(stack);
                        }
                        break;
                    }
                    case 4:
                    {
                        ShowStacks(stacks);

                        if (!TryReadInt("Номер первой стопки: ", out int firstIndex))
                        {
                            break;
                        }
                        firstIndex--;
                        if (!TryReadInt("Номер второй стопки: ", out int secondIndex))
                        {
                            break;
                        }
                        secondIndex--;

                        if (firstIndex < 0 || firstIndex >= stacks.Count ||
                            secondIndex < 0 || secondIndex >= stacks.Count)
                        {
                            throw new ArgumentException("Неверные номера стопок");
                        }

                        Console.WriteLine(stacks[firstIndex] == stacks[secondIndex]
                            ? "Стопки равны"
                            : "Стопки не равны");
                        break;
                    }
                    case 5:
                        ShowStacks(stacks);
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

    private static void ShowStacks(List<ItemStack> stacks)
    {
        for (int i = 0; i < stacks.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {stacks[i]}");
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