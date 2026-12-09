using System.Globalization;

namespace Estudo.CursoUdemy.POO_2.AulasExemplos.ExemploProduto.Classe
{
    class Produto
    {
        private string _nome;
        // As propriedades têm leitura pública e só podem ser atribuídas dentro de Produto.
        public double Preco { get; private set; }
        public int Quantidade { get; private set; }

        
        public Produto(string nome, double preco, int quantidade)
        {
            // O construtor inicializa o campo diretamente. A validação abaixo vale para atribuições a Nome.
            _nome = nome;
            Preco = preco;
            Quantidade = quantidade;
        }

        public string Nome
        {
            get { return _nome;  }
            set
            {
                // O setter preserva o nome anterior se o novo valor for nulo ou tiver menos de dois caracteres.
                if (value != null && value.Length > 1)
                {
                    _nome = value;
                }
            }
        }

        public double ValorTotalEmEstoque()
        {
            return Preco * Quantidade;
        }

        // As operações de estoque atualizam Quantidade dentro da própria classe.
        public void AdicionarProduto(int quantidade)
        {
            Quantidade += quantidade;
        }

        public void RemoverProduto(int quantidade)
        {
            Quantidade -= quantidade;
        }       
        public override string ToString()
        {
            return _nome
                + ", $"
                + Preco.ToString("F2", CultureInfo.InvariantCulture) + ", "
                + Quantidade + " unidades, Total:  $"
                + ValorTotalEmEstoque().ToString("F2", CultureInfo.InvariantCulture);

        }
    }
}
