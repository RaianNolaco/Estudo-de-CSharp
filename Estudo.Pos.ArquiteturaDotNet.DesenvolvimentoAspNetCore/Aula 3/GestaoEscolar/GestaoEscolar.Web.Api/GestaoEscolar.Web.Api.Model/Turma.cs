using System;

namespace GestaoEscolar.Web.Api.Model
{
    public class Turma : Model
    {
        public long Periodo { get; set; }
        public Aluno[] Alunos { get; set; }
    }
}
