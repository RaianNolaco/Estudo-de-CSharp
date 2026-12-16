using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Comportamentais.AulaCommandPattern
{
    internal class ControleRemoto
    {
        public ICommand? Command { get; set; }

        public void PressionarBotao() => Command?.Executar();

        public void DesfazerPressionar() => Command?.Desfazer();
    }
}
