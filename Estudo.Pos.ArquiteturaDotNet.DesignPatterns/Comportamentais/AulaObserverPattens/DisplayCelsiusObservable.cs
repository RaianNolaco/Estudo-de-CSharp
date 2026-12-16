using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Comportamentais.AulaObserverPattens
{
    internal class DisplayCelsiusObservable : IObservable<double>
    {
        public void Update(double valor)
        {
            Console.WriteLine($"Temperatura em Celsius: {valor} C"); ;
        }
    }
}
