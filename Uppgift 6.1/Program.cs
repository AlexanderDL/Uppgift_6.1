
using System;
namespace Uppgift_6._1
{
    class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();

            Console.WriteLine("Hur många spelare deltar?");
            int antal = int.Parse(Console.ReadLine());

            int[] poang = new int[antal];
            int hogstaPoang = 0;
            int vinnare = 0;

            for (int i = 0; i < antal; i++)
            {
                poang[i] = random.Next(0, 101);

                Console.WriteLine("Spelare " + (i + 1) + ": " + poang[i] + " poäng");

                if (poang[i] > hogstaPoang || i == 0)
                {
                    hogstaPoang = poang[i];
                    vinnare = i + 1;
                }
            }

            Console.WriteLine("Vinnaren är spelare " + vinnare);
            Console.WriteLine("Högsta poäng: " + hogstaPoang);
        }
    }
}
