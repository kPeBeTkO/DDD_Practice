using WebServer.Infra;

namespace WebServer.Domain.Models;

public class AppointmentCreateDto
{
    public DateTime Date { get; set; }
    public string Reason { get; set; }
}

public class Appointment : Entry
{
    public DateTime Date { get; set; }
    public string Reason { get; set; }
    public int DoctorId { get; set; }
}