using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.Secao13.ExemploAula.HashSetSortedSet
{
    public static class HashSetSortedSet
    {
        public static void executar()
        {
            // HashSet guarda elementos únicos. Adicionar um valor repetido mantém uma única entrada.
            HashSet<string> set = new HashSet<string>();
            set.Add("TV");
            set.Add("Notebook");
            set.Add("Tablet");
            set.Add("Celular");
            set.Add("Notebook");
            set.Add("Tablet");
            Console.WriteLine(set.Contains("Notebook"));
            foreach (String p in set)
            {
                Console.WriteLine(p);
            }


            // SortedSet também evita duplicatas e percorre os valores em ordem.
            SortedSet<int> a = new SortedSet<int>() { 0, 2, 4, 5, 6, 8, 10 };
            SortedSet<int> b = new SortedSet<int>() { 5, 6, 7, 8, 9, 10 };
            //union
            SortedSet<int> c = new SortedSet<int>(a);
            // A união acrescenta à cópia os elementos de b.
            c.UnionWith(b);
            printCollection(c);
            //intersection
            SortedSet<int> d = new SortedSet<int>(a);
            // A interseção mantém na cópia apenas os elementos em comum com b.
            d.IntersectWith(b);
            printCollection(d);
            //difference
            SortedSet<int> e = new SortedSet<int>(a);
            // A diferença remove da cópia os valores encontrados em b.
            e.ExceptWith(b);
            printCollection(e);

            Console.WriteLine("=====");

            List<int> eita = new List<int> { 1, 2,4,3 };
            List<int> alo = new List<int> { 3,4,1};
            // List<int> ain = new List<int>(eita);

            var hm = eita.Intersect(alo);
            printCollection(hm);

            // All confirma se cada elemento da segunda lista também existe na primeira.
            bool possuiTodos = alo.All(x => eita.Contains(x));
            Console.WriteLine(possuiTodos);          
            
        }

        

        static void printCollection<T>(IEnumerable<T> collection)
        {
            foreach (T obj in collection)
            {
                Console.Write(obj + " ");
            }
            Console.WriteLine();
        }
    }
}
