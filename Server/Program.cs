using Microsoft.AspNetCore.Mvc.Formatters;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
    var json = options.OutputFormatters.OfType<SystemTextJsonOutputFormatter>().Single();
    json.SupportedMediaTypes.Add("application/cid");
    json.SupportedMediaTypes.Add(SetContainerResultAttribute.MediaType);
});
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<ILwsStorage, InMemoryLwsStorage>();

var app = builder.Build();

app.UseStatusCodePages();

app.MapControllers();

app.Run();
