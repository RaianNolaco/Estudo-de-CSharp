using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Estruturais.AulaFacadePattern
{
    internal class SistemaDePagamentos
    {
        public void ProcessarPagamento(decimal valor)
        {
            Console.WriteLine($"Pagamento de valor: R${valor} processado com sucesso");
        }
    }
}
