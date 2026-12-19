using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using GestaoEscolar.Web.Api.Model;
using GestaoEscolar.Web.Api.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace GestaoEscolar.Web.Api.App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TurmaController : ControllerBase
    {
        private TurmaService _turmaService;

        public TurmaController(TurmaService turmaService)
        {
            _turmaService= turmaService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return await Task.Run(() =>
            {
               var result = _turmaService.All();
               return Ok(result); 
            });            
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            return await Task.Run(() =>
            {
               var result = _turmaService.Single(id);
               return Ok(result); 
            });            
        }

        [HttpPost]
        public async Task<IActionResult> Post(Turma turma)
        {
            return await Task.Run(() =>
            {
               var result = _turmaService.Add(turma);
               return Ok(result); 
            });            
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(long id, Turma turma)
        {
            return await Task.Run(() =>
            {
               var result = _turmaService.Replace(id,turma);
               return Ok(result); 
            });            
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            return await Task.Run(() =>
            {
               _turmaService.Remove(id);
               return Ok(); 
            });
        }
    }
}
