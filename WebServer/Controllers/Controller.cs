using Microsoft.AspNetCore.Mvc;
using WebServer.Domain.Models;
using WebServer.Domain.Repositories;

namespace WebServer.Controllers;

[Route("[controller]")]
public class Controller : ControllerBase
{
    private readonly AppointmentService _appointmentService;
    public Controller(AppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }
    
    //Ручка для проверки работы сервера
    [HttpGet("/", Name = "HelloWorld")]
    public ActionResult HelloWorld()
    {
        return Ok("Hello World");
    }

    /// <summary>
    /// Получение всех доступных докторов
    /// </summary>
    [HttpGet("/doctors")]
    public ActionResult<List<Doctor>> GetAllDoctors()
    {
        return _appointmentService.GetAll().ToList();
    }

    /// <summary>
    /// Создание записи к доктору {doctorId}
    /// </summary>
    [HttpPost("/doctor/{doctorId}/appointment")]
    public ActionResult<Appointment> CreateAppointment([FromRoute] int doctorId, 
        [FromBody] AppointmentCreateDto appointmentDto)
    {
        var appointment = _appointmentService.AddAppointment(doctorId, appointmentDto.Date, appointmentDto.Reason);
        return appointment;
    }

    /// <summary>
    /// Получение всех записей для доктора {doctorId}
    /// </summary>
    [HttpGet("/doctor/{doctorId}/appointments")]
    public ActionResult<List<Appointment>> ListDoctorAppointments([FromRoute] int doctorId)
    {
        return _appointmentService.GetDoctorAppointments(doctorId).ToList();
    }
    
    /// <summary>
    /// Отмена записи {appointmentId}
    /// </summary>
    [HttpPost("/appointments/{appointmentId}/cancel")]
    public ActionResult CancelAppointment([FromRoute] int appointmentId)
    {
        _appointmentService.RemoveAppointment(appointmentId);
        return Ok();
    }
}