using System;

class Program
{
    static void Main(string[] args)
    {
        int positivos = 0;
        int negativos = 0;
        int ceros = 0;

        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"Ingrese el número {i}: ");
            int numero;

            while (!int.TryParse(Console.ReadLine(), out numero))
            {
                Console.Write("Entrada inválida. Ingrese un número: ");
            }

            if (numero > 0)
            {
                positivos++;
            }
            else if (numero < 0)
            {
                negativos++;
            }
            else
            {
                ceros++;
            }
        }

        Console.WriteLine("\nResultados:");
        Console.WriteLine($"Positivos: {positivos}");
        Console.WriteLine($"Negativos: {negativos}");
        Console.WriteLine($"Ceros: {ceros}");
    }
}