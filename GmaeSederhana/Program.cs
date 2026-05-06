using System;

class Program
{
    static void Main()
    {
        bool Senter = false;
        bool Ending = false;
        while (Ending != true)
        {
            Console.Clear();
            Console.WriteLine("                        Selamat datang di game sederhana!                                ");
            Console.WriteLine("|========================================================================================|");
            Console.WriteLine("|Pemain terbangun di dasar sebuah menara tua yang konon bisa mengabulkan satu permintaan.|");
            Console.WriteLine("|Namun, menara ini penuh dengan teka-teki logis dan jebakan.(jika ingin keluar permainan |");
            Console.WriteLine("|tekan keyboard X)                                                                       |");
            Console.WriteLine("|========================================================================================|");
            Console.WriteLine("Kamu berada di ruangan batu yang dingin. Di depanmu ada dua pintu besar: satu terbuat");
            Console.WriteLine("dari Kayu Tua yang berlumut, dan satu lagi dari Besi Antik yang terasa dingin.");
            Console.Write("Apa yang akan kamu pilih : 1.Masuk pintu kayu 2.Masuk pintu besi (jawab dengan 1/2)");
            ConsoleKeyInfo pilihan = Console.ReadKey();
            Console.WriteLine(" ");
            if (pilihan.Key == ConsoleKey.D1)
            {
                Ending = pilihan1(Senter);
            }
            else if (pilihan.Key == ConsoleKey.D2)
            {
                Ending = pilihan2(ref Senter);
            }
            else if (pilihan.Key == ConsoleKey.X)
            {
                Ending = true;
            }
            else
            {
                Console.WriteLine("Masukkan input dengan benar");
            }
        }

    }
    static bool pilihan1(bool Senter)
    {
        Console.Clear();
        Console.WriteLine("Di balik pintu kayu, ternyata ada hutan kecil. Seorang penjaga tua memintamu memberikan");
        Console.WriteLine("'KUNCI CAHAYA' untuk lewat.");
        Console.Write("Apakah kamu mempunyainya?(y/n) ");
        ConsoleKeyInfo jawab = Console.ReadKey();
        Console.WriteLine(" ");
        if (jawab.Key == ConsoleKey.Y)
        {
            if (Senter == true)
            {
                Console.WriteLine("pemain punya item \"Senter\" (dari Ruang Mesin): Penjaga membiarkanmu lewat");
                return Ending();
            }
            else
            {
                Console.WriteLine("Penjaga mengusirmu kembali ke Ruang Mulai.");
                return false;
            }
        }
        else if (jawab.Key == ConsoleKey.N)
        {
            Console.WriteLine("Penjaga mengusirmu kembali ke Ruang Mulai.");
            return false;
        }
        else
        {
            Console.WriteLine("Penjaga membunuhmu karena jawaban yang aneh darimu [BAD ENDING]");

            return true;
        }

    }

    static bool pilihan2(ref bool Senter)
    {
        Console.Clear();
        Console.WriteLine("Ruangan ini penuh dengan uap panas dan roda gigi yang berputar. Di atas meja, ada sebuah.");
        Console.WriteLine("Senter Tua yang redup dan banyak gas beracun yang menyebar");
        Console.WriteLine("Apa yang kamu pilih: 1.Ambil Senter 2.Periksa tuas yang mengarah ke pintu(jawab dengan 1/2)");
        ConsoleKeyInfo pilih = Console.ReadKey();
        Console.WriteLine("");
        if (pilih.Key == ConsoleKey.D1)
        {
            Console.WriteLine("Kamu mengambil senter itu");
            Senter = true;
            return false;
        }else if(pilih.Key == ConsoleKey.D2)
        {
            Console.WriteLine("Kamu menarik tuas itu tapi ternyata itu membuat pintu yang menjadi jala keluarmu tertutup");
            Console.WriteLine("[BAD ENDING]");
            return true;
        }
        else
        {
            Console.WriteLine("Kamu terlalu lama di ruangan itu dengan memutuskan hal yang aneh kamu terkena racun dari gas");
            Console.WriteLine("[BAD ENDING]");
            return true;
        }

    }

    static bool Ending()
    {
        Console.WriteLine("Setelah melewati penjaga, kamu sampai di puncak menara. Ada sebuah kristal ajaib yang");
        Console.WriteLine("bersinar.");
        Console.WriteLine("Kamu memiliki 2 pilihan: 1.Menyentuh Kristal 2.Menghancurkan Kristal (1/2)");
        ConsoleKeyInfo jawaban = Console.ReadKey();
        Console.WriteLine(" ");
        if(jawaban.Key == ConsoleKey.D1)
        {
            Console.WriteLine("Ending:Kamu menjadi penguasa menara itu sekarang");
            return true;
        }else if(jawaban.Key == ConsoleKey.D2)
        {
            Console.WriteLine("Ending:Kamu kembali ke rumahmu dengan selamat");
            return true;
        }
        else
        {
            Console.WriteLine("Ending:Kamu terlalu kagum dengan kristal ajaib yang indah sehingga kamu memutuskan untuk");
            Console.WriteLine("       menjaga kristal itu sebagai tembok terakhir sebelum menuju kristal");
            return true;
        }

    }
}
