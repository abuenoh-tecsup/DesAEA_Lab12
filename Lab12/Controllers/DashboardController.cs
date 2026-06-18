using Lab12.Dtos.Response;
using Lab12.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab12.Controllers
{
    [Route("api/dashboard")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly Lab12Context _context;

        public DashboardController(Lab12Context context)
        {
            _context = context;
        }

        [HttpGet("resumen")]
        public DashboardResponseV1 GetSummary()
        {
            return new DashboardResponseV1
            {
                TotalStudents = _context.Students.Count(),
                TotalInstructors = _context.Instructors.Count(),
                TotalCourses = _context.Courses.Count(),
                TotalEnrollments = _context.Enrollments.Count(),
                TotalPayments = _context.Payments.Count(),
                TotalAmountPaid = _context.Payments.Sum(p => (decimal?)p.Amount) ?? 0m
            };
        }
    }
}
