using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConvertidorKilometroMilla.Clases;

namespace ConvertidorKilometroMilla
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("----------------------------------------------------------------------");
                Console.WriteLine("\t\t\tConvertidor Distancias");
                Console.WriteLine("----------------------------------------------------------------------");
                Console.WriteLine("\n----------------------------------------------------------------------");
                Console.WriteLine("\t\t\t\tMenú");
                Console.WriteLine("----------------------------------------------------------------------");
                Console.WriteLine("\t\t1.- Convertir de Kilometro a Milla");
                Console.WriteLine("\t\t2.- Convertir de Milla a Kilometro");
                Console.WriteLine("\t\t3.- Salir");

                int op = 0;

                Console.WriteLine("\nElija una opción");
                op = Convert.ToInt16(Console.ReadLine());

                switch (op)
                {

                    case 1:

                        Kilometros km = new Kilometros();
                        km.ConvertirKilometrosAMillas();

                        Console.WriteLine("\nPresione una tecla para continuar...");

                        Console.ReadKey();
                        Console.Clear();
                        break;

                    case 2:

                        Millas milla = new Millas();
                        milla.ConvertirMillasAKilometros();

                        Console.WriteLine("\nPresione una tecla para continuar...");

                        Console.ReadKey();
                        Console.Clear();

                        break;

                    case 3:

                        Environment.Exit(0);
                        break;

                }
            }
        }
    }
}
