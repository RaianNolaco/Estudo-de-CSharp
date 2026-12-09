namespace Estudo.CursoUdemy.Secao9.ExerciciosPropostos.ExercicioProposto.Entities
{
    // O exercício define os estados usados na leitura dos dados do pedido.
    public enum OrderStatus : int
    {
        PENDING_PAYMENT = 0,
        PROCESSING = 1,
        SHIPPED = 2,
        DELIVERED = 3,

    }
}