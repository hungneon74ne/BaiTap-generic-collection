using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Sinh viên: Lê Việt Hưng - MSV: 23115053122313");

        List<int> numbers = new List<int> { 3, 8, 2, 10, 5 };

        int max = numbers.Max();

        Console.WriteLine("Số lớn nhất: " + max);
    }
}