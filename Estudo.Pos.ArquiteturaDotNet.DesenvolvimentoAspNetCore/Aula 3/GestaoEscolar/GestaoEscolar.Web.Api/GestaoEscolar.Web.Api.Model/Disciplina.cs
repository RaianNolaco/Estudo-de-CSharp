using System;

namespace GestaoEscolar.Web.Api.Model
{
    public class Disciplina : Model
    {
        public string Descricao { get; set; }
        public AlunoDisciplina[] AlunoDisciplina { get; set; }
    }
}
