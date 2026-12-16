using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Comportamentais.AulaStrategyPattern
{
    internal interface IPagamentoStrategy
    {
        void pagar(double valor);
    }
}
