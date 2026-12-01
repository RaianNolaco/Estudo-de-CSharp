namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.AulaDecoratorPattern
{
    internal class CafeAddAcucar : CafeDecorator
    {
        public CafeAddAcucar(ICafe cafe) : base(cafe) {}

        public override string Descricao => $"{base.Descricao} + Açucar";

        public override double Custo => base.Custo + 1;
    }
}
