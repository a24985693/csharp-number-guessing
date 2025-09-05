int number = new Random().Next(1, 101);
int low = 1, high = 100;
int attempts = 0;
var history = new List<string>();
Console.WriteLine("猜數字遊戲");


while (true)
{
    Console.WriteLine($"請輸入{low}~{high}的數字:");

    var input = Console.ReadLine();
    if (!int.TryParse(input, out int guess))
    {
        Console.WriteLine("請輸入數字!");
        continue;
    }

    if (guess > high || guess < low)
    {
        Console.WriteLine($"請輸入範圍內的數字!");
        continue;
    }
    
    attempts++;

    if (guess == number)
    {
        history.Add($"#{attempts}: 猜 {guess}");
        Console.WriteLine($"恭喜你答對了，共猜了{attempts}次");
        Console.WriteLine("— 歷史猜測紀錄 —");
        foreach (var line in history)
        {
            Console.WriteLine(line);
        }
        break;
    }
    else if (guess > number)
    {
        history.Add($"#{attempts}: 猜 {guess}");
        high = guess - 1;
        Console.WriteLine("小一點");
    }
    else if (guess < number)
    {
        history.Add($"#{attempts}: 猜 {guess}");
        low = guess + 1;
        Console.WriteLine("大一點");
    }
}