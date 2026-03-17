using System;
using System.Collections.Generic;

namespace tpModul4_103082400040
{
    public class KodeBuah
    {
        // table-driven menggunakan dictionary
        private static readonly Dictionary<string, string> tabelBuah = new Dictionary<string, string>
        {
            { "Apel", "A00" },
            { "Aprikot", "B00" },
            { "Alpukat", "C00" },
            { "Pisang", "D00" },
            { "Paprika", "E00" },
            { "Blackberry", "F00" },
            { "Ceri", "H00" },
            { "Kelapa", "I00" },
            { "Jagung", "J00" },
            { "Kurma", "K00" },
            { "Durian", "L00" },
            { "Anggur", "M00" },
            { "Melon", "N00" },
            { "Semangka", "O00" }
        };

        public static string getKodeBuah(string namaBuah)
        {
            if (tabelBuah.ContainsKey(namaBuah))
            {
                return tabelBuah[namaBuah];
            }
            return "Kode tidak ditemukan";
        }
    }

    public class PosisiKarakterGame
    {
        public enum State { BERDIRI, JONGKOK, TERBANG, TENGKURAP }

        private State currentState;
        private State previousState; 
        private const int KASUS_NIM = 0;

        public PosisiKarakterGame()
        {
            currentState = State.BERDIRI;
            previousState = State.BERDIRI;
            Console.WriteLine("Karakter dibuat. State awal: Berdiri");
        }

        public void UbahState(State newState)
        {
            previousState = currentState;
            currentState = newState;

            // logika output berdasarkan kasus NIM
            if (KASUS_NIM == 0)
            {

            }
            else if (KASUS_NIM == 1)
            {
                if (currentState == State.BERDIRI)
                {
                    Console.WriteLine("posisi standby");
                }
                else if (currentState == State.TENGKURAP)
                {
                    Console.WriteLine("posisi istirahat");
                }
            }
            else if (KASUS_NIM == 2)
            {
                // Kasus 2: Output saat transisi spesifik
                if (previousState == State.TERBANG && newState == State.JONGKOK)
                {
                    Console.WriteLine("posisi landing");
                }
                else if (previousState == State.BERDIRI && newState == State.TERBANG)
                {
                    Console.WriteLine("posisi take off");
                }
            }
        }

        // Method khusus untuk Kasus 0 (NIM % 3 == 0)
        public void TekanTombolW()
        {
            Console.WriteLine("tombol arah atas ditekan");
        }

        public void TekanTombolS()
        {
            Console.WriteLine("tombol arah bawah ditekan");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== JURNAL MODUL 4 ===");
            Console.WriteLine("Nama: [NAMA ANDA]");
            Console.WriteLine("NIM : [NIM ANDA]");
            Console.WriteLine("=====================\n");

            // 1. Testing Table-Driven (KodeBuah)
            Console.WriteLine("--- Testing Table-Driven (KodeBuah) ---");
            Console.WriteLine($"Kode Apel: {KodeBuah.getKodeBuah("Apel")}");
            Console.WriteLine($"Kode Durian: {KodeBuah.getKodeBuah("Durian")}");
            Console.WriteLine($"Kode Mangga: {KodeBuah.getKodeBuah("Mangga")}"); 
            Console.WriteLine();

            // 2. Testing State-Based (PosisiKarakterGame)
            Console.WriteLine("--- Testing State-Based (PosisiKarakterGame) ---");
            PosisiKarakterGame karakter = new PosisiKarakterGame();

            // Simulasi Tombol
            karakter.TekanTombolW();
            karakter.TekanTombolS();

            karakter.UbahState(PosisiKarakterGame.State.TERBANG); 
            karakter.UbahState(PosisiKarakterGame.State.JONGKOK);   
            karakter.UbahState(PosisiKarakterGame.State.TENGKURAP);
            karakter.UbahState(PosisiKarakterGame.State.BERDIRI);  

            Console.WriteLine("\n=== Selesai ===");
            Console.WriteLine("Tekan sembarang tombol untuk keluar...");
            Console.ReadKey();
        }
    }
}