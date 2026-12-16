using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Comportamentais.AulaCommandPattern
{
    public class Luz
    {
        public void ligar() => Console.WriteLine("Luz ligada!");
        public void desligar() => Console.WriteLine("Luz desligada!");
    }
}
