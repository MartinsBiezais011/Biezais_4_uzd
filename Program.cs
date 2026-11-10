using System;

namespace Biezais_4_uzd
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Programma: \"Skaitļu analīze\"");

            int count = 0;
            int sum = 0;
            int pozitivie = 0;
            int negativie = 0;
            int? lielakais = null; // Izmantojam nullable, lai varētu noteikt, vai vispār ir ievadīts skaitlis

            while (true)
            {
                Console.Write("Ievadiet veselu skaitli (0 - beigt): ");
                string input = Console.ReadLine();

                // Pārbaudām, vai ievade ir derīgs vesels skaitlis
                if (int.TryParse(input, out int skaitlis))
                {
                    if (skaitlis == 0)
                    {
                        break; // Nulle tikai beidz ievadi, un to neskaita
                    }

                    count++;
                    sum += skaitlis;

                    if (skaitlis > 0)
                    {
                        pozitivie++;
                    }
                    else if (skaitlis < 0)
                    {
                        negativie++;
                    }

                    // Aprēķinām lielāko skaitli
                    if (lielakais == null || skaitlis > lielakais)
                    {
                        lielakais = skaitlis;
                    }
                }
                else
                {
                    Console.WriteLine("Lūdzu, ievadiet derīgu veselu skaitli!");
                }
            }

            Console.WriteLine();

            // Izvades rezultāti atbilstoši nosacījumiem
            if (count == 0)
            {
                Console.WriteLine("Nav ievadīts neviens skaitlis");
            }
            else
            {
                double videjs = (double)sum / count;

                Console.WriteLine($"Skaits: {count}; summa: {sum}; vidējais: {videjs:F2}; pozitīvi: {pozitivie}; negatīvi: {negativie}; lielākais: {lielakais}");
            }
        }
    }
}


