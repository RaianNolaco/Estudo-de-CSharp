using Microsoft.AspNetCore.Mvc;
using GestaoEscolar.Web.Api.Model;
using GestaoEscolar.Web.Api.Service;
using System.Threading.Tasks;

namespace GestaoEscolar.Web.Api.App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlunoController : ControllerBase
    {
        private AlunoService _alunoService;

        public AlunoController(AlunoService alunoService)
        {
            _alunoService = alunoService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return await Task.Run(() =>
            {
                var result = _alunoService.All();
                return Ok(result);
            });
        }


        [HttpGet("{id}")]
         public async Task<IActionResult> GetById(long id)
        {
            return await Task.Run(() =>
            {
                var result = _alunoService.Single(id);
                return Ok(result);
            });
        }

        [HttpPost]
         public async Task<IActionResult> Post(Aluno aluno)
        {
            return await Task.Run(() =>
            {
                var result = _alunoService.Add(aluno);
                return Ok(result);
            });
        }

        [HttpPut("{id}")]
         public async Task<IActionResult> Put(long id, Aluno aluno)
        {
            return await Task.Run(() =>
            {
                var result = _alunoService.Replace(id, aluno);
                return Ok(result);
            });   
        }

        [HttpDelete("{id}")]
         public async Task<IActionResult> Delete(long id)
        {
            return await Task.Run(() =>
            {
                _alunoService.Remove(id);
                return Ok(); 
            });
        }
    }
}
