using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Comportamentais.AulaCommandPattern
{
    internal class LuzDesligarCommand : ICommand
    {
        public Luz Luz { get; private set; }

        public LuzDesligarCommand(Luz luz)
        {
            Luz = luz;
        }

        public void Executar() => Luz.desligar();
        public void Desfazer() => Luz.ligar();

    }
}
