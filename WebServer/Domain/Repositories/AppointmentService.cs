using WebServer.Domain.Models;
using WebServer.Infra;

namespace WebServer.Domain.Repositories;

public class AppointmentService
{
    private readonly IStorage<Doctor> doctors;
    private readonly IStorage<Appointment> appointments;

    public AppointmentService(IStorage<Doctor> doctors, IStorage<Appointment> appointments)
    {
        this.doctors = doctors;
        this.appointments = appointments;
        Init();
    }

    private void Init()
    {
        doctors.Add(new Doctor()
        {
            Name = "Елена Малышева",
            Specialty = "Терапевт"
        });
        doctors.Add(new Doctor()
        {
            Name = "Ангела Зиглер",
            Specialty = "ЛОР"
        });
        doctors.Add(new Doctor()
        {
            Name = "Доктор Попов",
            Specialty = "Проктолог"
        });
    }

    public IEnumerable<Doctor> GetAll()
    {
        return doctors.GetAll();
    }

    public Appointment AddAppointment(int doctorId, DateTime date, string reason)
    {
        if (!doctors.Contains(doctorId))
        {
            throw new ArgumentException($"Unknown doctor {doctorId}");
        }

        var appointment = new Appointment()
        {
            DoctorId = doctorId,
            Date = date,
            Reason = reason
        };
        return appointments.Add(appointment);
    }

    public IEnumerable<Appointment> GetDoctorAppointments(int doctorId)
    {
        return appointments.GetAll().Where(a => a.DoctorId == doctorId);
    }

    public void RemoveAppointment(int appointmentId)
    {
        appointments.Delete(appointmentId);
    }
}