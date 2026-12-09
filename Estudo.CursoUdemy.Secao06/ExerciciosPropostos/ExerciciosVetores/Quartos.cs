using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.Secao6.ExerciciosPropostos.ExerciciosVetores
{
    class Quartos
    {
        public string HospedeNome { get; set; }
        public string HospedeEmail { get; set; }
        public int NumeroQuarto { get; set; }

        // A exibição reúne número do quarto, nome e e-mail da reserva.
        public override string ToString()
        {
            return $"{NumeroQuarto}: {HospedeNome} ,{HospedeEmail}";
        }
    }
}
