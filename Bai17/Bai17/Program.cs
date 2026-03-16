using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Sinh viên: Lê Việt Hưng - MSV: 23115053122313");

        List<int> numbers = new List<int> { 1, 2, 2, 3, 3, 3, 4 };

        var result = numbers
            .GroupBy(x => x)
            .OrderByDescending(g => g.Count())
            .First();

        Console.WriteLine($"Số xuất hiện nhiều nhất: {result.Key} ({result.Count()} lần)");
    }
}