using System;
using GestaoEscolar.Web.Api.Model;
using GestaoEscolar.Web.Api.Repository;

namespace GestaoEscolar.Web.Api.Service
{
    public class BoletimService : Service<AlunoDisciplina>
    {
        public BoletimService(AlunoDisciplinaRepository Repository) : base(Repository)
        {
        }

        public AlunoDisciplina AtualizarNotas(AlunoDisciplina[] AlunoDisciplina)
        {
            
        }

        public AlunoDisciplina[] RetornarPorDisciplina(long id) 
        {
        }

        public AlunoDisciplina[] RetornarPorAluno(long id) 
        {
        }
    }
}


