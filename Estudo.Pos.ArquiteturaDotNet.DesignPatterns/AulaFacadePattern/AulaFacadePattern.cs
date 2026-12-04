using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.AulaFacadePattern
{
    public static class AulaFacadePattern
    {
        public static void executar()
        {
            var loja = new LojaFacade();

            loja.fazerPedido("Laptop", 2500.50m);
            Console.WriteLine("\n======================\n");
            loja.fazerPedido("Smartphone", 1000.30m);
            Console.WriteLine("\n======================\n");
            loja.fazerPedido("jogo de Mesa com 4 cadeiras", 500m);
        }
    }
}
