using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.Secao6.ExemplosAula.ExemploBoxingUnboxing
{
    class ExecBoxingUnboxing
    {
        public static void Executar()
        {
            int x = 10;
            Console.WriteLine(x);

            //boxing 
            // Boxing coloca uma cópia do inteiro em um objeto.
            object obj = x;
            Console.WriteLine(obj);

            //Unboxing
            // Unboxing recupera o valor usando o tipo original que foi encapsulado.
            int y = (int)obj;
            Console.WriteLine(y);
        }

    }
}
