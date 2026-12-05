using System;
using System.Collections.Generic;
using System.Text;

namespace learnforbeginner.soalLatihan.foundation
{
    internal class Soal2
    {
        public static void Run()
        {
            Console.WriteLine("=== Kalkulator Sederhana ===\n");

            Console.Write("Angka pertama: ");
            double angkaPertama = double.Parse(Console.ReadLine());

            Console.Write("Angka kedua: ");
            double angkaKedua = double.Parse(Console.ReadLine());

            Console.WriteLine($"Tambah = {angkaPertama + angkaPertama}");
            Console.WriteLine($"Kurang = {angkaPertama - angkaKedua}");
            Console.WriteLine($"Kali = {angkaPertama * angkaKedua}");
            Console.WriteLine($"Bagi = {angkaPertama / angkaKedua}");
            Console.WriteLine($"Sisa = {angkaPertama % angkaKedua}");
        }
    }
}
