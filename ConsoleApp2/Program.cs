using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>()
        {
            new Student() { Id = 1, Name = "Nguyen Van An", Age = 18 },
            new Student() { Id = 2, Name = "Anh Long", Age = 18 },
            new Student() { Id = 3, Name = "Vu Chi Anh", Age = 15 },
            new Student() { Id = 4, Name = "Hong Cuong", Age = 20 },
            new Student() { Id = 5, Name = "Ha", Age = 17 }
        };

        Console.WriteLine("\na. Danh sach hoc sinh:");
        students.ForEach(s => Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}"));

        Console.WriteLine("\nb. Tuoi 15-18:");
        students.Where(s => s.Age >= 15 && s.Age <= 18)
                .ToList().ForEach(s => Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}"));

        Console.WriteLine("\nc. Ten bat dau bang 'A':");
        students.Where(s => s.Name.StartsWith("A"))
                .ToList().ForEach(s => Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}"));

        Console.WriteLine($"\nd. Tong tuoi: {students.Sum(s => s.Age)}");

        var maxAge = students.Max(s => s.Age);
        Console.WriteLine($"\ne. Lon nhat: {students.First(s => s.Age == maxAge).Name} ({maxAge})");

        Console.WriteLine("\nf. Sap xep theo tuoi tang dan:");
        students.OrderBy(s => s.Age)
                .ToList().ForEach(s => Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}"));
    }
}
