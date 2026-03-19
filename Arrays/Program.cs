/* Chokonyane Junior Sithole
 * 2028783880
 * 6 Auguest 2025
 * Practical 2 CSIS 1644
 */


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrays
{
    class Program
    {
        static void Main(string[] args)
        {
            // ----- 1A: 2D Array -----
            string[,] employeeRecords = new string[4, 5]
            {
                { "E101", "John", "Smith", "Manager", "Sales" },
                { "E102", "Sarah", "Brown", "Analyst", "Finance" },
                { "E103", "Mike", "Davis", "Clerk", "HR" },
                { "E104", "Linda", "Jones", "Engineer", "IT" }
            };

            Console.WriteLine("EMPLOYEE RECORDS".PadLeft(35));
            Console.WriteLine(new string('-', 50));
            Display2DArray(employeeRecords);
            Console.WriteLine();

            // ----- 1B: Jagged Array -----
            string[][] studentModules = new string[3][];
            studentModules[0] = new string[] { "CSIS1644", "BCIS1623", "EIOP1524", "EBCS1524" };
            studentModules[1] = new string[] { "CSIS2624", "BCIS2624", "EBUS1624", "ELRM2624", "ENOV2624" };
            studentModules[2] = new string[] { "CSIS2634", "BCIS2614", "EBUS1614" };

            Console.WriteLine("STUDENT MODULES".PadLeft(35));
            Console.WriteLine(new string('-', 50));
            DisplayJaggedArray(studentModules);
            Console.WriteLine();

            // ----- 1C: Parallel Arrays -----
            string[] Names = { "Alice", "Mike", "Ella" };
            int[] Ages = { 25, 30, 22 };
            string[] Professions = { "Software Developer", "Accountant", "Graphic Designer" };
            string[] Locations = { "Amsterdam", "Centurion", "Midrand" };

            Console.WriteLine("INDIVIDUAL INFO");
            Console.WriteLine(new string('-', 50));
            DisplayParallelArrays(Names, Ages, Professions, Locations);

            Console.ReadLine(); // So the console window stays open
        }

        // --- Method for 2D Array ---
        static void Display2DArray(string[,] array)
        {
            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int j = 0; j < array.GetLength(1); j++)
                {
                    Console.Write(array[i, j].PadRight(15));
                }
                Console.WriteLine();
            }
        }

        // --- Method for Jagged Array ---
        static void DisplayJaggedArray(string[][] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                Console.WriteLine("Student " + (i + 1) + ":");

                for (int j = 0; j < array[i].Length; j++)
                {
                    Console.Write(array[i][j] + " ");
                }

                Console.WriteLine();
                Console.WriteLine(new string('-', 30)); // border
            }
        }

        // --- Method for Parallel Arrays ---
        static void DisplayParallelArrays(string[] names, int[] ages, string[] professions, string[] locations)
        {
            for (int i = 0; i < names.Length; i++)
            {
                string output = string.Format("{0} is {1} years old, works as a {2}, and lives in {3}.",
                    names[i], ages[i], professions[i], locations[i]);
                Console.WriteLine(output);
            }
        }
    }
    
}
