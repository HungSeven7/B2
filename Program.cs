using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

class Student
{
    private int id;
    private string name;
    private int age;

    public int Id { get => id; set => id = value; }
    public string Name { get => name; set => name = value; }
    public int Age { get => age; set => age = value; }

    public Student()
    {
    }

    public Student(int id, string name, int age)
    {
        this.id = id;
        this.name = name;
        this.age = age;
    }

    public void Input()
    {
        Console.Write("Nhập mã số học sinh: ");
        Id = int.Parse(Console.ReadLine());      
        Console.Write("Nhập tên học sinh: ");
        Name = Console.ReadLine();
        Console.Write("Nhập tuổi học sinh: ");
        Age = int.Parse(Console.ReadLine());    
    }

    public void Show()
    {
        Console.WriteLine("Id: {0} | Tên: {1} | Tuổi: {2}", this.Id, this.Name, this.Age);
    }
}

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

        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("=== MENU ===");
            Console.WriteLine("1. In toàn bộ danh sách học sinh");
            Console.WriteLine("2. Tìm học sinh có tuổi từ 15 đến 18");
            Console.WriteLine("3. Tìm học sinh có tên bắt đầu bằng chữ \"A\"");
            Console.WriteLine("4. Tính tổng tuổi của tất cả học sinh");
            Console.WriteLine("5. Tìm học sinh có tuổi lớn nhất");
            Console.WriteLine("6. Sắp xếp danh sách theo tuổi tăng dần");
            Console.WriteLine("7. Thêm học sinh");
            Console.WriteLine("0. Thoát");
            Console.Write("Chọn chức năng (0-7): ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    DisplayStudentList(studentList);
                    break;
                case "2":
                    DisplayStudentsByAgeRange(studentList, 15, 18);
                    break;
                case "3":
                    DisplayStudentsByFirstLetter(studentList, "A");
                    break;
                case "4":
                    DisplayTotalAge(studentList);
                    break;
                case "5":
                    DisplayOldestStudent(studentList);
                    break;
                case "6":
                    SortStudentsByAge(studentList);
                    break;
                case "7":
                    AddStudent(studentList);
                    break;
                case "0":
                    exit = true;
                    Console.WriteLine("Kết thúc chương trình.");
                    break;
                default:
                    Console.WriteLine("Tùy chọn không hợp lệ. Vui lòng chọn lại.");
                    break;
            }
            Console.WriteLine();
        }
    }

    static void AddStudent(List<Student> studentList)
    {
        Console.WriteLine("=== Nhập thông tin học sinh ===");
        Student student = new Student();
        student.Input();
        studentList.Add(student);
        Console.WriteLine("Thêm học sinh thành công!");
    }

    static void DisplayStudentList(List<Student> studentList)
    {
        Console.WriteLine("=== Danh sách chi tiết thông tin học sinh ===");
        foreach (Student student in studentList)
        {
            student.Show();
        }
    }

    static void DisplayStudentsByAgeRange(List<Student> studentList, int minAge, int maxAge)
    {
        Console.WriteLine("=== Danh sách học sinh có tuổi từ {0} đến {1} ===", minAge, maxAge);
        var students = studentList.Where(s => s.Age >= minAge && s.Age <= maxAge).ToList();
        DisplayStudentList(students);
    }

    static void DisplayStudentsByFirstLetter(List<Student> studentList, string letter)
    {
        Console.WriteLine("=== Danh sách học sinh có tên bắt đầu bằng chữ \"{0}\" ===", letter);
        var students = studentList.Where(s => s.Name.StartsWith(letter, StringComparison.OrdinalIgnoreCase)).ToList();
        DisplayStudentList(students);
    }

    static void DisplayTotalAge(List<Student> studentList)
    {
        int totalAge = studentList.Sum(s => s.Age);
        Console.WriteLine("=== Tổng tuổi của tất cả học sinh: {0} ===", totalAge);
    }

    static void DisplayOldestStudent(List<Student> studentList)
    {
        Console.WriteLine("=== Học sinh có tuổi lớn nhất ===");
        if (!studentList.Any())
        {
            Console.WriteLine("Danh sách trống.");
            return;
        }
        int maxAge = studentList.Max(s => s.Age);
        var students = studentList.Where(s => s.Age == maxAge).ToList();
        DisplayStudentList(students);
    }

    static void SortStudentsByAge(List<Student> studentList)
    {
        Console.WriteLine("=== Danh sách học sinh được sắp xếp theo tuổi tăng dần ===");
        var sortedStudents = studentList.OrderBy(s => s.Age).ToList();
        DisplayStudentList(sortedStudents);
    }
}