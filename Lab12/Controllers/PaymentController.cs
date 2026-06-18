using Lab12.Dtos.Request;
using Lab12.Dtos.Response;
using Lab12.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab12.Controllers
{
    [Route("api/pagos")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly Lab12Context _context;

        public PaymentController(Lab12Context context)
        {
            _context = context;
        }

        [HttpGet]
        public List<PaymentResponseV1> GetAll()
        {
            return _context.Payments
                .Select(p => new PaymentResponseV1
                {
                    PaymentId = p.PaymentId,
                    EnrollmentId = p.EnrollmentId,
                    Amount = p.Amount,
                    PaymentDate = p.PaymentDate,
                    PaymentMethod = p.PaymentMethod,
                    PaymentStatus = p.PaymentStatus
                })
                .ToList();
        }

        [HttpGet("matricula/{idMatricula}")]
        public List<PaymentResponseV1>? GetByEnrollment(int idMatricula)
        {
            var enrollmentExists = _context.Enrollments.Any(e => e.EnrollmentId == idMatricula);
            if (!enrollmentExists) return null;

            return _context.Payments
                .Where(p => p.EnrollmentId == idMatricula)
                .Select(p => new PaymentResponseV1
                {
                    PaymentId = p.PaymentId,
                    EnrollmentId = p.EnrollmentId,
                    Amount = p.Amount,
                    PaymentDate = p.PaymentDate,
                    PaymentMethod = p.PaymentMethod,
                    PaymentStatus = p.PaymentStatus
                })
                .ToList();
        }

        [HttpPost]
        public string Register(PaymentRequestV1 request)
        {
            try
            {
                if (request.Amount <= 0)
                    throw new Exception("El monto del pago debe ser mayor a 0.");

                if (string.IsNullOrWhiteSpace(request.PaymentMethod))
                    throw new Exception("El método de pago es obligatorio.");

                if (string.IsNullOrWhiteSpace(request.PaymentStatus))
                    throw new Exception("El estado del pago es obligatorio.");

                var enrollmentExists = _context.Enrollments.Any(e => e.EnrollmentId == request.EnrollmentId);
                if (!enrollmentExists)
                    throw new Exception($"No existe una matrícula con el id {request.EnrollmentId}.");

                var payment = new Payment
                {
                    EnrollmentId = request.EnrollmentId,
                    Amount = request.Amount,
                    PaymentDate = DateTime.Now,
                    PaymentMethod = request.PaymentMethod,
                    PaymentStatus = request.PaymentStatus
                };

                _context.Payments.Add(payment);
                _context.SaveChanges();

                return "Pago registrado correctamente.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
