using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Sinh viên: Lê Việt Hưng - MSV: 23115053122313");

        List<int> numbers = new List<int> { 7, 3, 9, 1, 6 };

        int min = numbers.Min();

        Console.WriteLine("Số nhỏ nhất: " + min);
    }
}