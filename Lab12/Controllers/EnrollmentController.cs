using Lab12.Dtos.Request;
using Lab12.Dtos.Response;
using Lab12.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab12.Controllers
{
    [Route("api/matriculas")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly Lab12Context _context;

        public EnrollmentController(Lab12Context context)
        {
            _context = context;
        }

        [HttpGet]
        public List<EnrollmentResponseV1> GetAll()
        {
            return _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .Select(e => new EnrollmentResponseV1
                {
                    EnrollmentId = e.EnrollmentId,
                    EnrollmentDate = e.EnrollmentDate,
                    Status = e.Status,
                    TotalAmount = e.TotalAmount,
                    StudentId = e.StudentId,
                    StudentName = e.Student != null
                        ? e.Student.FirstName + " " + e.Student.LastName
                        : null,
                    CourseId = e.CourseId,
                    CourseName = e.Course != null
                        ? e.Course.Name
                        : null
                })
                .ToList();
        }

        [HttpGet("{id}")]
        public EnrollmentResponseV1? GetById(int id)
        {
            var enrollment = _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .FirstOrDefault(e => e.EnrollmentId == id);

            if (enrollment == null) return null;

            return new EnrollmentResponseV1
            {
                EnrollmentId = enrollment.EnrollmentId,
                EnrollmentDate = enrollment.EnrollmentDate,
                Status = enrollment.Status,
                TotalAmount = enrollment.TotalAmount,
                StudentId = enrollment.StudentId,
                StudentName = enrollment.Student != null
                    ? enrollment.Student.FirstName + " " + enrollment.Student.LastName
                    : null,
                CourseId = enrollment.CourseId,
                CourseName = enrollment.Course != null
                    ? enrollment.Course.Name
                    : null
            };
        }

        [HttpPost]
        public string Register(EnrollmentRequestV1 request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Status))
                    throw new Exception("El estado de la matrícula es obligatorio.");

                var studentExists = _context.Students.Any(s => s.StudentId == request.StudentId);
                if (!studentExists)
                    throw new Exception($"No existe un estudiante con el id {request.StudentId}.");

                var courseExists = _context.Courses.Any(c => c.CourseId == request.CourseId);
                if (!courseExists)
                    throw new Exception($"No existe un curso con el id {request.CourseId}.");

                var enrollment = new Enrollment
                {
                    StudentId = request.StudentId,
                    CourseId = request.CourseId,
                    EnrollmentDate = DateTime.Now,
                    Status = request.Status,
                    TotalAmount = request.TotalAmount
                };

                _context.Enrollments.Add(enrollment);
                _context.SaveChanges();

                return "Matrícula registrada correctamente.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
