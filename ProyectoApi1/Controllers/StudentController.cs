using ApplicationCore.Entities;
using ApplicationCore.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SchoolProjectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentServices _studentServices;
        public StudentController(IStudentServices studentServices)
        {
            _studentServices = studentServices;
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
            var result = await _studentServices.GetStudentById(id);

            //responder

            // 2. Manejo de códigos de estado HTTP
            if (result == null)
            {
                return NotFound(new { mensaje = $"El alumno con ID {id} no existe." });
            }   

            return Ok(result);
        }

    }
}
