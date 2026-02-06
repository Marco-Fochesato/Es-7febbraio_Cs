using System;
namespace Es3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Inserisci una parola:");
            string p = (Console.ReadLine() ?? "").ToLower();

            bool a = false, e = false, i = false, o = false, u = false;
            for (int j = 0; j < p.Length; j++)
            {
                char ch = p[j];
                if (ch == 'a') a = true;
                else if (ch == 'e') e = true;
                else if (ch == 'i') i = true;
                else if (ch == 'o') o = true;
                else if (ch == 'u') u = true;
            }

                int conto = (a ? 1 : 0) + (e ? 1 : 0) + (i ? 1 : 0) + (o ? 1 : 0) + (u ? 1 : 0);
                Console.WriteLine(conto >= 4 ? "La parola è magica." : "La parola non è magica.");
            
        }
    }
}