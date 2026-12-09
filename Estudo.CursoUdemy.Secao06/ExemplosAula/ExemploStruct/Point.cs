using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.Secao6.Struct
{
    // Point é um tipo por valor. Ao atribuí-lo a outra variável, suas coordenadas são copiadas.
    struct Point
    {
        public double X, Y;

        public override string ToString()
        {
            return $"({X},{Y})";
        }
    }

}
