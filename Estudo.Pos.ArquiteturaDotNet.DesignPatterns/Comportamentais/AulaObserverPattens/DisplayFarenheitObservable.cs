using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Comportamentais.AulaObserverPattens
{
    internal class DisplayFarenheitObservable : IObservable<double>
    {
        public void Update(double valor)
        {
            var fareinheit = valor * 9 / 5 + 32;
            Console.WriteLine($"Temperatura em fareinheit: {fareinheit} F");
        }
    }
}
