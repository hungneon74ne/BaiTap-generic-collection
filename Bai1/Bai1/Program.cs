using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Sinh viên: Lê Việt Hưng - MSV: 23115053122313");

        List<int> numbers = new List<int> { 5, 2, 9, 1, 7 };

        Console.WriteLine("Danh sách số:");
        foreach (var n in numbers)
        {
            Console.WriteLine(n);
        }
    }
}