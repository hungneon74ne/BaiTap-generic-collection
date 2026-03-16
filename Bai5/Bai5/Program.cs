using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Sinh viên: Lê Việt Hưng - MSV: 23115053122313");

        List<string> students = new List<string>
        {
            "An","Bình","Cường","Dũng"
        };

        Console.Write("Nhập tên cần xóa: ");
        string name = Console.ReadLine();

        students.Remove(name);

        Console.WriteLine("Danh sách còn lại:");
        students.ForEach(Console.WriteLine);
    }
}