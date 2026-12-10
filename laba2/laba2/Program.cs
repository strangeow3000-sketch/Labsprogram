public static class Program
{
    static void Main()
    {
    }

    public static string CheckConfiguration(int players, int memoryGB, bool isPublic, bool hasPassword)
    {
        if (players <= 0) return ("Запуск невозможен: количество игроков должно быть больше нуля.");
        if (memoryGB < 2) return ("Запуск невозможен: серверу недостаточно оперативной памяти.");
        if (isPublic && hasPassword)
            return "Запуск возможен с предупреждением: публичный сервер защищён паролем.";
        if (players >= 150 || memoryGB < 4)
            return ("Запуск возможен с предупреждением: для такого количества игроков рекомендуется больше оперативной памяти.");
        return ("Сервер готов к запуску.");
    }
}