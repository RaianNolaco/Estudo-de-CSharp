using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.Secao7.ExemploAula.ExemploVar
{
    public class ExecVar
    {
        public static void Executar()
        {
            var x = 20;
            // O compilador infere double a partir do valor 3.2 e mantém esse tipo para y.
            var y = 3.2;
            var z = "Bom dia";

            Console.WriteLine(x);
            Console.WriteLine(y);
            Console.WriteLine(z);
        }
    }
}
