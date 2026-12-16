using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Comportamentais.AulaObserverPattens
{
    public interface IObservable<TValue>
    {
        void Update(TValue valor);
    }
}
