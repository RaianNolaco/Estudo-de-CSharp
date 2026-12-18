using System;
using System.Collections.Generic;
using System.Linq;
using GestaoEscolar.Web.Api.Model;

namespace GestaoEscolar.Web.Api.Repository
{
    public class GestaoEscolarDB
    {
        public List<Aluno> Alunos { get; private set; }
        public List<Disciplina> Disciplinas { get; private set; }
        public List<AlunoDisciplina> AlunoDisciplinas { get; private set; }
        public List<Turma> Turmas { get; private set; }

        public GestaoEscolarDB()
        {
            Alunos = new List<Aluno>();
            Disciplinas = new List<Disciplina>();
            AlunoDisciplinas = new List<AlunoDisciplina>();
            Turmas = new List<Turma>();
        }

        public List<TModel> Set<TModel>()
        {
          var typeList = typeof(List<TModel>);
          var typedb = this.GetType();
          var dbprops =  typeList.GetProperties();   
          var propList = dbprops.FirstOrDefault(p => p.PropertyType == typeList);
          var result = propList.GetValue(this) as List<TModel>;
          return result;
        }
    }
}


