using Microsoft.EntityFrameworkCore;

using Puls.Api.Services;
using Puls.Data;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.AddSqlServerDbContext<PulsDbContext>("pulsdb");

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddScoped<IPulsService, PulsService>();

var app = builder.Build();

app.MapControllers();
app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<PulsDbContext>();
    await db.Database.MigrateAsync();

    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();
