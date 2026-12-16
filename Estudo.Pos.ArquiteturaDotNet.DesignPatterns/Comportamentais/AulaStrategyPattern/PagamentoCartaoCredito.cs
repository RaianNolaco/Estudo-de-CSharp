using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Comportamentais.AulaStrategyPattern
{
    internal class PagamentoCartaoCredito : IPagamentoStrategy
    {
        public void pagar(double valor)
        {
            var acrecimo = valor * .10;
            var total =  valor + acrecimo;

            Console.WriteLine($"Pagamento de R${total} realizado com cartão de credito realizado!");
            Console.WriteLine($"Taxas do cartão de credito R${acrecimo}");
        }
    }
}
