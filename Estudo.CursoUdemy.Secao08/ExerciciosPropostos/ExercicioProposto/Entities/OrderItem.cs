namespace Estudo.CursoUdemy.Secao9.ExerciciosPropostos.ExercicioProposto.Entities
{
    public class OrderItem
    {
        public int Quantity { get; set; }
        public double Price { get; set; }
        public Product Product { get; set; }

        public OrderItem() { }

        public OrderItem(int quantity, Product product)
        {
            Quantity = quantity;
            Product = product;
            // O item copia o preço do produto no momento de sua criação.
            Price = Product.Price;
        }


        public double subTotal()
        {
            // O subtotal multiplica a quantidade pelo preço unitário guardado no item.
            return Quantity * Price;
        }

    }
}