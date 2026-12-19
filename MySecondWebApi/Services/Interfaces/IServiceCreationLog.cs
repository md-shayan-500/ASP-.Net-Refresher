namespace MySecondWebApi.Services.Interfaces;

public interface IServiceCreationLog
{
    //logs a message in the console when a service object is created
    void LogCreation(string message);
}