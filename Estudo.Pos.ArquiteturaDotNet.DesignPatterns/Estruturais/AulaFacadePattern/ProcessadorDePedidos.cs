using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Estruturais.AulaFacadePattern
{
    internal class ProcessadorDePedidos
    {
        public void CriarPedido(string item)
        {
            Console.WriteLine($"Pedido para o item: {item} criado");
        }
    }
}
