using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Sinh viên: Lê Việt Hưng - MSV: 23115053122313");

        List<string> list = new List<string> { "Java", "C#", "Python" };

        Console.Write("Nhập ngôn ngữ: ");
        string lang = Console.ReadLine();

        bool exists = list.Contains(lang);

        Console.WriteLine(exists ? "Có tồn tại" : "Không tồn tại");
    }
}