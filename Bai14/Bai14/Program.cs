using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int Id;
    public string Name;
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Sinh viên: Lê Việt Hưng - MSV: 23115053122313");

        List<Student> list = new List<Student>
        {
            new Student{Id=1,Name="An"},
            new Student{Id=2,Name="Bình"},
            new Student{Id=3,Name="Cường"}
        };

        Console.Write("Nhập ID cần xóa: ");
        int id = int.Parse(Console.ReadLine());

        list.RemoveAll(s => s.Id == id);

        list.ForEach(s => Console.WriteLine($"{s.Id} - {s.Name}"));
    }
}