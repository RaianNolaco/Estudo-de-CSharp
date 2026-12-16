using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Comportamentais.AulaStrategyPattern
{
    internal class PagamentoPix : IPagamentoStrategy
    {
        public void pagar(double valor)
        {
            var desconto = valor * .10;
            var total = valor - desconto;

            Console.WriteLine($"Pagamento de R${total} realizado por pix realizado!");
            Console.WriteLine($"Desconto de 10% por pgto a vista R${desconto}");

        }
    }
}
