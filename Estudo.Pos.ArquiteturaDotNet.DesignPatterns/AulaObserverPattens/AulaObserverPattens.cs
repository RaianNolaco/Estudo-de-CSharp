using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.AulaObserverPattens
{
    public static class AulaObserverPattens
    {
        public static void executar()
        {
            var estacao = new EstacaoMeteorologica();
            var displayC = new DisplayCelsiusObservable();
            var displayF =  new DisplayFarenheitObservable();

            estacao.AddObservable(displayC);
            estacao.AddObservable(displayF);

            do
            {
                var temperatura = new Random().Next(18, 40);

                Console.WriteLine("Atualizando a temperatura....");
                estacao.Temperatura = temperatura;
                Console.WriteLine();

                Thread.Sleep(2000);
            }while (true);
        }
    }
}
