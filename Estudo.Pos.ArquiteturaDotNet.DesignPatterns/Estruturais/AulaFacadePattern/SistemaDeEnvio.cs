using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Estruturais.AulaFacadePattern
{
    internal class SistemaDeEnvio
    {
        public void EnviarPedido(string item) {
            Console.WriteLine($"Pedido do item: {item} enviado com sucesso");
        }
    }
}
