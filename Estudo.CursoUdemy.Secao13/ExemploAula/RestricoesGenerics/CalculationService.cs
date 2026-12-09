using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.Secao13.ExemploAula.RestricoesGenerics
{
    public class CalculationService
    {
       // where T : IComparable garante que os itens permitem comparação via CompareTo.
       public T Max<T>(List<T> list) where T : IComparable
       {
            if (list.Count == 0)
                throw new ArgumentException("The list can not be empty");

            T max = list[0];
            for (int i = 1; i < list.Count; i++){
                // Um resultado positivo indica que o elemento atual é maior que o máximo guardado.
                if (list[i].CompareTo(max) > 0)
                {
                    max = list[i];
                }
            } 
            return max;
       }
    }
}
