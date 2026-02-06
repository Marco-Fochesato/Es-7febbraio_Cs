using System;

namespace Es1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            int num = 0;
            bool x = false; 

            do{
            Console.WriteLine("Inserisci numero da verificare:");
            x = int.TryParse(Console.ReadLine(), out num);

            } while (num < 0 || !x);

            int somm = 0;
            int prod = 1;

            //continua finchè non finisce le cifre e va a 0
            while (num > 0)
            {
                int dec = num % 10;  //resto (ultima cifra)
                somm += dec;
                prod *= dec;
                num /= 10;  //tologo la cifra appena usata
            }

            //la somma deve essere divisibile per 3 e il prodotto deve essere divisibile per 2
            if (somm % 3 == 0 && prod % 2 == 0)
            {
                Console.WriteLine("Il numero è valido.");
            }
            else
            {
                Console.WriteLine("Il numero non è valido.");
            }

        }
    }
}