using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Estruturais.AulaDecoratorPattern
{
    public class CafeSimples : ICafe
    {
        public string Descricao => "Café simples";

        public double Custo => 5.00;
    }
}
