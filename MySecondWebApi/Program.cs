using System.Text.Json;
using MySecondWebApi.Middlewares;
using MySecondWebApi.Services.Implementations;
using MySecondWebApi.Services.Interfaces;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

//ASP .Net core loggin setup
//builder.Logging.ClearProviders();
//builder.Logging.AddConsole();


//create a serilog logger

Log.Logger = new LoggerConfiguration()
                .WriteTo.Console()
                .WriteTo.File("logs/myApp.txt", rollingInterval: RollingInterval.Day)
                .CreateLogger();
builder.Host.UseSerilog();


// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddControllers().AddXmlSerializerFormatters();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpLogging((o) => { });

//add json serialization policies e.g. can configure PropertyNamingPolicy that will be applied app wide
//it will be applied to minimal methods that return TypedResult not method that return ActionResult
//individual conf at deeper level will be prioritise over this conf.
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.KebabCaseUpper;
});

//Register the service as singleton to use same service across application lifecycle
builder.Services.AddSingleton<IServiceCreationLog, ServiceCreationLog>();

//Register the service as Scoped to use same service across one http request lifecycle
//builder.Services.AddScoped<IServiceCreationLog, ServiceCreationLog>();

//Register the service as Transient to create a service instance everytime an object is created
//builder.Services.AddTransient<IServiceCreationLog, ServiceCreationLog>();

//add global exception handler
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();//just incase globalexceptionHandler fails


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "v1"));

    //Run below once evry time api changes are made to regenerate the client
    /*
    app.Lifetime.ApplicationStarted.Register(() =>
    {
        _ = Task.Run(async()=>
        {
            try
            {
                await new ClientGenerator().GenerateClient();
                Console.WriteLine("GeneratedApiClient.cs updated successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Client generation failed: {ex.Message}");
            }
        });
    });
    */
}

//add middlewares here and check service IDs to verify the scope of dependency injection as below: 
//Singleton: same everywhere for all requests till app is up and running (restarts)
//Scoped: same across one request cycle
//Transient: new everytime object is used

//register custome request timing middleware
app.UseMiddleware<RequestTimingMiddleware>();

//http logging middleware
app.UseHttpLogging();

//conditional middleware e.g. apply on methods other than GET. Also note both next() and next.Invoke() does the same thing.
app.UseWhen(
    context => context.Request.Method != "GET",
    appBuilder => appBuilder.Use(async (context, next) =>
    {
        var extractedApiKey = context.Request.Headers["X-API-Key"];
        if (extractedApiKey == "thisIsAPIKey")
        {
            await next.Invoke();
        }
        else
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("Invalid API key!");
        }
    })
);

//middleware that uses a service, we can have some middleware logic that can be executed before delegating the request
app.Use(async (context, next) =>
{
    var myService = context.RequestServices.GetRequiredService<IServiceCreationLog>();
    myService.LogCreation("Middleware 1:");
    await next();
});

app.Use(async (context, next) =>
{
    var myService = context.RequestServices.GetRequiredService<IServiceCreationLog>();
    myService.LogCreation("Middleware 2:");
    await next();
});

//add exception handler middleware
app.UseExceptionHandler();

//app.UseHttpsRedirection();

app.MapControllers();

app.Run();
