using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.Secao6.ExemplosAula.ExemploNullable_
{
    class ExecNullble_
    {
        public static void Executar()
        {
            //double n1 = null;
            // Nullable<double> e double? representam um número que também pode ser null.
            Nullable<double> n1 = null;

            double? n2 = 10.30;

            // GetValueOrDefault devolve zero para double? sem valor. HasValue indica se há valor.
            Console.WriteLine(n1.GetValueOrDefault());
            Console.WriteLine(n2.GetValueOrDefault());

            Console.WriteLine(n1.HasValue);
            Console.WriteLine(n2.HasValue);


            if (!n1.HasValue)
                Console.WriteLine("N1 é Nulo");

            if (!n2.HasValue)
                Console.WriteLine("N2 é Nulo");


            // Console.WriteLine(n1.Value);
            // Console.WriteLine(n2.Value);

            double? x = null;
            double? y = 10;

            // O operador ?? usa o valor da direita quando o da esquerda é nulo.
            double a = x ?? 5;
            double b = y ?? 30;

            Console.WriteLine(a);
            Console.WriteLine(b);


            string nome = null;
            string nomeExiste = nome ?? "Nome não existente";

            Console.WriteLine(nome);
            Console.WriteLine(nomeExiste);

        }
    }
}
