using University.Application.Common.Interfaces;
using University.Application.DTOs;
using University.Application.DTOs.Responses;
using University.Application.Interfaces;
using University.Core.Entities;

namespace University.Application.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly ISubjectRepository _subjectRepository;
        private readonly IProfessorRepository _professorRepository;

        public EnrollmentService(
            IEnrollmentRepository enrollmentRepository,
            ISubjectRepository subjectRepository,   
            IProfessorRepository professorRepository)
        {
            _enrollmentRepository = enrollmentRepository;
            _subjectRepository = subjectRepository; // 👈 corregido
            _professorRepository = professorRepository;
        }

        public async Task<ApiResponse<List<StudentEnrollmentDto>>> EnrollStudentAsync(int studentId, List<int> subjectsIds)
        {
            var response = new ApiResponse<List<StudentEnrollmentDto>>();
            var createdEnrollments = new List<StudentEnrollmentDto>();

            try
            {

                if (subjectsIds.Count > 3)
                    throw new Exception("El estudiante solo puede inscribirse en un máximo de 3 materias.");

                var enrollments = await _enrollmentRepository.GetByStudentIdAsync(studentId);
                if (enrollments.Count() + subjectsIds.Count > 3)
                    throw new Exception("El estudiante ya alcanzó el límite de materias.");

                var selectedProfessors = new HashSet<int>();

                foreach (var subjectId in subjectsIds)
                {
                    var subject = await _subjectRepository.GetByIdAsync(subjectId)
                        ?? throw new Exception($"La materia {subjectId} no existe.");

                    foreach (var professor in subject.Professors)
                    {
                        if (selectedProfessors.Contains(professor.Id))
                            throw new Exception("El estudiante no puede inscribirse en dos materias con el mismo profesor.");

                        selectedProfessors.Add(professor.Id);
                    }

                    var enrollment = new StudentEnrollment
                    {
                        StudentId = studentId,
                        SubjectId = subject.Id
                    };

                    await _enrollmentRepository.AddAsync(enrollment);

                    createdEnrollments.Add(new StudentEnrollmentDto
                    {
                        StudentId = studentId,
                        SubjectId = subject.Id,
                        EnrolledAt = DateTime.UtcNow
                    });
                }

                await _enrollmentRepository.SaveChangesAsync();

                response.Success = true;
                response.Message = "Inscripción realizada correctamente.";
                response.Data = createdEnrollments;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.Data = null;
            }

            return response;
        }

        public async Task<IEnumerable<Subject>> GetSubjectsAsync()
        {
            return await _subjectRepository.GetAllAsync();
        }
    }
}
