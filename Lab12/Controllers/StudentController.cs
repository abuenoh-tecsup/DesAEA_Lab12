using Lab12.Dtos.Request;
using Lab12.Dtos.Response;
using Lab12.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab12.Controllers
{
    [Route("api/estudiantes")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly Lab12Context _context;

        public StudentController(Lab12Context context)
        {
            _context = context;
        }

        [HttpGet]
        public List<StudentResponseV1> GetAll()
        {
            return _context.Students
                .Where(s => s.IsEnabled)
                .Select(s => new StudentResponseV1
                {
                    StudentId = s.StudentId,
                    FirstName = s.FirstName,
                    LastName = s.LastName,
                    Email = s.Email,
                    Phone = s.Phone
                })
                .ToList();
        }

        [HttpGet("{id}")]
        public StudentResponseV1? GetById(int id)
        {
            var student = _context.Students
                .FirstOrDefault(s => s.StudentId == id && s.IsEnabled);

            if (student == null) return null;

            return new StudentResponseV1
            {
                StudentId = student.StudentId,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Email = student.Email,
                Phone = student.Phone
            };
        }

        [HttpPost]
        public string Register(StudentRequestV1 request)
        {
            try
            {
                var student = new Student
                {
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Email = request.Email,
                    Phone = request.Phone,
                    RegistrationDate = DateTime.Now,
                    IsEnabled = true
                };

                _context.Students.Add(student);
                _context.SaveChanges();

                return "Estudiante registrado correctamente.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
