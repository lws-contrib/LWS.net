using Microsoft.AspNetCore.Mvc.Formatters;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
    options.OutputFormatters.OfType<SystemTextJsonOutputFormatter>().Single().SupportedMediaTypes.Add("application/cid"));
builder.Services.AddSingleton<ILwsStorage, InMemoryLwsStorage>();

var app = builder.Build();

app.MapControllers();

app.Run();
