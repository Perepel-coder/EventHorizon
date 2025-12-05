using EventHorizon.EventProcessor;
using EventHorizon.EventProcessor.Services;
using EventHorizon.Shared.Application.Interfaces;
using EventHorizon.Shared.Application.Repositories;
using System.Text.Json.Serialization;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
{
    builder.Services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        });

    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();


    builder.Services.AddScoped<IApplicationDbContext, ApplicationContext>();
    builder.Services.AddScoped<IIncidentRepository, IncidentRepository>();
    builder.Services.AddScoped<IEventRepository, EventRepository>();

    builder.Services.AddSingleton<IEventProcessingServiceFactory, EventProcessingServiceFactory>();

    builder.Services.AddSingleton<IEventProcessingService>(provider =>
    {
        var factory = provider.GetRequiredService<IEventProcessingServiceFactory>();
        return factory.Create();
    });

    builder.Services.AddSingleton(provider =>
        (EventProcessingService)provider.GetRequiredService<IEventProcessingService>());

    builder.Services.AddHostedService(provider =>
        provider.GetRequiredService<EventProcessingService>());
}

WebApplication app = builder.Build();

var factory = app.Services.GetRequiredService<IEventProcessingServiceFactory>();
if (factory is EventProcessingServiceFactory concreteFactory)
{
    concreteFactory.SetServiceProvider(app.Services);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();