using System;
using System.Collections.Generic;

namespace Examination_System
{
    class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Student> EnrolledStudents { get; set; } = new List<Student>();
    }

    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    class Instructor
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    internal class Program
    {
        static List<Course> courses = new List<Course>();
        static List<Student> students = new List<Student>();
        static List<Instructor> instructors = new List<Instructor>();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n==== Examination System ====");
                Console.WriteLine("1. List Courses & Exams");
                Console.WriteLine("2. Add Course");
                Console.WriteLine("3. Add Student");
                Console.WriteLine("4. Add Instructor");
                Console.WriteLine("5. Enroll Student in Course");
                Console.WriteLine("0. Exit");
                Console.Write("Choose: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ListCourses(); break;
                    case "2": AddCourse(); break;
                    case "3": AddStudent(); break;
                    case "4": AddInstructor(); break;
                    case "5": EnrollStudent(); break;
                    case "0": return;
                }
            }
        }

        static void ListCourses()
        {
            if (courses.Count == 0)
            {
                Console.WriteLine("No courses available.");
                return;
            }
            foreach (var c in courses)
            {
                Console.WriteLine($"Course: {c.Name}");
                if (c.EnrolledStudents.Count == 0)
                    Console.WriteLine("  No enrolled students.");
                else
                    foreach (var s in c.EnrolledStudents)
                        Console.WriteLine($"  - {s.Name}");
            }
        }

        static void AddCourse()
        {
            Console.Write("Enter Course Name: ");
            var name = Console.ReadLine();
            courses.Add(new Course { Id = courses.Count + 1, Name = name });
        }

        static void AddStudent()
        {
            Console.Write("Enter Student Name: ");
            var name = Console.ReadLine();
            students.Add(new Student { Id = students.Count + 1, Name = name });
        }

        static void AddInstructor()
        {
            Console.Write("Enter Instructor Name: ");
            var name = Console.ReadLine();
            instructors.Add(new Instructor { Id = instructors.Count + 1, Name = name });
        }

        static void EnrollStudent()
        {
            Console.WriteLine("Students:");
            foreach (var s in students)
                Console.WriteLine($"{s.Id}. {s.Name}");

            Console.Write("Enter Student Id: ");
            int sid = int.Parse(Console.ReadLine());

            Console.WriteLine("Courses:");
            foreach (var c in courses)
                Console.WriteLine($"{c.Id}. {c.Name}");

            Console.Write("Enter Course Id: ");
            int cid = int.Parse(Console.ReadLine());

            var student = students.Find(s => s.Id == sid);
            var course = courses.Find(c => c.Id == cid);

            if (student != null && course != null)
                course.EnrolledStudents.Add(student);
        }
    }
}
