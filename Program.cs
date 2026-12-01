using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        List<Student> studentList = new List<Student>()
        {
            new Student(1, "An", 16),
            new Student(2, "Bình", 18),
            new Student(3, "Anh", 20),
            new Student(4, "Cường", 15),
            new Student(5, "Dũng", 17),
            new Student(6, "Hà", 14)
        };

        // a. In toàn bộ danh sách học sinh
        Console.WriteLine("=== a. Danh sách toàn bộ học sinh ===");
        DisplayStudentList(studentList);
        Console.WriteLine();

        // b. Học sinh có tuổi từ 15 đến 18
        DisplayStudentsByAgeRange(studentList, 15, 18);
        Console.WriteLine();

        // c. Học sinh có tên bắt đầu bằng chữ "A"
        DisplayStudentsByFirstLetter(studentList, "A");
        Console.WriteLine();

        // d. Tổng tuổi của tất cả học sinh
        DisplayTotalAge(studentList);
        Console.WriteLine();

        // e. Học sinh có tuổi lớn nhất
        DisplayOldestStudent(studentList);
        Console.WriteLine();

        // f. Sắp xếp theo tuổi tăng dần
        SortStudentsByAge(studentList);
    }

    // In danh sách học sinh ra màn hình
    static void DisplayStudentList(List<Student> studentList)
    {
        foreach (Student student in studentList)
        {
            student.Show();
        }
    }

    // b. Học sinh có tuổi từ 15 đến 18
    static void DisplayStudentsByAgeRange(List<Student> studentList, int minAge, int maxAge)
    {
        Console.WriteLine("b. Danh sách học sinh có tuổi từ {0} đến {1}", minAge, maxAge);
        var students = studentList.Where(s => s.Age >= minAge && s.Age <= maxAge).ToList();
        DisplayStudentList(students);
    }

    // c. Học sinh có tên bắt đầu bằng chữ "A"
    static void DisplayStudentsByFirstLetter(List<Student> studentList, string letter)
    {
        Console.WriteLine("c. Danh sách học sinh có tên bắt đầu bằng chữ \"{0}\"", letter);
        var students = studentList.Where(s => s.Name.StartsWith(letter, StringComparison.OrdinalIgnoreCase)).ToList();
        DisplayStudentList(students);
    }

    // d. Tổng tuổi của tất cả học sinh
    static void DisplayTotalAge(List<Student> studentList)
    {
        int totalAge = studentList.Sum(s => s.Age);
        Console.WriteLine("d. Tổng tuổi của tất cả học sinh: {0}", totalAge);
    }

    // e. Học sinh có tuổi lớn nhất
    static void DisplayOldestStudent(List<Student> studentList)
    {
        Console.WriteLine("e. Học sinh có tuổi lớn nhất");
        if (!studentList.Any())
        {
            Console.WriteLine("Danh sách trống.");
            return;
        }
        int maxAge = studentList.Max(s => s.Age);
        var students = studentList.Where(s => s.Age == maxAge).ToList();
        DisplayStudentList(students);
    }

    // f. Sắp xếp theo tuổi tăng dần
    static void SortStudentsByAge(List<Student> studentList)
    {
        Console.WriteLine("f. Danh sách học sinh sau khi sắp xếp theo tuổi tăng dần");
        var sortedStudents = studentList.OrderBy(s => s.Age).ToList();
        DisplayStudentList(sortedStudents);
    }
}