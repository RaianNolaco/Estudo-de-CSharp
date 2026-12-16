namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Estruturais.AulaDecoratorPattern
{
    internal class CafeAddLeite : CafeDecorator
    {
        public CafeAddLeite(ICafe cafe) : base(cafe) {}

        public override string Descricao => $"{base.Descricao} + Leite";

        public override double Custo => base.Custo + 2.50;
    }
}
