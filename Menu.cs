using Labb3_Liam.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb3_Liam
{
    internal class Menu
    {
        static bool run = true;
        public static void RunProgram()
        {
            while (run)
            {
                PrintMenu();
                MenuChoices();
            }
        }
        public static void PrintMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Välkommen! Detta är en navigerings app för din databas");
            Console.ResetColor();

            Console.WriteLine("\nVänligen välj ett val: \n\n" +
                "1. Visa alla elever\n2. Visa alla elever i en viss klass\n" +
                "3. Lägg till ny personal\n4. Avsluta");

        }

        public static void MenuChoices()
        {
            int number = Utilities.TryParseCheck();
            switch (number)
            {
                case 1:
                    Console.Clear();
                    int firstChoice = FirstChoiceReturn();
                    int secondChoice = SecondChoiceReturn();
                    ContextFunctions.ShowAllStudents(firstChoice, secondChoice);
                    break;
                case 2:
                    Console.Clear();
                    ContextFunctions.ShowStudentsInSpecificClass();
                    break;
                case 3:
                    Console.Clear();
                    Console.WriteLine("Skriv in förnamn: ");
                    string firstName = Console.ReadLine();
                    Console.WriteLine("Skriv in efternamn: ");
                    string lastName = Console.ReadLine();
                    ContextFunctions.AddStaffMember(firstName, lastName);
                    break;
                case 4:
                    Console.WriteLine("Programmet avslutas...");
                    Thread.Sleep(1500);
                    run = false;
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Du måste skriva ett nummer från 1 - 3");
                    Console.ResetColor();
                    break;
            }
        }

        public static int FirstChoiceReturn()
        {
            int firstChoice;
            Console.WriteLine("Vill du att eleverna ska vara sorterade på:\n" +
                        "1. Förnamn\n2. Efternamn");
            return firstChoice = Utilities.TryParseCheck();
        }
        public static int SecondChoiceReturn()
        {
            int secondChoice;
            Console.WriteLine("Ska sorteringen var stigande eller fallande:\n" +
                        "1. Stigande\n2. Fallande");
            return secondChoice = Utilities.TryParseCheck();
        }        
    }
}
