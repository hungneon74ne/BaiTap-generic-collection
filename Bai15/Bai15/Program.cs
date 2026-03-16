using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Sinh viên: Lê Việt Hưng - MSV: 23115053122313");

        Dictionary<string, string> dict = new Dictionary<string, string>
        {
            {"hello","xin chào"},
            {"cat","con mèo"},
            {"dog","con chó"}
        };

        Console.Write("Nhập từ tiếng Anh: ");
        string word = Console.ReadLine();

        if (dict.ContainsKey(word))
            Console.WriteLine("Nghĩa: " + dict[word]);
        else
            Console.WriteLine("Không tìm thấy");
    }
}