using MySecondWebApi.Services.Interfaces;

namespace MySecondWebApi.Services.Implementations;

public class ServiceCreationLog : IServiceCreationLog
{

    private readonly int _serviceId;

    //Constructor
    public ServiceCreationLog()
    {
        //create a random 6 digit serviceId
        _serviceId = new Random().Next(100000, 999999);
    }
    public void LogCreation(string message)
    {
        //log the message with the service Id to track when and if new service is created.
        Console.WriteLine($"{message}, Service Id: {_serviceId}");

    }
}