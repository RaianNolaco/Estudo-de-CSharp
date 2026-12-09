using Estudo.CursoUdemy.Secao12.ExemploAula.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.Secao12.ExemploAula
{
    public static class InterfaceIComparable
    {
        public static void executar()
        {
            string path = @"c:\temp\in.txt";

            try
            {
                // O bloco using fecha o leitor ao sair, inclusive se ocorrer um erro.
                using (StreamReader sr = File.OpenText(path))
                {
                    List<Funcionario> list = new List<Funcionario>();

                    // Cada linha do arquivo é usada para criar um funcionário.
                    while (!sr.EndOfStream)
                    {
                        list.Add(new Funcionario(sr.ReadLine()));
                    }

                    // Sort chama CompareTo para decidir a ordem dos funcionários.
                    list.Sort();

                    foreach (Funcionario item in list)
                    {
                        Console.WriteLine(item);
                    }

                }
            }
            catch (IOException e)
            {
                Console.WriteLine("Ocorreu um erro: " + e.Message);
            }
        }
    }
}
