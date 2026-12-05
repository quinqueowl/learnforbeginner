using System;

namespace learnforbeginner.soalLatihan.foundation 
{
    internal static class Soal1
    {
        public static void Run()
        {
            Console.WriteLine("=== Input User ===\n");

            Console.Write("Siapa nama mu? : ");
            string nama = Console.ReadLine();

            Console.Write("Berapa umur mu? : ");
            int umur = int.Parse(Console.ReadLine());

            Console.Write("Berapa tinggi mu? : ");
            double tinggi = double.Parse(Console.ReadLine());

            Console.WriteLine($"Nama user: {nama}\t Umur user: {umur}\t Tinggi user: {tinggi}");
        }
    }
}