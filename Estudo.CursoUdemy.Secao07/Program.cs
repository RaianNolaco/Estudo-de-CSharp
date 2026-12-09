using Estudo.CursoUdemy.Secao7.ExemploAula.ExemploDateTime;
using Estudo.CursoUdemy.Secao7.ExemploAula.ExemploDateTime_II;
using Estudo.CursoUdemy.Secao7.ExemploAula.ExemploDateTimeKind;
using Estudo.CursoUdemy.Secao7.ExemploAula.ExemploFuncoesString;
using Estudo.CursoUdemy.Secao7.ExemploAula.ExemploIfTernario;
using Estudo.CursoUdemy.Secao7.ExemploAula.ExemploSwitchCase;
using Estudo.CursoUdemy.Secao7.ExemploAula.ExemploTimeSpan_II;
using Estudo.CursoUdemy.Secao7.ExemploAula.ExemploVar;
using Estudo.CursoUdemy.Secao7.ExemploAula.TimeSpan_I;
using System;

namespace Estudo.CursoUdemy.Secao7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("===================================================");

                //============ Exemplos ============//

                //ExecVar.Executar();
                //ExecSwitchCase.Executar();
                //ExecIfTernario.Executar();
                //ExecFuncoesString.Executar();
                //ExecDateTime.Executar();
                //TimeSpan_I.Executar();
                //ExecDateTime_II.Executar();
                //ExecTimeSpan_II.Executar();
                // A chamada ativa demonstra fuso horário e conversões de DateTime.
                ExecDateTimeKind.Executar();

                //============ Exercicios ============//

                Console.WriteLine("===================================================");
                Console.ReadLine();

            }
        }
    }
}
