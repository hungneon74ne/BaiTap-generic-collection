using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Sinh viên: Lê Việt Hưng - MSV: 23115053122313");

        List<int> numbers = new List<int> { 9, 3, 7, 1, 5 };

        var sorted = numbers.OrderBy(x => x);

        Console.WriteLine("Danh sách tăng dần:");
        foreach (var n in sorted)
            Console.WriteLine(n);
    }
}