using Estudo.CursoUdemy.POO_1.AulasExemplos;
using Estudo.CursoUdemy.POO_1.AulasExemplos.ExemploProduto;
using Estudo.CursoUdemy.POO_1.AulasExemplos.ExemplosClassesEstaticas;
using Estudo.CursoUdemy.POO_1.ExerciciosPropostos;
using System;
using System.IO;

namespace Estudo.CursoUdemy.POO_1
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                // O ponto de entrada repete o exercício do conversor de moeda.
                ExecultorExercicios.ConversorMoeda();
                Console.WriteLine("\n=====================================================================================\n");
            } 
        }
    }
}