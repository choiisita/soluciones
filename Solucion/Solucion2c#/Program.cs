using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solucion2c_
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("Ingrese una nota (0-20): ");
            int nota = Convert.ToInt32(Console.ReadLine());

            if (nota < 0 || nota > 20)
            {
                Console.WriteLine("Error: Nota fuera de rango");
            }
            else
            {
                
                if (nota <= 10)
                    Console.WriteLine("Desaprobado");
                else if (nota <= 13)
                    Console.WriteLine("Regular");
                else if (nota <= 17)
                    Console.WriteLine("Bueno");
                else
                    Console.WriteLine("Excelente");

                
                if (nota >= 14 && nota % 2 == 0)
                    Console.WriteLine("Buen desempeño con nota par");

                if (nota % 2 != 0 || nota < 11)
                    Console.WriteLine("Necesita reforzar");

                double x = nota / 2.0;               
                double raiz = (x + (nota / x)) / 2.0;  

               
                int cubo = nota * nota * nota;

                Console.WriteLine($"Raiz cuadrada aprox.: {raiz:F1}");
                Console.WriteLine($"Cubo: {cubo}");
            }
        }
    }
}