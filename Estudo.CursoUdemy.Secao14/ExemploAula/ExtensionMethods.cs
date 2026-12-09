using Estudo.CursoUdemy.Secao13.Extantisons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.Secao14.ExemploAula
{
    // O namespace da seção 13 disponibiliza os métodos de extensão usados nesta classe.
    public static class ExtensionMethods
    {
        public static void executar()
        {
            DateTime dt = new DateTime(2025, 11, 11, 2, 30, 40);
            // ElapsedTime recebe dt como primeiro argumento e formata a duração até o momento atual.
            Console.WriteLine(dt.ElapsedTime());


            string si = "Good morging dear students!";
            // Cut mantém os primeiros dez caracteres deste texto e acrescenta reticências.
            Console.WriteLine(si.Cut(10));

        }
    }
}
