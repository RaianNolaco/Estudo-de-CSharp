namespace Estudo.CursoUdemy.Secao9.ExemploAula.Enumeracao.Entities.Enums
{
    // O enum dá nomes aos estados possíveis do pedido e usa int como tipo subjacente.
    public enum OrderStatus : int
    {
        PendingPayment =0,
        Processing = 1,
        Shipped = 2,
        Delivered = 3
    }
}
