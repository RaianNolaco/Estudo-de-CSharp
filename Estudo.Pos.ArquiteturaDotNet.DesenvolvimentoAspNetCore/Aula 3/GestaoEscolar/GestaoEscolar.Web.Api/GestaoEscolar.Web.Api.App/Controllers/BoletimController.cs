using System.Threading.Tasks;
using GestaoEscolar.Web.Api.Model;
using GestaoEscolar.Web.Api.Service;
using Microsoft.AspNetCore.Mvc;

namespace GestaoEscolar.Web.Api.App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BoletimController : ControllerBase
    {
        private BoletimService _boletinService;

        public BoletimController(BoletimService boletinService)
        {
            _boletinService = boletinService;
        }

        [HttpGet("aluno/{id}")]
        public async Task<IActionResult> GetByAluno(long id)
        {
            return await Task.Run(() =>
            {
                var result = _boletinService.RetornarPorAluno(id);
                return Ok(result);
            });
        }

        [HttpGet("disciplina/{id}")]
        public async Task<IActionResult> GetByDisciplina(long id)
        {
            return await Task.Run(() =>
            {
                var result = _boletinService.RetornarPorDisciplina(id);
                return Ok(result);
            });
        }

        [HttpPost]
        public async Task<IActionResult> PostNotas(AlunoDisciplina[] alunosDisciplina)
        {
             return await Task.Run(() =>
            {
                var result = _boletinService.AtualizarNotas(alunosDisciplina);
                return Ok(result);
            });           
        }             
    }
}
