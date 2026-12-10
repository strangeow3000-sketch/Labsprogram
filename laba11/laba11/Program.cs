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

        var result = new List<ItemStack>();
        var baseCount = Count / parts;
        var remainder = Count % parts;

        for (var i = 0; i < parts; i++)
        {
            var count = baseCount;

            if (i == 0)
            {
                count += remainder;
            }

            result.Add(new ItemStack(Item, count));
        }

        return result;
    }

    public static bool operator ==(ItemStack first, ItemStack second)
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

    public static bool operator !=(ItemStack first, ItemStack second)
    {
        return !(first == second);
    }

    public override bool Equals(object obj)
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
        var stacks = new List<ItemStack>();

        try
        {
            var lines = File.ReadAllLines("stacks.txt");

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                var data = line.Split('|');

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
                    Console.Write("Название предмета: ");
                    var item = Console.ReadLine();
                    var count = ReadInt("Количество: ");

                    stacks.Add(new ItemStack(item, count));
                }
                else if (command == 2)
                {
                    ShowStacks(stacks);

                    var firstIndex = ReadInt("Номер первой стопки: ") - 1;
                    var secondIndex = ReadInt("Номер второй стопки: ") - 1;

                    if (firstIndex < 0 || firstIndex >= stacks.Count ||
                        secondIndex < 0 || secondIndex >= stacks.Count ||
                        firstIndex == secondIndex)
                    {
                        throw new ArgumentException("Неверные номера стопок");
                    }

                    var result = stacks[firstIndex] + stacks[secondIndex];

                    stacks.RemoveAt(Math.Max(firstIndex, secondIndex));
                    stacks.RemoveAt(Math.Min(firstIndex, secondIndex));
                    stacks.Add(result);

                    Console.WriteLine($"Результат: {result}");
                }
                else if (command == 3)
                {
                    ShowStacks(stacks);

                    var index = ReadInt("Номер стопки: ") - 1;
                    var parts = ReadInt("На сколько частей разделить: ");

                    if (index < 0 || index >= stacks.Count)
                    {
                        throw new ArgumentException("Неверный номер стопки");
                    }

                    var result = stacks[index].Split(parts);
                    stacks.RemoveAt(index);
                    stacks.InsertRange(index, result);

                    foreach (var stack in result)
                    {
                        Console.WriteLine(stack);
                    }
                }
                else if (command == 4)
                {
                    ShowStacks(stacks);

                    var firstIndex = ReadInt("Номер первой стопки: ") - 1;
                    var secondIndex = ReadInt("Номер второй стопки: ") - 1;

                    if (firstIndex < 0 || firstIndex >= stacks.Count ||
                        secondIndex < 0 || secondIndex >= stacks.Count)
                    {
                        throw new ArgumentException("Неверные номера стопок");
                    }

                    Console.WriteLine(stacks[firstIndex] == stacks[secondIndex]
                        ? "Стопки равны"
                        : "Стопки не равны");
                }
                else if (command == 5)
                {
                    ShowStacks(stacks);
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

    private static void ShowStacks(List<ItemStack> stacks)
    {
        for (var i = 0; i < stacks.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {stacks[i]}");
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