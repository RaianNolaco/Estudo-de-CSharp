using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.Secao6.ExemplosAula.ExemploForeach
{
    class ExecForeach
    {
        public static void Executar()
        {
            string[] vect = new string[] { "Viper", "Chamber", "Raze" };

            // O foreach entrega um elemento por vez, na ordem em que aparece no vetor.
            foreach (string i in vect)
            {
                Console.WriteLine(i);
            }
        }
    }
}
