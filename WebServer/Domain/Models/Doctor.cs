using WebServer.Infra;

namespace WebServer.Domain.Models;

public class Doctor : Entry
{
    public string Name { get; set; }
    public string Specialty { get; set; }
}