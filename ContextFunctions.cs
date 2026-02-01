using Labb3_Liam.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb3_Liam
{
    internal class ContextFunctions
    {
        public static void ShowAllStudents(int firstChoice, int secondChoice)
        {
            Console.Clear();
            using (var context = new SchoolContext())
            {
                if (firstChoice == 1 && secondChoice == 1)
                {
                    var showAllStudents = context.Students
                        .OrderByDescending(s => s.FirstName).Reverse()
                        .ToList();

                    Console.WriteLine($"{"Name",-12} {"LastName",-15} {"SNN",-15} {"Adress",-20}\n");

                    foreach (var student in showAllStudents)
                    {
                        Console.WriteLine($"{student.FirstName,-12} {student.LastName,-15} {student.SocialSecurityNumber,-15} {student.Adress,-20}");
                    }
                }
                else if (firstChoice == 1 && secondChoice == 2)
                {
                    var showAllStudents = context.Students
                        .OrderByDescending(s => s.FirstName)
                        .ToList();

                    Console.WriteLine($"{"Name",-12} {"LastName",-15} {"SNN",-15} {"Adress",-20}");

                    foreach (var student in showAllStudents)
                    {
                        Console.WriteLine($"{student.FirstName,-12} {student.LastName,-15} {student.SocialSecurityNumber,-15} {student.Adress,-20}");
                    }
                }
                if (firstChoice == 2 && secondChoice == 1)
                {
                    var showAllStudents = context.Students
                        .OrderByDescending(s => s.LastName).Reverse()
                        .ToList();

                    Console.WriteLine($"{"Name",-12} {"LastName",-15} {"SNN",-15} {"Adress",-20}");

                    foreach (var student in showAllStudents)
                    {
                        Console.WriteLine($"{student.FirstName,-12} {student.LastName,-15} {student.SocialSecurityNumber,-15} {student.Adress,-20}");
                    }
                }
                else if (firstChoice == 2 && secondChoice == 2)
                {
                    var showAllStudents = context.Students
                        .OrderByDescending(s => s.LastName)
                        .ToList();

                    Console.WriteLine($"{"Name",-12} {"LastName",-15} {"SNN",-15} {"Adress",-20}");

                    foreach (var student in showAllStudents)
                    {
                        Console.WriteLine($"{student.FirstName,-12} {student.LastName,-15} {student.SocialSecurityNumber,-15} {student.Adress,-20}");
                    }
                }
                Utilities.Message();
            }
        }

        public static void ShowStudentsInSpecificClass()
        {
            ShowAllClasses();

            Console.WriteLine("Välj numret på klassen du vill se: ");
            int classChoice = Utilities.TryParseCheck();
            Console.Clear();

            using (var context = new SchoolContext())
            {
                var showStudents = context.Students                    
                    .Where(s => s.ClassId == classChoice)
                    .ToList();

                Console.WriteLine($"{"Name",-12} {"LastName",-15} {"SNN",-15} {"Adress",-20}");

                foreach (var student in showStudents)
                {
                    Console.WriteLine($"{student.FirstName,-12} {student.LastName,-15} {student.SocialSecurityNumber,-15} {student.Adress,-20}");
                }
            }
            Utilities.Message();
        }

        public static void ShowAllClasses()
        {
            using (var context = new SchoolContext())
            {
                var classes = context.Classes;

                Console.WriteLine("ClassNames");

                foreach (var specClass in classes)
                {
                    Console.WriteLine($"{specClass.ClassId}. {specClass.ClassName}");
                }
            }
        }

        public static void AddStaffMember(string firstName, string lastName)
        {
            using (var context = new SchoolContext())
            {
                var newStaff = new Staff()
                {
                    FirstName = firstName,
                    LastName = lastName
                };

                context.Staff.Add(newStaff);
                context.SaveChanges();

                Console.WriteLine($"\nNu är {firstName} {lastName} tillagd i databasen");
                Utilities.Message();
            }
        }
    }
}
