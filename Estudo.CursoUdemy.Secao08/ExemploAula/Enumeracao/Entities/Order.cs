using Estudo.CursoUdemy.Secao9.ExemploAula.Enumeracao.Entities.Enums;

namespace Estudo.CursoUdemy.Secao9.ExemploAula.Enumeracao.Entities
{
    internal class Order
    {
        public int Id { get; set; }
        public DateTime Moment { get; set; }
        // O tipo da propriedade expressa quais estados representam o ciclo do pedido.
        public OrderStatus Status { get; set; }

        public override string ToString()
        {
            return Id + ", " + Moment + ", " + Status;
        }
    }
}
