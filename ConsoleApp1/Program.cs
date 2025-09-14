using System;
using System.Collections.Generic;
using System.Linq;

 public class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "An", Age = 16 },
            new Student { Id = 2, Name = "Binh", Age = 17 },
            new Student { Id = 3, Name = "Anh", Age = 15 },
            new Student { Id = 4, Name = "Cuong", Age = 18 },
            new Student { Id = 5, Name = "Bao", Age = 14 }
        };

        // a. In toàn bộ danh sách học sinh
        Console.WriteLine("a. Danh sach hoc sinh:");
        foreach (var s in students)
            Console.WriteLine($"Id: {s.Id}, Name: {s.Name}, Age: {s.Age}");

        // b. Học sinh có tuổi từ 15 đến 18
        var age15to18 = students.Where(s => s.Age >= 15 && s.Age <= 18).ToList();
        Console.WriteLine("\nb. Hoc sinh co tuoi tu 15 den 18:");
        foreach (var s in age15to18)
            Console.WriteLine($"Id: {s.Id}, Name: {s.Name}, Age: {s.Age}");

        // c. Học sinh có tên bắt đầu bằng "A"
        var nameStartsWithA = students.Where(s => s.Name.StartsWith("A", StringComparison.OrdinalIgnoreCase)).ToList();
        Console.WriteLine("\nc. Hoc sinh co ten bat dau bang 'A':");
        foreach (var s in nameStartsWithA)
            Console.WriteLine($"Id: {s.Id}, Name: {s.Name}, Age: {s.Age}");

        // d. Tổng tuổi của tất cả học sinh
        int totalAge = students.Sum(s => s.Age);
        Console.WriteLine($"\nd. Tong tuoi cua tat ca hoc sinh: {totalAge}");

        // e. Học sinh có tuổi lớn nhất
        int maxAge = students.Max(s => s.Age);
        var oldestStudents = students.Where(s => s.Age == maxAge).ToList();
        Console.WriteLine("\ne. Hoc sinh co tuoi lon nhat:");
        foreach (var s in oldestStudents)
            Console.WriteLine($"Id: {s.Id}, Name: {s.Name}, Age: {s.Age}");

        // f. Sắp xếp danh sách học sinh theo tuổi tăng dần
        var sortedByAge = students.OrderBy(s => s.Age).ToList();
        Console.WriteLine("\nf. Danh sach hoc sinh theo tuoi tang dan:");
        foreach (var s in sortedByAge)
            Console.WriteLine($"Id: {s.Id}, Name: {s.Name}, Age: {s.Age}");
    }
}
