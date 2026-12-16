namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Estruturais.AulaAdapterPattens
{
    public static class AulaAdapterPattern
    {
        public static void executar()
        {
            var xmlMessage = new XmlMessage();

            IJsonMessage adapterMessage = new XmlToJsonAdapter(xmlMessage);


            var xml = xmlMessage.Xml;
            var json = adapterMessage.Json;

            Console.WriteLine($"[XML]");
            Console.WriteLine(xml);

            Console.WriteLine($"[Json]");
            Console.WriteLine(json);
        }
    }
}
