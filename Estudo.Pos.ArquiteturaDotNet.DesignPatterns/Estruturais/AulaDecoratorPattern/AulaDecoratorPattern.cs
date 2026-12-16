using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Estruturais.AulaDecoratorPattern
{
    static class AulaDecoratorPattern
    {
        public static void executar()
        {
            ICafe cafe = new CafeSimples();
            Console.WriteLine($"Descrição: {cafe.Descricao} | Preço: {cafe.Custo}");

            cafe = new CafeAddLeite(cafe);
            Console.WriteLine($"Descrição: {cafe.Descricao} | Preço: {cafe.Custo}");

            cafe = new CafeAddAcucar(cafe);
            Console.WriteLine($"Descrição: {cafe.Descricao} | Preço: {cafe.Custo}");
        }
    }
}
