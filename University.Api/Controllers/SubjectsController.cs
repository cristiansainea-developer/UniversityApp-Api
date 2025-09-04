using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using University.Application.Common.Interfaces;
using University.Core.Entities;

namespace University.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubjectsController : ControllerBase
    {
        private readonly ISubjectRepository _subjectRepository;

        public SubjectsController(ISubjectRepository subjectRepository)
        {
            _subjectRepository = subjectRepository;
        }

        /// <summary>
        /// Obtiene todas las materias disponibles en la universidad.
        /// </summary>
        /// <remarks>
        /// Este endpoint devuelve la lista completa de materias (subjects).  
        /// Cada materia incluye la información de los profesores asignados si aplica.
        /// </remarks>
        /// <response code="200">Devuelve la lista de materias</response>
        [HttpGet]
        [SwaggerOperation(
            Summary = "Obtener todas las materias",
            Description = "Devuelve la lista completa de materias con sus profesores asociados."
        )]
        [SwaggerResponse(StatusCodes.Status200OK, "Lista de materias obtenida correctamente", typeof(IEnumerable<Subject>))]
        public async Task<IActionResult> GetAll()
        {
            var subjects = await _subjectRepository.GetAllAsync();
            return Ok(subjects);
        }

        /// <summary>
        /// Obtiene una materia específica por su ID.
        /// </summary>
        /// <param name="id">Id de la materia</param>
        /// <response code="200">Devuelve la materia encontrada</response>
        /// <response code="404">Si la materia no existe</response>
        [HttpGet("{id:int}")]
        [SwaggerOperation(
            Summary = "Obtener una materia por Id",
            Description = "Devuelve una materia en específico junto con sus profesores si existen."
        )]
        [SwaggerResponse(StatusCodes.Status200OK, "Materia encontrada", typeof(Subject))]
        [SwaggerResponse(StatusCodes.Status404NotFound, "Materia no encontrada")]
        public async Task<IActionResult> GetById(int id)
        {
            var subject = await _subjectRepository.GetByIdAsync(id);
            if (subject == null)
                return NotFound(new { message = $"La materia con Id {id} no existe." });

            return Ok(subject);
        }
    }
}
