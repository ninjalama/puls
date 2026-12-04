using Microsoft.EntityFrameworkCore;

using Puls.Api.Services;
using Puls.Data;
using Puls.Data.Seeding;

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

    // Seed dev-basen med Patients hvis vi ikke har noen lagt inn fra før
    if (!await db.Patients.AnyAsync())
    {
        db.Patients.AddRange(
            PulsSeedData.Patients
        );
        await db.SaveChangesAsync();
    }

    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();
