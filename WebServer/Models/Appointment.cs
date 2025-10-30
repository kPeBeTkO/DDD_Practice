namespace WebServer.Models;

public class AppointmentCreateDto
{
    public DateTime Date { get; set; }
    public string Reason { get; set; }
}

public class Appointment
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Reason { get; set; }
    public int DoctorId { get; set; }
}