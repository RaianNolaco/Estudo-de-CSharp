using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.Secao15.ExemploAula.DEMOLinqComLambda
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        // Tier representa o nível usado nos filtros. Id é o identificador da categoria.
        public int Tier { get; set; }
    }
}
