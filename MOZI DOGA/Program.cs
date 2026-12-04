using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOZI_DOGA
{
    internal class Program
    {
        // Az ülőhelyek egyszerű számozott listát alkotnak: 1, 2, ..., 20.
        // Egyetlen, EGYDIMENZIÓS tömb: false = szabad, true = foglalt.
        private static bool[] Foglalt = new bool[20];

        private static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.Clear();

                Console.WriteLine();
                Console.WriteLine("========== MOZI – HELYFOGLALÁS ==========");
                Console.WriteLine("1. Helyek megjelenítése");
                Console.WriteLine("2. Helyfoglalás");
                Console.WriteLine("3. Foglalás lemondása");
                Console.WriteLine("4. Statisztika");
                Console.WriteLine("5. Első szabad hely");
                Console.WriteLine("0. Kilépés");

                int valasztas = SzamBekeres("Választás: ");
                Console.WriteLine();

                switch (valasztas)
                {
                    case 1: HelyekKiirasa(); break;
                    case 2: Foglalas(); break;
                    case 3: Lemondas(); break;
                    case 4: Statisztika(); break;
                    case 5: ElsoSzabadHely(); break;
                    case 0: return;
                    default: Console.WriteLine("Nincs ilyen menüpont."); Console.ReadLine(); break;
                }
            }
        }

        // KÉSZ: biztonságos egészszám-beolvasás.
        private static int SzamBekeres(string kerdes)
        {
            int szam;
            while (true)
            {
                Console.Write(kerdes);
                if (int.TryParse(Console.ReadLine(), out szam))
                {
                    return szam;
                }
                Console.WriteLine("Egész számot adj meg!");
            }
        }

        // KÉSZ: a helyszám alapján meghatározza a jegy árát.
        // Csak az 1–20 közötti helyszámokra használjuk.
        private static int HelyAra(int helyszam)
        {
            if (helyszam <= 5) return 3000;
            if (helyszam <= 15) return 2500;
            return 2000;
        }

        // 1. FELADAT – 15 pont
        private static void HelyekKiirasa()
        {
            Console.Clear();

            Console.WriteLine("TODO: mind a 20 hely száma, O/X állapota és jegyára.");

            Console.WriteLine();

            string igaz = "";

            for (int i = 0; i < Foglalt.Length; i++)
            {

                if (Foglalt[i] == true)
                {
                    igaz = "X";
                }
                else
                {
                    igaz = "O";
                }

                Console.WriteLine($"{i + 1}. Hely: {igaz}   Ára: {HelyAra(i)}");
            }

            Console.ReadLine();

        }

        // 2. FELADAT – 25 pont
        private static void Foglalas()
        {
            Console.Clear();

            Console.WriteLine("TODO: helyszám bekérése, ellenőrzése, foglalás.");

            Console.WriteLine();

            Console.Write("Add meg, hogy melyik helyre szeretnél ülni (1-20): ");
            int helyszam = Convert.ToInt32(Console.ReadLine());

            if (helyszam > 20 || helyszam < 1)
            {
                Console.WriteLine("Hiba! 1-20 között adj meg számot!");
                Console.ReadLine();
                return;
            }

            if (Foglalt[helyszam - 1] == true)
            {
                Console.WriteLine("Hiba! A hely már foglalt!");
                Console.ReadLine();
                return;
            }

            Foglalt[helyszam - 1] = true;
            Console.WriteLine($"Sikeres foglalás! A hely ára: {HelyAra(helyszam)}");

            Console.ReadLine();

        }

        // 3. FELADAT – 20 pont
        private static void Lemondas()
        {
            Console.Clear();

            Console.WriteLine("TODO: egy meglévő foglalás lemondása.");

            Console.WriteLine();

            Console.Write("Add meg, hogy melyik helyet szeretnéd lemondani (1-20): ");
            int lemondas = Convert.ToInt32(Console.ReadLine());

            if (lemondas > 20 || lemondas < 1)
            {
                Console.WriteLine("Hiba! 1-20 között adj meg számot!");
                Console.ReadLine();
                return;
            }

            if (Foglalt[lemondas - 1] == false)
            {
                Console.WriteLine("Hiba! A hely még szabad!");
                Console.ReadLine();
                return;
            }

            Foglalt[lemondas - 1] = false;
            Console.WriteLine("Sikeresen lemondtad a helyed!");

            Console.ReadLine();
        }

        // 4. FELADAT – 25 pont
        private static void Statisztika()
        {
            Console.Clear();

            Console.WriteLine("TODO: foglalt/szabad helyek, bevétel és kihasználtság.");

            Console.WriteLine();

            int szabad = 0;
            int foglalt = 0;
            int bevetel = 0;

            for (int i = 0; i < Foglalt.Length; i++)
            {
                if (Foglalt[i] == true)
                {
                    foglalt++;
                    bevetel += HelyAra(i + 1);
                }
                else
                {
                    szabad++;
                }

            }

            float kihasznaltsag = (float)foglalt / 20 * 100;

            Console.WriteLine($"Szabad helyek száma: {szabad}, Foglalt helyek száma: {foglalt}");
            Console.WriteLine($"A mozi bevétele a jelenlegi foglalásokból: {bevetel}");
            Console.WriteLine($"A mozi helyeinek kihasználtsága: {kihasznaltsag}%");

            Console.ReadLine();
        }

        // 5. FELADAT – 15 pont
        private static void ElsoSzabadHely()
        {
            Console.Clear();

            Console.WriteLine("TODO: a legkisebb számú szabad hely megkeresése.");

            Console.WriteLine();

            for (int i = 0; i < Foglalt.Length; i++)
            {
                if (Foglalt[i] == false)
                {
                    Console.WriteLine($"A legkisebb számú szabad hely: {i + 1}");
                    Console.ReadLine();
                    return;
                }
            }

            Console.WriteLine("Nincs szabad hely!");
            Console.ReadLine();
        }
    }
}