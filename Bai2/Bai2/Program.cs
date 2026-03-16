using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Sinh viên: Lê Việt Hưng - MSV: 23115053122313");

        List<int> numbers = new List<int>();

        Console.Write("Nhập số phần tử: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.Write("Nhập số: ");
            numbers.Add(int.Parse(Console.ReadLine()));
        }

        int sum = numbers.Sum();

        Console.WriteLine("Tổng = " + sum);
    }
}