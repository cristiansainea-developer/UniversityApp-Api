using Microsoft.AspNetCore.Mvc;
using University.Application.DTOs;
using University.Application.DTOs.Responses;
using University.Application.Interfaces;
using University.Core.Entities;

namespace MyApp.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentAppService _studentAppService;

        public StudentsController(IStudentAppService studentAppService)
        {
            _studentAppService = studentAppService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterStudentDto dto)
        {
            var result = await _studentAppService.RegisterStudentAsync(dto);
            return Ok(result);
        }

        [HttpPost("enroll")]
        public async Task<ActionResult<ApiResponse<List<StudentEnrollmentDto>>>> Enroll([FromBody] EnrollmentDto dto)
        {
            

            var result = await _studentAppService.EnrollStudentAsync(dto);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _studentAppService.GetAllStudentsAsync());
        }

        [HttpGet("{studentId}/classmates/{subjectId}")]
        public async Task<IActionResult> GetClassmates(int studentId, int subjectId)
        {
            return Ok(await _studentAppService.GetClassmatesAsync(studentId, subjectId));
        }
        [HttpGet("studentByEmail/{email}")]
        public async Task<IActionResult> GeStudentByEmail(string email)
        {
            return Ok(await _studentAppService.GetStudentByEmailAsync(email));
        }
    }
}
