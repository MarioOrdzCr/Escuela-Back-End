using ApplicationCore.Entities;
using ApplicationCore.Interface;
using ApplicationCore.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SchoolProjectAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolController : ControllerBase
    {
        private readonly ISchoolServices _schoolServices;
        public SchoolController(ISchoolServices schoolServices)
        {
            _schoolServices = schoolServices;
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
            var result = await _schoolServices.GetSchoolById(id);

            //responder

            // 2. Manejo de códigos de estado HTTP
            if (result == null )
            {
                return NotFound(new { mensaje = $"La escuela con ID {id} no existe." });
            }

            return Ok(result);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(School))]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] School school)
        {
            // Validar
            if (school == null)
            {
                return BadRequest(new { mensaje = "Los datos de la escuela son obligatorios." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Ejecutar
            var result = await _schoolServices.CreateSchool(school);

            // Responder
            return CreatedAtAction(
                nameof(GetById),           // Método que obtiene por ID
                new { id = result.Id },    // Parámetro de ruta
                result                     // Objeto creado
            );
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> UpdateSchool([FromBody] School school)
        {
            if (school == null || school.Id <= 0)
                return BadRequest(new { mensaje = "Datos inválidos." });

            var updated = await _schoolServices.UpdateSchool(school);

            if (!updated)
                return NotFound(new { mensaje = "La escuela no existe." });

            return Ok(new { mensaje = "Escuela actualizada correctamente." });
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<School>))]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _schoolServices.GetAllSchools();

            if (result == null || !result.Any())
            {
                return NotFound(new { mensaje = "No existen escuelas registradas." });
            }

            return Ok(result);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                return BadRequest(new { mensaje = "Id no válido." });
            }

            var deleted = await _schoolServices.DeleteSchool(id);

            if (!deleted)
            {
                return NotFound(new { mensaje = $"La escuela con ID {id} no existe." });
            }

            return Ok(new { mensaje = "Escuela desactivada" });
        }
    }
}
