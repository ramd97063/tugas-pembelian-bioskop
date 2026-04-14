using System;

class Program
{
    static void Main()
    {
        int transaksiCount = 0;

        while (true)
        {
            if (transaksiCount > 5)
            {
                Console.WriteLine("Transaksi sudah lebih dari 5 kali. Program berhenti.");
                break;
            }

            Console.WriteLine("\n=== PENJUALAN TIKET BIOSKOP ===");
            Console.WriteLine("1. One Piece - 50000");
            Console.WriteLine("2. Dilan 1997 - 45000");
            Console.WriteLine("3. Surat Cinta Untuk Starla - 50000");
            Console.Write("Pilih film (1-3): ");
            int pilihan = int.Parse(Console.ReadLine());

            Console.Write("Jumlah tiket: ");
            int jumlah = int.Parse(Console.ReadLine());

            int harga = 0;
            string namaFilm = "";

            switch (pilihan)
            {
                case 1:
                    harga = 50000;
                    namaFilm = "One Piece";
                    break;
                case 2:
                    harga = 45000;
                    namaFilm = "Dilan 1997";
                    break;
                case 3:
                    harga = 50000;
                    namaFilm = "Surat Cinta Untuk Starla";
                    break;
                default:
                    Console.WriteLine("Pilihan tidak valid!");
                    continue;
            }

            double total = harga * jumlah;

            // Diskon 10% jika beli >= 5 tiket
            if (jumlah >= 5)
            {
                total *= 0.9;
            }

            // Diskon tambahan 5% jika transaksi >= 3 kali
            if (transaksiCount >= 3)
            {
                total *= 0.95;
            }

            Console.WriteLine("\n--- STRUK ---");
            Console.WriteLine("Film   : " + namaFilm);
            Console.WriteLine("Jumlah : " + jumlah);
            Console.WriteLine("Total  : Rp " + total);

            transaksiCount++;

            Console.Write("\nUlang transaksi? (y/n): ");
            string ulang = Console.ReadLine();

            if (ulang.ToLower() != "y")
            {
                break;
            }
        }

        Console.WriteLine("\nTerima kasih!");
    }
}