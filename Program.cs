using System;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var rng = new Random();
int totalScore = 0;
int targetScore = 50;

Console.WriteLine($"=== КОСТИ С РИСКОМ (цель: {targetScore} очков) ===");
Console.WriteLine("1 — бросить кубик | 2 — забрать очки хода в банк | 0 — выход\n");

while (totalScore < targetScore)
{
    int turnScore = 0;

    while (true)
    {
        Console.WriteLine($"Банк: {totalScore}/{targetScore} | За ход: {turnScore}");
        Console.Write("Выбор (1/2/0): ");
        string? choice = Console.ReadLine()?.Trim();

        if (choice == "0")
        {
            Console.WriteLine($"Выход. Итого в банке: {totalScore}.");
            return;
        }

        if (choice == "2")
        {
            totalScore += turnScore;
            Console.WriteLine($"Сохранено! Теперь в банке: {totalScore}.\n");
            break;
        }

        if (choice != "1")
        {
            Console.WriteLine("Введите 1, 2 или 0.");
            continue;
        }

        int roll = rng.Next(1, 7);
        Console.WriteLine($"Выпало: {roll}");

        if (roll == 1)
        {
            Console.WriteLine("Единица! Очки за этот ход сгорели.\n");
            break;
        }

        turnScore += roll;

        if (totalScore + turnScore >= targetScore)
        {
            totalScore += turnScore;
            break;
        }
    }
}

Console.WriteLine($"\nПобеда! Набрано {totalScore} очков.");
