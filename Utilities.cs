using Azure.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Labb3_Liam
{
    internal class Utilities
    {
        public static int TryParseCheck()
        {
            int number;
            while (!int.TryParse(Console.ReadLine(), out number))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Du måste skriva ett nummer!");
                Console.ResetColor();
            }
            return number;
        }
        public static void Message()
        {
            Console.WriteLine("\nKlicka på valfri knapp för att fortsätta...");
            Console.ReadKey();
        }
    }
}
