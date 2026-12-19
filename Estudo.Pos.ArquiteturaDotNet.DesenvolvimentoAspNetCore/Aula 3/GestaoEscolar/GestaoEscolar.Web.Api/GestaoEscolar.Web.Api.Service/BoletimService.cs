using System;
using System.Linq;
using GestaoEscolar.Web.Api.Model;
using GestaoEscolar.Web.Api.Repository;

namespace GestaoEscolar.Web.Api.Service
{
    public class BoletimService : Service<AlunoDisciplina>
    {
        public BoletimService(AlunoDisciplinaRepository Repository) : base(Repository)
        {
        }

        public AlunoDisciplina[] AtualizarNotas(AlunoDisciplina[] alunosDisciplina)
        {
            var currentAlunoDisciplina =  Repository.FindAll();
            var selectedAlunoDisciplina = currentAlunoDisciplina.
                Join(alunosDisciplina,
                     a => a.Id,
                     b => b.Id,
                     (a,b) => new { CurrentElement = a, valueElement = b});

            var updateAlunoDisciplina =  selectedAlunoDisciplina.ToList();
                updateAlunoDisciplina.ForEach( x => {
                    x.CurrentElement.Nota1 = x.valueElement.Nota1;
                    x.CurrentElement.Nota2 = x.valueElement.Nota2;
                    x.CurrentElement.Nota3 = x.valueElement.Nota3;
                    x.CurrentElement.Nota4 = x.valueElement.Nota4;
                });

            var updatedAlunoDisciplina = updateAlunoDisciplina.Select(x => x.CurrentElement).ToArray();

            return updatedAlunoDisciplina;
        }

        public AlunoDisciplina[] RetornarPorDisciplina(long id)
        {
            var alunoDisciplinas = Repository.FindAll();
            var alunoDisciplinaPorDisciplina = alunoDisciplinas
                .Where(x => x.Disciplina.Id == id);
                
            var result =  alunoDisciplinaPorDisciplina.ToArray();
            return result;
        }

        public AlunoDisciplina[] RetornarPorAluno(long id) 
        {
            var alunoDisciplinas = Repository.FindAll();
            var alunoDisciplinaPorAluno = alunoDisciplinas
                .Where(x => x.Aluno.Id == id);

            var result = alunoDisciplinaPorAluno.ToArray();
            return result;
        }
    }
}


