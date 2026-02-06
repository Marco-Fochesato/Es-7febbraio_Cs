using System;

namespace Es4
{
    internal class Program
    {
        static void Main(string[] args)
        {
			int altezza;
			bool x;
			do
			{
				Console.WriteLine("Inserisci l'altezza della piramide");
				x = int.TryParse(Console.ReadLine(), out altezza);
				if (!x || altezza < 1)
				{
					Console.WriteLine("Inserisci un numero valido");
				}
			} while (!x || altezza < 1);
			
            for (int i = 1; i <= altezza; i++)
			{
				// spazi in base al piano per allineare la piramide
				for (int j = 1; j <= altezza - i; j++)
				{
					Console.Write(" ");
				}
				// Stampa i numeri crescenti
				for (int k = 1; k <= i; k++)
				{
					Console.Write(k);
				}
				// stampa i numeri decrescenti
				for (int l = i - 1; l >= 1; l--)
				{
					Console.Write(l);
				}
				//a capo
				Console.WriteLine();
			}

        }

    }
}