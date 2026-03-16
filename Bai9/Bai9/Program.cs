using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Sinh viên: Lê Việt Hưng - MSV: 23115053122313");

        List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };

        var unique = numbers.Distinct();

        Console.WriteLine("Danh sách không trùng:");
        foreach (var n in unique)
            Console.WriteLine(n);
    }
}