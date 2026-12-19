using Microsoft.AspNetCore.Mvc;
using GestaoEscolar.Web.Api.Model;
using GestaoEscolar.Web.Api.Service;
using System.Threading.Tasks;
using System.Formats.Asn1;
using Microsoft.Extensions.Configuration;

namespace GestaoEscolar.Web.Api.App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DisciplinaController : ControllerBase
    {
        private DisciplinaService _disciplinaService;

        public DisciplinaController(DisciplinaService disciplinaService)
        {
            _disciplinaService = disciplinaService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return await Task.Run(() =>
            {
                var result = _disciplinaService.All();
                return Ok(result);
            });
        }

        [HttpGet("{id}")]
         public async Task<IActionResult> GetById(long id)
        {
            return await Task.Run(() =>
            {
                var result = _disciplinaService.Single(id);
                return Ok(result);
            });
        }

        [HttpPost]
        public async Task<IActionResult> Post(Disciplina disciplina)
        {
            return await Task.Run(() =>
            {
                var result = _disciplinaService.Add(disciplina);
                return Ok(result);
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(long id, Disciplina disciplina)
        {
            return await Task.Run(() =>
            {
               var result = _disciplinaService.Replace(id,disciplina); 
               return Ok(result); 
            });
        } 

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            return await Task.Run(() =>
            {
                _disciplinaService.Remove(id);
                return Ok();
            });
        }
    }
}
