using EventHorizon.EventGenerator.Services;
using EventHorizon.Shared.Application.Interfaces;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
{
    builder.Services.AddControllers();

    builder.Services.AddEndpointsApiExplorer();

    builder.Services.AddSwaggerGen();

    builder.Services.AddHttpClient<IEventSender, EventSender>(client =>
    {
        client.BaseAddress = new Uri(builder.Configuration["ProcessorBaseUrl"]);
        client.Timeout = TimeSpan.FromSeconds(30);
    });

    builder.Services.AddSingleton<EventGeneratorService>();
    builder.Services.AddSingleton<IEventGeneratorService>(provider => provider.GetRequiredService<EventGeneratorService>());
    builder.Services.AddHostedService<EventGeneratorService>();
}



WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();