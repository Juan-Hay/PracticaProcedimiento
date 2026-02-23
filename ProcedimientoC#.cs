using System;

namespace Proce
{
    class Program
    {
        static void VerificarParidad(int numero)
        {
            if (numero % 2 == 0)
            {
                Console.WriteLine($"El número {numero} es Par");
            }
            else
            {
                Console.WriteLine($"El número {numero} es Impar");
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Ingresa un número entero");
            string entrada = Console.ReadLine();

            if (int.TryParse(entrada, out int nume))
            {
                VerificarParidad(nume);
            }
        }
    }
}