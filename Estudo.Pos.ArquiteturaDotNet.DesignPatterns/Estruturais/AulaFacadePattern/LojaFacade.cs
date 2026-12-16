using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Estruturais.AulaFacadePattern
{
    internal class LojaFacade
    {
        private readonly ProcessadorDePedidos _processadorDePedidos;
        private readonly SistemaDePagamentos _sistemaDePagamentos;
        private readonly SistemaDeEnvio _sistemaDeEnvio;

        public LojaFacade()
        {
            _processadorDePedidos = new ProcessadorDePedidos();
            _sistemaDePagamentos = new SistemaDePagamentos();
            _sistemaDeEnvio = new SistemaDeEnvio();
        }

        public void fazerPedido(string item, decimal valor)
        {
            _processadorDePedidos.CriarPedido(item);
            _sistemaDePagamentos.ProcessarPagamento(valor);
            _sistemaDeEnvio.EnviarPedido(item);

            Console.WriteLine("Pedido realizado com sucesso");
        }
    }
}
