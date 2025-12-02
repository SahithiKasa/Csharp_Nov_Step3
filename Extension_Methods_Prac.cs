using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExtensionMethodsPractice
{
    public class Student
    {
        public string Name { get; set; }
        public int Marks { get; set; }

    }

    public static class StudentExtensions
    {
        public static string GetGrade(this Student s)
        {
            if (s.Marks >= 90)
                return "A+";
            if (s.Marks >= 75)
                return "A";
            if (s.Marks >= 60)
                return "B";
            if (s.Marks >= 40)
                return "C";
            return "Fail";
        }
    }

    class Program
    {
        static void Main()
        {
            Student s1 = new Student { Name = "Alice", Marks = 93 };

            s1.GetGrade();
            Console.WriteLine($"{s1.Name} Grade: {s1.GetGrade()}");
        }
    }
            
        }
    