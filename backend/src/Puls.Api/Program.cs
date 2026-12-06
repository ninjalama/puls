using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

using Puls.Api.Services;
using Puls.Api.Testing;
using Puls.Data;
using Puls.Data.Seeding;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.AddSqlServerDbContext<PulsDbContext>("pulsdb");

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddScoped<IPulsService, PulsService>();

if (builder.Configuration.GetValue<bool>("Testing"))
{
    builder.Services
        .AddAuthentication(TestAuthHandler.SchemeName)
        .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.SchemeName, null);
}
else
{
    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            // Adressen til Identity kommer fra Aspire (WithReference(identity) i AppHost)
            options.Authority = builder.Configuration["services:identity:https:0"];

            // Behold claim-navnene fra Identity som de er ("sub", "scope")
            options.MapInboundClaims = false;

            // Vi sjekker scopet "puls.api" i stedet for audience
            options.TokenValidationParameters.ValidateAudience = false;
        });
}

builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .RequireClaim("scope", "puls.api")
        .Build()
    );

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
