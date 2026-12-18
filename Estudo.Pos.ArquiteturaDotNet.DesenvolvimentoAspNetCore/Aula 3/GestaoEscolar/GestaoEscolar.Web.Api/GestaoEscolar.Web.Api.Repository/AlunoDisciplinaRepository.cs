using System;
using GestaoEscolar.Web.Api.Model;

namespace GestaoEscolar.Web.Api.Repository
{
    public class AlunoDisciplinaRepository: Repository<Disciplina>
    {
        public AlunoDisciplinaRepository(GestaoEscolarDB db) : base(db){}
    }

}
