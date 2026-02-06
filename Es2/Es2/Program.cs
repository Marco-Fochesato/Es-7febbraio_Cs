using System;

namespace Es2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n=0;
            bool x;
            do
            {
                Console.WriteLine("Inserisci un numero:");
                x = int.TryParse(Console.ReadLine(), out n);
            } while (n<0 || !x);

            // Converto il numero in stringa per accedere alle cifre
            string nStr = n.ToString();
            
            // Se il numero ha meno di 2 cifre è sicura
            if (nStr.Length < 2)
            {
                Console.WriteLine("Il numero è una strada sicura!");
                return;
            }

            // metto le cifre in un array
            int[] cifre= new int[nStr.Length];
            for (int i = 0; i < nStr.Length; i++)
            {
                cifre[i] = int.Parse(nStr[i].ToString());
            }

            // Se la prima cifra è uguale alla seconda
            if (cifre[0] == cifre[1])
            {
                Console.WriteLine("Il numero NON è una strada sicura!");
                return;
            }

            // guardo se inizia crescente o decrescente
            bool iniziaCrescente = cifre[0] < cifre[1];

            // Verifico il numero
            bool èStradaSicura = true;
            for (int i = 0; i < cifre.Length - 1; i++)
            {
                if (i % 2 == 0) // posizioni pari
                {
                    if (iniziaCrescente)
                    {
                        // Deve essere crescente
                        if (cifre[i] >= cifre[i + 1])
                        {
                            èStradaSicura = false;
                            break;
                        }
                    }
                    else
                    {
                        // Deve essere decrescente
                        if (cifre[i] <= cifre[i + 1])
                        {
                            èStradaSicura = false;
                            break;
                        }
                    }
                }
                else // posizioni dispari
                {
                    if (iniziaCrescente)
                    {
                        // Deve essere decrescente
                        if (cifre[i] <= cifre[i + 1])
                        {
                            èStradaSicura = false;
                            break;
                        }
                    }
                    else
                    {
                        // Deve essere crescente
                        if (cifre[i] >= cifre[i + 1])
                        {
                            èStradaSicura = false;
                            break;
                        }
                    }
                }
            }

            //risultato
            if (èStradaSicura)
            {
                Console.WriteLine("Il numero è una strada sicura!");
            }
            else
            {
                Console.WriteLine("Il numero NON è una strada sicura!");
            }
        }
    }
}