using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConvertidorKilometroMilla.Clases
{
    public class Kilometros
    {
        public double valorKilometros { get; set; } 
        public double resultadoMillas { get; set; }

        public void ConvertirKilometrosAMillas()
        {
            Console.WriteLine("\nIngrese el valor en kilómetros que desea convertir a millas:");
            valorKilometros = Convert.ToDouble(Console.ReadLine());

            if(valorKilometros < 0 || valorKilometros == 0)
            {
                Console.WriteLine("Por favor, ingrese un valor válido.");
                return;
            }
            else 
            { 
                resultadoMillas = valorKilometros * 0.621371;
                Console.WriteLine($"\nEl resultado de {valorKilometros} kilómetros es {resultadoMillas} millas.");
            }
        }
    }
}
