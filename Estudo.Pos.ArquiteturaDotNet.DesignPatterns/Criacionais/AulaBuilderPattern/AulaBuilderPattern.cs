namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Criacionais.AulaBuilderPattern
{
    static class AulaBuilderPattern
    {
        public static void executar()
        {

            var sanduicheBuilder = new SanduicheBuilder();
            var sanduiche = sanduicheBuilder.SetPao("forma")
                                            .SetCarne("frango")
                                            .SetQueijo("suiço").Build();

            sanduiche.mostrarInfoPedido();

        }
    }
}
