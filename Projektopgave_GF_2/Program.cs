using System;

class Program
{
    const int MAX = 100;
    const int SIDE_STOERRELSE = 14;

    static int[] mobil = new int[MAX];
    static string[] fornavn = new string[MAX];
    static string[] efternavn = new string[MAX];
    static int[] alder = new int[MAX];
    static string[] adresse = new string[MAX];
    static int[] postnr = new int[MAX];
    static string[] by = new string[MAX];
    static string[] email = new string[MAX];
    static int[] frekvens = new int[MAX];

    static int antal = 0;

    static void Main()
    {
        Opret_Foruddefinerede_Brugere();

        bool kører = true;

        while (kører)
        {
            Console.Clear();
            Console.WriteLine("=== Nyhedsbrevssystem ===");
            Console.WriteLine("1. Opret bruger");
            Console.WriteLine("2. Find bruger");
            Console.WriteLine("3. Vis alle brugere");
            Console.WriteLine("4. Vis gennemsnitsalder");
            Console.WriteLine("5. Afslut");
            Console.Write("Vælg: ");

            int valg = int.Parse(Console.ReadLine());

            switch (valg)
            {
                case 1:
                    OpretBruger();
                    break;

                case 2:
                    FindBruger();
                    break;

                case 3:
                    VisAlleBrugere();
                    break;

                case 4:
                    Console.WriteLine("Gennemsnitsalder: " + BeregnGennemsnitsalder());
                    Console.ReadKey();
                    break;

                case 5:
                    kører = false;
                    break;

                default:
                    Console.WriteLine("Ugyldigt valg");
                    Console.ReadKey();
                    break;
            }
        }
    }

    // ================= Opret bruger =================
    static void OpretBruger()
    {
        Console.Clear();
        Console.Write("Indtast telefonnummer: ");
        int mobil_nr = int.Parse(Console.ReadLine());

        bool findes = false;
        int i = 0;

        while (i < antal)
        {
            if (mobil[i] == mobil_nr)
            {
                findes = true;
            }
            i++;
        }

        if (findes)
        {
            Console.WriteLine("Telefonnummer findes allerede!");
            Console.ReadKey();
        }
        else
        {
            mobil[antal] = mobil_nr;

            Console.Write("Fornavn: ");
            fornavn[antal] = Console.ReadLine();

            Console.Write("Efternavn: ");
            efternavn[antal] = Console.ReadLine();

            Console.Write("Alder: ");
            alder[antal] = int.Parse(Console.ReadLine());

            Console.Write("Adresse: ");
            adresse[antal] = Console.ReadLine();

            Console.Write("Postnummer: ");
            postnr[antal] = int.Parse(Console.ReadLine());

            Console.Write("By: ");
            by[antal] = Console.ReadLine();

            Console.Write("E-mail: ");
            email[antal] = Console.ReadLine();

            Console.Write("Frekvens (12=mdr, 4=kvartal, 1=år): ");
            frekvens[antal] = int.Parse(Console.ReadLine());

            antal++;

            Console.WriteLine("Bruger oprettet!");
            Console.ReadKey();
        }
    }

    // ================= Find bruger =================
    static void FindBruger()
    {
        Console.Clear();
        Console.Write("Indtast navn eller telefonnummer: ");
        string søg = Console.ReadLine();

        int viste = 0;
        int i = 0;

        while (i < antal)
        {
            if (Convert.ToString(mobil[i]).Contains(søg) ||
                fornavn[i].ToLower().Contains(søg.ToLower()) ||
                efternavn[i].ToLower().Contains(søg.ToLower()))
            {
                UdskrivBruger(i);
                viste++;

                if (viste % SIDE_STOERRELSE == 0)
                {
                    Console.WriteLine("Tryk en tast for næste side...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
            i++;
        }

        if (viste == 0)
        {
            Console.WriteLine("Ingen brugere fundet.");
        }

        Console.ReadKey();
    }

    // ================= Vis alle =================
    static void VisAlleBrugere()
    {
        Console.Clear();
        int viste = 0;
        int i = 0;

        while (i < antal)
        {
            UdskrivBruger(i);
            viste++;

            if (viste % SIDE_STOERRELSE == 0)
            {
                Console.WriteLine("Tryk en tast for næste side...");
                Console.ReadKey();
                Console.Clear();
            }
            i++;
        }

        Console.ReadKey();
    }

    static void UdskrivBruger(int i)
    {
        Console.WriteLine(
            mobil[i] + " | " +
            fornavn[i] + " " + efternavn[i] + " | " +
            alder[i] + " år | " +
            email[i] + " | Frekvens: " + frekvens[i]
        );
    }

    // ================= Matematik =================
    static double BeregnGennemsnitsalder()
    {
        int sum = 0;
        int i = 0;

        while (i < antal)
        {
            sum += alder[i];
            i++;
        }

        return (double)sum / antal;
    }

    // ================= Forudoprettede brugere =================
    static void Opret_Foruddefinerede_Brugere()
    {
        int i = 0;
        while (i < 20)
        {
            mobil[i] = 12345678 + i;
            fornavn[i] = "Navn" + i;
            efternavn[i] = "Efternavn" + i;
            alder[i] = 20 + i;
            adresse[i] = "Vej " + i;
            postnr[i] = 8000;
            by[i] = "Aarhus";
            email[i] = "test" + i + "@mail.dk";
            frekvens[i] = 12;
            i++;
            antal++;
        }
    }
}
