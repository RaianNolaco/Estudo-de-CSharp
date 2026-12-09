using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.Secao6.ExerciciosPropostos.ExercicoListas
{
    class Funcionario
    {
        public int Id { get; private set; }
        public string Nome { get; set; }
        public double Salario { get; private set; }

        public Funcionario(int id, string nome, double salario)
        {
            Id = id;
            Nome = nome;
            Salario = salario;
        }

        // O método converte a porcentagem em uma fração do salário e soma o reajuste.
        public void AumentarSalario(double porcentagem)
        {
            Salario += Salario * (porcentagem/100); 
        }

        public override string ToString()
        {
            return $"{Id}, {Nome}, R${Salario:F2}";
        }
    }
}
