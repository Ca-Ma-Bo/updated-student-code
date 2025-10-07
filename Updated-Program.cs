using System;
using System.Collections.Generic;
using System.Linq;

namespace MergedGradebook
{
    public class Student
    {
        public string Name { get; set; }
        public List<int> Grades { get; } = new List<int>();

        public int grade => (int)Math.Round(GetAverageGrade(), MidpointRounding.AwayFromZero);

        public Student(string name) => Name = name?.Trim() ?? "";

        public void AddGrade(int grade) => Grades.Add(grade);

        public double GetAverageGrade() => Grades.Count > 0 ? Grades.Average() : 0.0;
    }

    public class Classroom
    {
        public string Classname { get; set; } = "Unnamed Class";
        public List<Student> Students { get; } = new List<Student>();

        public void AddStudent(Student student)
        {
            if (student == null || string.IsNullOrWhiteSpace(student.Name)) return;

            var existing = Students.FirstOrDefault(s =>
                string.Equals(s.Name, student.Name, StringComparison.OrdinalIgnoreCase));

            if (existing == null)
            {
                Students.Add(student);
            }
            else
            {
                foreach (var g in student.Grades) existing.AddGrade(g);
            }
        }

        public double GetClassAverage() =>
            Students.Count > 0 ? Students.Average(s => s.GetAverageGrade()) : 0.0;

        public void DisplayStudents()
        {
            foreach (var student in Students)
            {
                Console.WriteLine($"Name: {student.Name}, Grade: {student.grade}");
            }
        }

        public void DisplayClassInfo()
        {
            Console.WriteLine($"\nClass Name: {Classname}");
            DisplayStudents();
            if (Students.Count > 0)
            {
                Console.WriteLine($"Average Grade: {GetClassAverage():F1}");
            }
            else
            {
                Console.WriteLine("No students in the class.");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            var classroom = new Classroom();

            Console.Write("Enter class name: ");
            classroom.Classname = Console.ReadLine()?.Trim() ?? "Unnamed Class";
            Console.WriteLine();

            while (true)
            {
                Console.Write("Enter student name (or done to stop): ");
                string name = Console.ReadLine()?.Trim() ?? "";

                if (name.Equals("done", StringComparison.OrdinalIgnoreCase))
                    break;

                if (string.IsNullOrWhiteSpace(name))
                    continue;

                var student = new Student(name);

                while (true)
                {
                    Console.Write($"Enter grade for {name} (or -1 to stop): ");
                    var raw = Console.ReadLine();

                    if (!int.TryParse(raw, out int gradeInput))
                        continue;

                    if (gradeInput == -1)
                        break;

                    if (gradeInput < 0 || gradeInput > 100)
                        continue;

                    student.AddGrade(gradeInput);
                }

                classroom.AddStudent(student);
                Console.WriteLine();
            }

            Console.WriteLine("\nClassroom Summary:");
            Console.WriteLine($"Class Name: {classroom.Classname}");
            foreach (var s in classroom.Students)
            {
                Console.WriteLine($"{s.Name} - Average Grade: {s.GetAverageGrade():F1}");
            }

            Console.WriteLine($"\nOverall Class Average: {classroom.GetClassAverage():F1}");
        }
    }
}
