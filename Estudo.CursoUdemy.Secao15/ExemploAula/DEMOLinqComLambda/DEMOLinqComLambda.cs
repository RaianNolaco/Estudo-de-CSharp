using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.Secao15.ExemploAula.DEMOLinqComLambda
{
    public static class DEMOLinqComLambda
    {
        public static void executar()
        {
            Category c1 = new Category() { Id = 1, Name = "Tools", Tier = 2 };
            Category c2 = new Category() { Id = 2, Name = "Computers", Tier = 1 };
            Category c3 = new Category() { Id = 2, Name = "Eletronics", Tier = 1 };

            List<ProductDemo> products = new List<ProductDemo>()
            {
                new ProductDemo() { ID = 1, Name = "Computer", Price = 1100.0, Category = c2 },
                new ProductDemo() { ID = 2, Name = "Hammer", Price = 90.0, Category = c1 },
                new ProductDemo() { ID = 3, Name = "TV", Price = 1700.0, Category = c3 },
                new ProductDemo() { ID = 4, Name = "Notebook", Price = 1300.0, Category = c2 },
                new ProductDemo() { ID = 5, Name = "Saw", Price = 80.0, Category = c1 },
                new ProductDemo() { ID = 6, Name = "Tablet", Price = 700.0, Category = c2 },
                new ProductDemo() { ID = 7, Name = "Camera", Price = 700.0, Category = c3 },
                new ProductDemo() { ID = 8, Name = "Printer", Price = 350.0, Category = c3 },
                new ProductDemo() { ID = 9, Name = "MacBook", Price = 1800.0, Category = c2 },
                new ProductDemo() { ID = 10, Name = "Sound Bar", Price = 700.0, Category = c3 },
                new ProductDemo() { ID = 11, Name = "Level", Price = 70.0, Category = c1 }
            };

            print("todos produtos", products);

            // As duas formas ilustram filtros. r1 verifica Tier, enquanto s1, exibida abaixo, verifica Id.
            var r1 = products.Where( x => x.Category.Tier.Equals(1) && x.Price < 900);

            var s1 = from produto in products
                     where produto.Category.Id == 1 && produto.Price < 900
                     select produto;

            print("Prudotos tier 1 por menos de 900", s1);

            // Where seleciona produtos da categoria Tools e Select devolve apenas seus nomes.
            var r2 = products.Where(x => x.Category.Name.Equals("Tools"))
                             .Select(x => x.Name);

            var s2 = from p in products
                     where p.Category.Name.Equals("Tools")
                     select p.Name;

            print("Nome das ferramentas com C", s2);

            // A projeção cria objetos anônimos com nome, preço e nome da categoria.
            var r3 = products.Where(x => x.Name[0] == 'C')
                             .Select(x => new { x.Name, x.Price, CategoryName = x.Category.Name });

            var s3 = from p in products
                     where p.Name[0] == 'C'
                     select new {p.Name, p.Price, CategoryName = p.Category.Name};

            print("Nome iniciados com C", s3);

            // ThenBy desempata pelo nome quando o preço é igual na versão encadeada.
            var r4 = products.Where(x => x.Category.Tier ==1)
                             .OrderBy(x => x.Price).ThenBy(n => n.Name);

            // A versão abaixo tem duas ordenações independentes. A prioridade do último orderby é o preço.
            var s4 = from p in products
                     where p.Category.Tier.Equals(1)
                     orderby p.Name
                     orderby p.Price
                     select p;

            print("Produtos tier 1 por preço", s4);

            // Skip ignora os dois primeiros resultados e Take limita a saída aos próximos quatro.
            var r5 = r4.Skip(2)
                       .Take(4);

            var s5 = (from p in s4
                      select p).Skip(2).Take(4);

            print("Pulando 2 e pegando 4", s5);


            // First exige ao menos um resultado. FirstOrDefault devolve null para um produto ausente.
            var r6 = products.First();
          
            Console.WriteLine("Primeiro produto:  " + r6);

            //var r7 = products.Where(p => p.Price > 3000).First();
            //Console.WriteLine("Primeiro produto:  " + r7);

            var r7 = products.Where(p => p.Price > 3000).FirstOrDefault();
            Console.WriteLine("firtOrDefault produto:  " + r7);


            // SingleOrDefault aceita zero ou um resultado e lança exceção se houver mais de um.
            var r8 = products.Where(p => p.ID == 3).SingleOrDefault();
            Console.WriteLine("SingleOrDefault produto:  " + r8);

            var r9 = products.Where(p => p.ID == 30).SingleOrDefault();
            Console.WriteLine("SingleOrDefault produto:  " + r9);

            // As operações de agregação resumem uma sequência em valores como máximo, mínimo ou média.
            var r10 = products.Max(x => x.Price);
            Console.WriteLine("Max: " + r10);

            //var r101 = products.Max();
            //Console.WriteLine("Max sozinho:  " + r101);

            var r11 = products.Min(x => x.Price);
            Console.WriteLine("Min: " + r11);

            var r12 = products.Where(x => x.Category.Id == 1)
                              .Sum(x => x.Price);
            Console.WriteLine("Soma dos preços da categoria 1: " + r12);

            var r13 = products.Where(x => x.Category.Id == 1)
                              .Average(x => x.Price);
            Console.WriteLine("media dos preços da categoria 1: " + r13);

            // DefaultIfEmpty fornece zero para calcular a média quando o filtro não encontra produtos.
            var r14 = products.Where(x => x.Category.Id == 5)
                              .Select(x => x.Price)
                              .DefaultIfEmpty(0)
                              .Average();
            Console.WriteLine("media dos preços da categoria 5: " + r14);

            // Aggregate começa em zero e acumula cada preço na soma.
            var r15 = products.Where(x => x.Category.Id == 1)
                              .Select(x => x.Price)
                              .Aggregate(0.0, (x,y) => x + y);
            Console.WriteLine("soma por Agragação dos preços da categoria 1: " + r15);

            // Cada agrupamento tem a categoria como chave e contém seus produtos.
            var r16 = products.GroupBy(p => p.Category);

            var s16 = from p in products
                      group p by p.Category;

            foreach (IGrouping<Category, ProductDemo> group in s16)
            {
                Console.WriteLine("\nCategoria: " + group.Key.Name);
                //group.ToList().ForEach(Console.WriteLine);

                foreach (ProductDemo item in group)
                {
                    Console.WriteLine(item);
                }
                Console.WriteLine();
            }

        }

        // Percorrer IEnumerable executa as consultas adiadas que forem passadas a este método.
        public static void print<T>(string message, IEnumerable<T> collection)
        {
            Console.WriteLine(message);
            foreach (T obj in collection){ Console.WriteLine(obj); }
            Console.WriteLine();
        }
    }
}
