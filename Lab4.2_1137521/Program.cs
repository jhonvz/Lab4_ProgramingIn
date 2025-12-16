using System;

namespace Lab4._2_1137521
{
    class Program
    {
        static void Main(string[] args)
        {
            double yarda, pie, centimetro, metro, pulgada;

            Console.WriteLine("ingrese la cantidad en pies a convertir");
            pie = Convert.ToDouble(Console.ReadLine());
            yarda = pie /3;
            centimetro = pie * 30.48 ;
            metro = pie * 0.3048;
            pulgada = pie / 12;

            Console.WriteLine("su equivalente en yardas es de : " + yarda);
            Console.WriteLine("su equivalente en centimetros es de : " + centimetro );
            Console.WriteLine("su equivalente en metros es de : " + metro );
            Console.WriteLine("su equivalente en pulgadas es de : " + pulgada );
            Console.WriteLine("su equivalente en pies es de : " + pie );
            Console.ReadKey();
        }
    }
}
