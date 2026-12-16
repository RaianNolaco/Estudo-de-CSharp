using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Comportamentais.AulaStrategyPattern
{
    internal class SacolaDeCompras
    {
        public IPagamentoStrategy? Pagamento { get; set; }

        //public SacolaDeCompras(IPagamentoStrategy? pagamento)
        //{
        //    Pagamento = pagamento;
        //}

        public void RealizarPagamento(double valor)
        {
            if (Pagamento == null)
            {
                Console.WriteLine("Metodo de pagamento não informado");
                return;
            }

            Pagamento.pagar(valor);
        }
    }
}
