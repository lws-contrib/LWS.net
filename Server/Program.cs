using Microsoft.AspNetCore.Mvc.Formatters;
using OpenTelemetry;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
    var json = options.OutputFormatters.OfType<SystemTextJsonOutputFormatter>().Single();
    json.SupportedMediaTypes.Add(LwsConstants.CidMediaType);
    json.SupportedMediaTypes.Add(SetContainerResultAttribute.MediaType);
});
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<ILwsStorage, InMemoryLwsStorage>();
builder.Services
    .AddOpenTelemetry()
    .WithTracing(tracing => tracing.AddAspNetCoreInstrumentation())
    .WithLogging(configureBuilder: null, configureOptions: options => options.IncludeFormattedMessage = true)
    .UseOtlpExporter();

var app = builder.Build();

app.UseStatusCodePages();

app.MapControllers();

app.Run();
