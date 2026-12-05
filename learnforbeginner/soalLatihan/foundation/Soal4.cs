using System;
using System.Collections.Generic;
using System.Text;

namespace learnforbeginner.soalLatihan.foundation
{
    internal class Soal4
    {
        public static void Run()
        {
            Console.WriteLine("=== Konversi waktu ===\n");

            Console.Write("Masukkan detik: ");
            int detikTotal = int.Parse(Console.ReadLine());

            int hari = detikTotal / 86400;
            int sisaHari = detikTotal % 86400;

            int jam = sisaHari / 3600;
            int sisaJam = sisaHari % 3600;

            int menit = sisaJam / 60;
            int detik = sisaJam % 60;

            // kalau ingin menambahkan mili second sebagai waktu terakhir, maka semua nya perlu dikali dengan x 1000
            Console.WriteLine($"{hari} hari {jam} jam {menit} menit {detik} detik");
        }

    }
}
