using Microsoft.AspNetCore.Mvc;
using WebServer.Models;

namespace WebServer.Controllers;

[Route("[controller]")]
public class Controller : ControllerBase
{
    [HttpGet("/", Name = "HelloWorld")]
    public ActionResult HelloWorld()
    {
        return Ok("Hello World");
    }

    [HttpGet("/doctors")]
    public ActionResult<List<Doctor>> GetAllDoctors()
    {
        return new List<Doctor>()
        {
            new Doctor()
            {
                Id = 1,
                Name = "Елена Малышева",
                Specialty = "Терапевт"
            },
            new Doctor()
            {
                Id = 1,
                Name = "Ангела Зиглер",
                Specialty = "ЛОР"
            },
            new Doctor()
            {
                Id = 1,
                Name = "Доктор Попов",
                Specialty = "Проктолог"
            }
        };
    }

    [HttpPost("/doctor/{doctorId}/appointment")]
    public ActionResult<Appointment> CreateAppointment([FromRoute] int doctorId, 
        [FromBody] AppointmentCreateDto appointment)
    {
        return new Appointment()
        {
            DoctorId = doctorId,
            Date = appointment.Date,
            Reason = appointment.Reason
        };
    }

    [HttpGet("/doctor/{doctorId}/appointments")]
    public ActionResult<List<Appointment>> ListDoctorAppointments([FromRoute] int doctorId)
    {
        throw new NotImplementedException();
    }
    
    [HttpPost("/doctor/{doctorId}/appointment/{appointmentId}/cancel")]
    public ActionResult CancelApointment([FromRoute] int doctorId,  [FromRoute] int appointmentId)
    {
        throw new NotImplementedException();
    }
}