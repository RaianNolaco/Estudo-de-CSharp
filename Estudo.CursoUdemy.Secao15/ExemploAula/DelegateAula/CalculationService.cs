using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.Secao15.ExemploAula.DelegateAula
{
    public class CalculationService
    {
        // Max e Sum retornam double. As versões Show escrevem o resultado e retornam void.
        public static double Max(double x, double y)
        {
            return (x > y) ? x : y;
        }
        public static double Sum(double x, double y)
        {
            return x + y;
        }
        public static double Square(double x)
        {
            return x * x;
        }

        public double Min(double x, double y)
        {
            return (x < y) ? x : y;
        }
        public static void ShowMax(double x, double y)
        {
            Console.WriteLine((x > y) ? x : y);
        }
        public static void ShowSum(double x, double y)
        {
            Console.WriteLine(x + y);
        }
        public static void ShowSquare(double x)
        {
            Console.WriteLine(x * x);
        }

        public static void ShowMin(double x, double y)
        {
            Console.WriteLine((x < y) ? x : y);
        }
    }
}
