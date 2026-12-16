using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Comportamentais.AulaCommandPattern
{
    public static class AulaCommandPattern
    {
        public static void executar()
        {
            var luz = new Luz();
            var commandLigar = new LuzLigarCommand(luz);
            var commandDesligar = new LuzDesligarCommand(luz);

            var controle = new ControleRemoto();

            controle.Command = commandLigar;
            controle.PressionarBotao();


            controle.Command = commandDesligar;
            controle.PressionarBotao();

            controle.DesfazerPressionar();
        }
    }
}
