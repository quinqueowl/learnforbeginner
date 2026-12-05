using System;
using System.Collections.Generic;
using System.Text;

namespace learnforbeginner.soalLatihan.foundation
{
    internal class Soal3
    {
        public static void Run()
        {
            Console.WriteLine("=== Celcius to Fahrenheit ===\n");

            Console.Write("Celcius: ");
            int celcius = int.Parse(Console.ReadLine());

            int fahrenheit = celcius * 9 / 5 + 32;
            Console.WriteLine($"Fahrenheit: {fahrenheit}");
        }
    }
}
