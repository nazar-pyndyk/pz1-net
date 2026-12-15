using System.Text;

class Program
{
    const int MinNumber = 1;
    const int MaxNumber = 1000;
    const int MaxAttempts = 10;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        List<int> results = new();
        int wins = 0;

        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\n=== Гра «Вгадай число» ===");
            Console.WriteLine("0. Вихід");
            Console.WriteLine("1. Нова гра");
            Console.WriteLine("2. Показати статистику за сеанс");

            int choice = ReadInt("Ваш вибір: ", 0, 2);

            isRunning = choice switch
            {
                1 => HandleNewGame(results, ref wins),
                2 => HandleStatistics(results, wins),
                0 => false,
                _ => true
            };
        }

        Console.WriteLine("Роботу завершено.");
    }

    static bool HandleNewGame(List<int> results, ref int wins)
    {
        int attemptsUsed = PlayGame(MaxAttempts, out bool isWon);

        results.Add(attemptsUsed);

        if (isWon)
        {
            wins++;
        }

        return true;
    }

    static bool HandleStatistics(List<int> results, int wins)
    {
        Console.WriteLine("\n=== Статистика за сеанс ===");

        if (results.Count == 0)
        {
            Console.WriteLine("Немає даних. Спочатку зіграйте хоча б одну партію.");
            return true;
        }

        Console.WriteLine($"Зіграно партій: {results.Count}");
        Console.WriteLine($"Виграно партій: {wins}");
        Console.WriteLine($"Використано спроб по партіях: {string.Join(", ", results)}");

        if (wins > 0)
        {
            int best = FindMin(results);
            Console.WriteLine($"Найкращий результат: {best} {AttemptsWord(best)}");
        }
        else
        {
            Console.WriteLine("Найкращий результат: відсутній (жодної виграної партії).");
        }

        double average = CalculateAverage(results);
        Console.WriteLine($"Середня кількість спроб: {average:F2}");

        return true;
    }

    static int PlayGame(int maxAttempts, out bool isWon)
    {
        int secret = Random.Shared.Next(MinNumber, MaxNumber + 1);
        int attemptsUsed = 0;
        isWon = false;

        Console.WriteLine($"\nЯ загадав число від {MinNumber} до {MaxNumber}. У вас {maxAttempts} спроб.");

        while (attemptsUsed < maxAttempts)
        {
            int guess = ReadInt($"Спроба {attemptsUsed + 1} з {maxAttempts}. Ваше число: ", MinNumber, MaxNumber);
            attemptsUsed++;

            if (guess == secret)
            {
                isWon = true;
                Console.WriteLine($"Вітаю! Ви вгадали число {secret}. Використано спроб: {attemptsUsed}.");
                return attemptsUsed;
            }

            string hint = guess < secret ? "більше" : "менше";
            Console.WriteLine($"Не вгадали: загадане число {hint} за {guess}.");

            int attemptsLeft = maxAttempts - attemptsUsed;
            if (attemptsLeft > 0)
            {
                Console.WriteLine($"Залишилось спроб: {attemptsLeft}.");
            }
        }

        Console.WriteLine($"Спроби закінчились. Загадане число було: {secret}.");
        return attemptsUsed;
    }

    static int FindMin(List<int> values)
    {
        int min = values[0];

        foreach (int v in values)
        {
            if (v < min)
            {
                min = v;
            }
        }

        return min;
    }

    static double CalculateAverage(List<int> values)
    {
        if (values.Count == 0)
        {
            return 0;
        }

        int sum = 0;

        foreach (int v in values)
        {
            sum += v;
        }

        return (double)sum / values.Count;
    }

    static string AttemptsWord(int count)
    {
        int lastTwoDigits = count % 100;

        if (lastTwoDigits is >= 11 and <= 14)
        {
            return "спроб";
        }

        return (count % 10) switch
        {
            1 => "спроба",
            >= 2 and <= 4 => "спроби",
            _ => "спроб"
        };
    }

    static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Некоректне значення. Введіть ціле число від {min} до {max}.");
        }
    }
}
