using Estudo.CursoUdemy.Secao6.ExemplosAula.ExemploBoxingUnboxing;
using Estudo.CursoUdemy.Secao6.ExemplosAula.ExemploForeach;
using Estudo.CursoUdemy.Secao6.ExemplosAula.ExemploList;
using Estudo.CursoUdemy.Secao6.ExemplosAula.ExemploMatrizes;
using Estudo.CursoUdemy.Secao6.ExemplosAula.ExemploParams;
using Estudo.CursoUdemy.Secao6.ExemplosAula.ExemploRefOut_;
using Estudo.CursoUdemy.Secao6.ExerciciosPropostos.ExerciciosVetores;
using Estudo.CursoUdemy.Secao6.ExerciciosPropostos.ExercicoListas;
using Estudo.CursoUdemy.Secao6.Struct;
using System;
using Estudo.CursoUdemy.Secao6.ExemplosAula.ExemploNullable_;
using Estudo.CursoUdemy.Secao6.AulasExemplos.ExemploVetor;
using Estudo.CursoUdemy.Secao6.ExerciciosPropostos.exercicioMatrizes;

namespace Estudo.CursoUdemy.Secao6
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("===================================================");

                //============ Exemplos ============//

                //ExecBoxingUnboxing.Executar();
                //ExecForeach.Executar();
                //ExecList.Executar();
                //ExecMatriz.Executar();
                //ExercicioMatriz.ExercicioAula();
                //ExecNullble_.Executar();
                //ExecParams.Executar();
                //ExecOutRef.Executar();
                //ExecStruct.exemplo();
                //ExecVetor.executar();


                //============ Exercicios ============//

                //ExecHotel.Executar();
                //ExecFuncionario.Executar();
                // Este é o exercício ativo. As outras chamadas do programa servem para alternar exemplos.
                ExecMatrizExercicio.Executar();


                Console.WriteLine("===================================================");
                Console.ReadLine();
    
            }

        }

    }
}
