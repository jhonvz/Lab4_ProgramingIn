using System;

namespace Lab4_1137521
{
    class Program
    {
        static void Main(string[] args)
        {
            double semana, dia, hora, minuto, segundo;

            Console.WriteLine("ingrese la cantidad de segundos a convertir");
            segundo = Convert.ToDouble(Console.ReadLine());
            minuto = segundo / 60;
            hora = segundo / 3600;
            dia = segundo / 86400;
            semana = segundo / 604800;

            Console.WriteLine("su equivalente en semanas es de : " + semana);
            Console.WriteLine("su equivalente en dias es de : " + dia);
            Console.WriteLine("su equivalente en horas es de : " + hora);
            Console.WriteLine("su equivalente en minutos es de : " + minuto);
            Console.WriteLine("su equivalente en segundos es de : " + segundo);
            Console.ReadKey();

        }
    }
}
