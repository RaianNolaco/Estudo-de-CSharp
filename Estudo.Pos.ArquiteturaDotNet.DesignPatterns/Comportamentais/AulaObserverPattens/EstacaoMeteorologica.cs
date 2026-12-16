using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Comportamentais.AulaObserverPattens
{
    public class EstacaoMeteorologica : Publisher<double>
    {
        private double _temperatura = 0;

        public double Temperatura { 
            get => _temperatura; 
            set{ 
                 _temperatura = value;
                 NotifyObservables(_temperatura);
            }
        }
    }
}
