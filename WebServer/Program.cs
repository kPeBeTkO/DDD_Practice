using WebServer.Domain.Models;
using WebServer.Domain.Repositories;
using WebServer.Infra;

namespace WebServer;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        //добавляем в DI контейнер наши сервисы чтобы они могли использоваться в контроллере
        //Singleton - единый экземпляр на всё время работы приложения
        builder.Services.AddSingleton<AppointmentService>();
        //В будущем достаточно будет поменять реализацию IStorage чтобы данные сохранялись между запусками
        builder.Services.AddSingleton<IStorage<Doctor>>(new MemoryStorage<Doctor>());
        builder.Services.AddSingleton<IStorage<Appointment>>(new MemoryStorage<Appointment>());
        
        //приложение зарегистрирует все классы наследники ControllerBase
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();
        
        //Интерактивная документация по пути /swagger
        app.UseSwagger();
        app.UseSwaggerUI();
        

        app.UseAuthorization();


        app.MapControllers();

        app.Run();
    }
}