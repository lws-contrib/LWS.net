var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<ILwsStorage, InMemoryLwsStorage>();

var app = builder.Build();

app.MapControllers();

app.Run();
