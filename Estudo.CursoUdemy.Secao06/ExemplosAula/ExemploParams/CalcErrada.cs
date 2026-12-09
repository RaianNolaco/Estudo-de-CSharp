using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.Secao6.ExemplosAula.ExemploParms
{
    class CalcErrada
    {
        // Cada sobrecarga atende a uma quantidade fixa de argumentos.
        public static double Soma(double n1, double n2)
        {
            return n1 + n2;
        }

        public static double Soma(double n1, double n2, double n3)
        {
            return n1 + n2 + n3;
        }

        public static double Soma(double n1, double n2, double n3, double n4)
        {
            return n1 + n2 + n3 + n4;
        }
    }
}
