using System;
using GestaoEscolar.Web.Api.Model;
using GestaoEscolar.Web.Api.Repository;

namespace GestaoEscolar.Web.Api.Service
{
    public class AlunoDisciplinaService: CRUDService<AlunoDisciplina>
    {
        public AlunoDisciplinaService(AlunoDisciplinaRepository Repository) : base(Repository)
        {
        }
    }
}

