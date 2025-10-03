using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Введите двоичное число:");
        string a = Console.ReadLine();
        int b = 0;
        if (a.Length > 0) b += (a[0] - '0') * 128;
        if (a.Length > 1) b += (a[1] - '0') * 64;
        if (a.Length > 2) b += (a[2] - '0') * 32;
        if (a.Length > 3) b += (a[3] - '0') * 16;
        if (a.Length > 4) b += (a[4] - '0') * 8;
        if (a.Length > 5) b += (a[5] - '0') * 4;
        if (a.Length > 6) b += (a[6] - '0') * 2;
        if (a.Length > 7) b += (a[7] - '0') * 1;
        Console.WriteLine("Десятичное число: " + b);

        Console.WriteLine("Введите десятичное число:");
        int c = int.Parse(Console.ReadLine());
        string d = "";
        d += (c / 128) % 2;
        d += (c / 64) % 2;
        d += (c / 32) % 2;
        d += (c / 16) % 2;
        d += (c / 8) % 2;
        d += (c / 4) % 2;
        d += (c / 2) % 2;
        d += (c / 1) % 2;
        Console.WriteLine("Двоичное число: " + d);

        Console.WriteLine("Введите часы:");
        int N = int.Parse(Console.ReadLine());
        Console.WriteLine("Введите минуты:");
        int M = int.Parse(Console.ReadLine());
        Console.WriteLine("Введите время доставки в минутах:");
        int T = int.Parse(Console.ReadLine());
        int h = N * 60 + M + T;
        int i = (h / 60) % 24;
        int j = h % 60;
        Console.WriteLine("Время доставки: " + $"{i:D2}:{j:D2}");
    }
}