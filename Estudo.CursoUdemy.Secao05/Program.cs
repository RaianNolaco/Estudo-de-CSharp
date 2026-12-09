using Estudo.CursoUdemy.POO_2.AulasExemplos.ExemploProduto;
using Estudo.CursoUdemy.POO_2.ExerciciosPropostos;
using System;

namespace Estudo.CursoUdemy.POO_2
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                // O ponto de entrada executa o exercício de conta bancária a cada volta do laço.
                ExercicosExec.exercico();
                Console.WriteLine("\n=============================================================\n");
                Console.ReadLine();
            }
        }
    }
}
