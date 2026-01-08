using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Abejo_Activity2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Prompt for number of superheroes
            Console.Write("How many superheroes? ");
            int numHeroes = GetValidInt(1, 100);

            // Array of SuperHero objects
            SuperHero[] heroes = new SuperHero[numHeroes];

            // Input loop
            for (int i = 0; i < numHeroes; i++)
            {
                Console.WriteLine($"\n--- SuperHero {i + 1} ---");

                // Name entry
                string name;
                do
                {
                    Console.Write("Enter hero name: ");
                    name = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(name))
                        Console.WriteLine("Name cannot be blank.");
                } while (string.IsNullOrWhiteSpace(name));

                // Age entry with validation
                Console.Write("Enter hero age: ");
                int age = GetValidInt(5, 100);

                // Power entry
                string power;
                do
                {
                    Console.Write("Enter hero's super power: ");
                    power = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(power))
                        Console.WriteLine("Power cannot be blank.");
                } while (string.IsNullOrWhiteSpace(power));

                // Store SuperHero object
                heroes[i] = new SuperHero(name, age, power);
            }

            // Display details of all superheroes
            Console.WriteLine("\n--- SuperHero Details ---");
            foreach (var hero in heroes)
            {
                hero.Display();
            }

            Console.WriteLine("\nPress any key to exit.");
            Console.ReadKey();
        }

        // Helper for valid integer input within range
        static int GetValidInt(int min, int max)
        {
            int val;
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out val) && val >= min && val <= max)
                    break;
                Console.WriteLine($"Please enter a valid number between {min} and {max}: ");
            }
            return val;
        }

    }
}

