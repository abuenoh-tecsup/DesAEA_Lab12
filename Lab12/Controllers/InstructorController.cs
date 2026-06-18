using Lab12.Dtos.Request;
using Lab12.Dtos.Response;
using Lab12.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab12.Controllers
{
    [Route("api/instructores")]
    [ApiController]
    public class InstructorController : ControllerBase
    {
        private readonly Lab12Context _context;

        public InstructorController(Lab12Context context)
        {
            _context = context;
        }

        [HttpGet]
        public List<InstructorResponseV1> GetAll()
        {
            return _context.Instructors
                .Where(i => i.IsEnabled)
                .Select(i => new InstructorResponseV1
                {
                    InstructorId = i.InstructorId,
                    FirstName = i.FirstName,
                    LastName = i.LastName,
                    Specialty = i.Specialty,
                    Email = i.Email
                })
                .ToList();
        }

        [HttpGet("{id}")]
        public InstructorResponseV1? GetById(int id)
        {
            var instructor = _context.Instructors
                .FirstOrDefault(i => i.InstructorId == id && i.IsEnabled);

            if (instructor == null) return null;

            return new InstructorResponseV1
            {
                InstructorId = instructor.InstructorId,
                FirstName = instructor.FirstName,
                LastName = instructor.LastName,
                Specialty = instructor.Specialty,
                Email = instructor.Email
            };
        }

        [HttpPost]
        public string Register(InstructorRequestV1 request)
        {
            try
            {
                var instructor = new Instructor
                {
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Specialty = request.Specialty,
                    Email = request.Email,
                    IsEnabled = true
                };

                _context.Instructors.Add(instructor);
                _context.SaveChanges();

                return "Instructor registrado correctamente.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
