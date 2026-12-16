using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Comportamentais.AulaStrategyPattern
{
    internal class PagamentoCheque : IPagamentoStrategy
    {
        public void pagar(double valor)
        {
            Console.WriteLine($"Pagamento de R${valor} realizado com cheque realizado!");
        }
    }
}
