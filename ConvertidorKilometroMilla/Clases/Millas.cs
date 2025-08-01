using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConvertidorKilometroMilla.Clases
{
    public class Millas
    {
        public double valorMillas { get; set; }
        public double resultadoKilometros { get; set; }
        public void ConvertirMillasAKilometros()
        {
            Console.WriteLine("\nIngrese el valor en millas que desea convertir a kilómetros:");
            valorMillas = Convert.ToDouble(Console.ReadLine());

            if (valorMillas < 0 || valorMillas == 0) 
            {
                Console.WriteLine("Por favor, ingrese un valor válido.");
                return;
            }
            else 
            { 
                resultadoKilometros = valorMillas / 0.621371;
                Console.WriteLine($"El resultado de {valorMillas} millas es {resultadoKilometros} kilómetros.");
            }
        }
    }
}
