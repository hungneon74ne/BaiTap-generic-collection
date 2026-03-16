using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Sinh viên: Lê Việt Hưng - MSV: 23115053122313");

        Console.Write("Nhập chuỗi: ");
        string str = Console.ReadLine();

        Dictionary<char, int> dict = new Dictionary<char, int>();

        foreach (char c in str)
        {
            if (dict.ContainsKey(c))
                dict[c]++;
            else
                dict[c] = 1;
        }

        foreach (var item in dict)
            Console.WriteLine($"{item.Key} : {item.Value}");
    }
}