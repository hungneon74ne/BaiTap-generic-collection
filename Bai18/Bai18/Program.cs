using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public string Name;
    public double Score;
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Sinh viên: Lê Việt Hưng - MSV: 23115053122313");

        List<Student> list = new List<Student>
        {
            new Student{Name="An",Score=7.5},
            new Student{Name="Bình",Score=9},
            new Student{Name="Hưng",Score=8.5}
        };

        var top = list.OrderByDescending(s => s.Score).First();

        Console.WriteLine($"Sinh viên điểm cao nhất: {top.Name} - {top.Score}");
    }
}