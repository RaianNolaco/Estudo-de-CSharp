namespace Estudo.CursoUdemy.Secao9.ExerciciosPropostos.ExercicioProposto.Entities
{
    // O produto representa o cadastro do artigo referenciado por um item de pedido.
    public class Product
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public Product(){}
        public Product(string name, double price)
        {
            Name = name;
            Price = price;
        }
    }
}