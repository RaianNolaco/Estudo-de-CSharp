using System.Globalization;

namespace Estudo.CursoUdemy.POO_1.AulasExemplos.ExemploProduto.Classe
{
    class Produto
    {
        public string Nome;
        public double Preco;
        public int Quantidade;

        // O valor do estoque é o preço unitário multiplicado pela quantidade atual.
        public double ValorTotalEmEstoque(){
            return Preco * Quantidade;
        }

        // Define a representação do produto usada ao exibi-lo no console.
        public override string ToString()
        {
            return Nome
                + ", $"
                + Preco.ToString("F2", CultureInfo.InvariantCulture) + ", "
                + Quantidade + " unidades, Total:  $"
                + ValorTotalEmEstoque().ToString("F2", CultureInfo.InvariantCulture);
             
        }

        // Os métodos de entrada e saída alteram a quantidade desta instância.
        public void AdicionarProduto(int quantidade)
        {
            Quantidade += quantidade;
        }

        public void RemoverProduto(int quantidade)
        {
            Quantidade -= quantidade;
        }
    }
}
