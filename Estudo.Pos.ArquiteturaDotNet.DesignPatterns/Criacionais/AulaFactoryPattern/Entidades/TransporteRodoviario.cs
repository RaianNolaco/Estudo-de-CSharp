using Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Criacionais.AulaFactoryPattern.Entidades.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Criacionais.AulaFactoryPattern.Entidades
{
    public class TransporteRodoviario : ITransporte
    {
        public void Entregar()
        {
            Console.WriteLine("Entregando via rodovias");
        }
    }
}
