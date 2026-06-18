using Lab12.Dtos.Request;
using Lab12.Dtos.Response;
using Lab12.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab12.Controllers
{
    [Route("api/cursos")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly Lab12Context _context;

        public CourseController(Lab12Context context)
        {
            _context = context;
        }

        [HttpGet]
        public List<CourseResponseV1> GetAll()
        {
            return _context.Courses
                .Where(c => c.IsEnabled)
                .Include(c => c.Instructor)
                .Select(c => new CourseResponseV1
                {
                    CourseId = c.CourseId,
                    Name = c.Name,
                    Description = c.Description,
                    Price = c.Price,
                    DurationHours = c.DurationHours,
                    InstructorId = c.InstructorId,
                    InstructorName = c.Instructor != null
                        ? c.Instructor.FirstName + " " + c.Instructor.LastName
                        : null
                })
                .ToList();
        }

        [HttpGet("{id}")]
        public CourseResponseV1? GetById(int id)
        {
            var course = _context.Courses
                .Include(c => c.Instructor)
                .FirstOrDefault(c => c.CourseId == id && c.IsEnabled);

            if (course == null) return null;

            return new CourseResponseV1
            {
                CourseId = course.CourseId,
                Name = course.Name,
                Description = course.Description,
                Price = course.Price,
                DurationHours = course.DurationHours,
                InstructorId = course.InstructorId,
                InstructorName = course.Instructor != null
                    ? course.Instructor.FirstName + " " + course.Instructor.LastName
                    : null
            };
        }

        [HttpPost]
        public string Register(CourseRequestV1 request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.Name))
                    throw new Exception("El nombre del curso es obligatorio.");

                if (request.Price <= 0)
                    throw new Exception("El precio debe ser mayor a 0.");

                if (request.DurationHours <= 0)
                    throw new Exception("La duración debe ser mayor a 0 horas.");

                var instructorExists = _context.Instructors.Any(i => i.InstructorId == request.InstructorId);
                if (!instructorExists)
                    throw new Exception($"No existe un instructor con el id {request.InstructorId}.");

                var course = new Course
                {
                    Name = request.Name,
                    Description = request.Description,
                    Price = request.Price,
                    DurationHours = request.DurationHours,
                    InstructorId = request.InstructorId,
                    IsEnabled = true
                };

                _context.Courses.Add(course);
                _context.SaveChanges();

                return "Curso registrado correctamente.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
