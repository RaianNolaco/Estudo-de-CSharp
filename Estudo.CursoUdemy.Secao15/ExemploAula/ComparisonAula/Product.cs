using System.Globalization;

namespace Estudo.CursoUdemy.Secao15.ExemploAula.ComparisonAula
{
    public class Product
    {
        // Nome e preço oferecem dois critérios de ordenação para a mesma classe.
        public string Name { get; set; }
        public double Price { get; set; }

        public Product(string name, double price)
        {
            Name = name;
            Price = price;
        }

        public override string ToString()
        {
            return Name + ",  " + Price.ToString("F2",CultureInfo.InvariantCulture);
        }
    }
}
