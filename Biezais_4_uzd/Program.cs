using System;

class Program
{
    static void Main()
    {
        int skaits = 0;
        int summa = 0;
        int pozitivie = 0;
        int negativie = 0;
        int lielakais = 0;
        int skaitlis = 1;

        Console.WriteLine("Programma: Skaitlu analize");

        while (skaitlis != 0)
        {
            Console.Write("Ievadi veselu skaitli (0 - beigt): ");
            skaitlis = Convert.ToInt32(Console.ReadLine());

            if (skaitlis != 0)
            {
                skaits++;
                summa = summa + skaitlis;

                if (skaits == 1)
                {
                    lielakais = skaitlis;
                }

                if (skaitlis > lielakais)
                {
                    lielakais = skaitlis;
                }

                if (skaitlis > 0)
                {
                    pozitivie++;
                }
                else
                {
                    negativie++;
                }
            }
        }

        if (skaits == 0)
        {
            Console.WriteLine("Nav ievadits neviens skaitlis");
        }
        else
        {
            double videjais = (double)summa / skaits;

            Console.WriteLine("Skaits: " + skaits);
            Console.WriteLine("Summa: " + summa);
            Console.WriteLine("Videjais: " + videjais.ToString("F2"));
            Console.WriteLine("Pozitivie: " + pozitivie);
            Console.WriteLine("Negativie: " + negativie);
            Console.WriteLine("Lielakais: " + lielakais);
        }
    }
}