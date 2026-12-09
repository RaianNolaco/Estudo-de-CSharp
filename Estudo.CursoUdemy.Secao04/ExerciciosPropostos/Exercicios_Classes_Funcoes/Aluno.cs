using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.POO_1.ExerciciosPropostos
{
    public class Aluno
    {
        public string Nome;
        public double PrimeiraNota;
        public double SegundaNota;
        public double TerceiraNota;


        // A nota final soma os valores dos três períodos.
        public double NotaFinal(){
            return PrimeiraNota + SegundaNota + TerceiraNota;
        }

        // A comparação com a nota mínima determina o resultado mostrado no console.
        public void ValidarNota()
        {
            if (NotaFinal() > 60)
            {
                Console.WriteLine("APROVADO");
                return;
            }

            Console.WriteLine("REPROVADO");
            Console.WriteLine("FALTARAM: " + (60 - NotaFinal()).ToString("F2",CultureInfo.InvariantCulture) + " PONTOS");
        }
    }
}
