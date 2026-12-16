using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Estruturais.AulaDecoratorPattern
{
    public class CafeDecorator : ICafe
    {
        protected ICafe _cafe;

        public CafeDecorator(ICafe cafe)
        {
            _cafe = cafe;
        }

        public virtual string Descricao => _cafe.Descricao;

        public virtual double Custo => _cafe.Custo;
    }
}
