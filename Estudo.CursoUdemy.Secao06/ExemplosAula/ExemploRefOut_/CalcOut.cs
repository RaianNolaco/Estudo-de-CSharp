using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.Secao6.ExemplosAula.ExemploRefOut_
{
    class CalcOut
    {
        // O método atribui a variável de saída antes de retornar.
        public static void Triple(int entrada, out int saida)
        {
            saida = entrada * 3;
        }
    }
}
