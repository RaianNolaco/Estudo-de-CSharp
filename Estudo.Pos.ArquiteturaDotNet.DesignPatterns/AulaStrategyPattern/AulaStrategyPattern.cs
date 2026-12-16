using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.AulaStrategyPattern
{
    public static class AulaStrategyPattern
    {
        public static void executar()
        {
            var sacola =  new SacolaDeCompras();

            sacola.Pagamento = new PagamentoCheque();
            sacola.RealizarPagamento(1500);
            Console.WriteLine();

            sacola.Pagamento = new PagamentoCartaoCredito();
            sacola.RealizarPagamento(1500);
            Console.WriteLine();

            sacola.Pagamento = new PagamentoPix();
            sacola.RealizarPagamento(1500);
            Console.WriteLine();

        }
    }
}
