using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.AulaDecoratorPattern
{
    public interface ICafe
    {
        string Descricao { get; }
        double Custo { get; }
    }
}
