using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double precio, descuento = 0, precioFinal;
            int codigo;

            Console.Write("Ingrese el precio del producto: ");
            precio = Convert.ToDouble(Console.ReadLine());

            Console.Write("Ingrese el codigo de descuento (1=Estudiante, 2=Empleado, 3=Cliente frecuente): ");
            codigo = Convert.ToInt32(Console.ReadLine());

            if (codigo == 1)
                descuento = 0.10;
            else if (codigo == 2)
                descuento = 0.15;
            else if (codigo == 3)
                descuento = 0.20;
            else
                Console.WriteLine("Codigo inválido. No se aplicara descuento.");
            if (precio > 500)
                descuento += 0.05;

            precioFinal = precio - (precio * descuento);

            Console.WriteLine($"El precio final es: {precioFinal:F2}");
        }
    }
}
