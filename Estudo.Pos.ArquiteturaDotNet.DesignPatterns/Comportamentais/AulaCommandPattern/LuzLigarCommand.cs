using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Comportamentais.AulaCommandPattern
{
    internal class LuzLigarCommand : ICommand
    {
        
        public Luz Luz { get; private set; }

        public LuzLigarCommand(Luz luz)
        {
            Luz = luz;
        }

        public void Executar() => Luz.ligar();

        public void Desfazer() => Luz.desligar();

    }
}
