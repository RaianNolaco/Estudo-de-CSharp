using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.Pos.ArquiteturaDotNet.DesignPatterns.Comportamentais.AulaObserverPattens
{
    public abstract class Publisher<TValue>
    {
        protected List<IObservable<TValue>> Observables { get; private set; }

        protected Publisher()
        {
            Observables = new List<IObservable<TValue>>();
        }

        public void AddObservable(IObservable<TValue> observable) => Observables.Add(observable);
        public void RemoveObservable(IObservable<TValue> observable) => Observables.Remove(observable);
        protected void NotifyObservables(TValue value) => Observables.ForEach(o => o.Update(value));

    }
}
