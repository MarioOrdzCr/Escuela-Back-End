using ApplicationCore.Entities;
using ApplicationCore.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SchoolProjectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly ISubjectServices _subjectServices;
        public SubjectController(ISubjectServices subjectServices)
        {
            _subjectServices = subjectServices;
        }


        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(School))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetById(int id)
        {
            //Validar
            if (id <= 0)
            {
                return BadRequest(new { mensaje = $"Id no válido." });
            }

            //rjecutar
            // 1. El controlador orquesta la llamada
            var result = await _subjectServices.GetSubjectById(id);

            //responder

            // 2. Manejo de códigos de estado HTTP
            if (result == null)
            {
                return NotFound(new { mensaje = $"La materia con ID {id} no existe." });
            }

            return Ok(result);
        }
    }
}
