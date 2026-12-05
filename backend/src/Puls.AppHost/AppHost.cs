using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

var sql = builder
    .AddSqlServer("sql");

// La testene kjøre med "fersk" DB
if (!builder.Configuration.GetValue<bool>("Testing"))
{
    sql.WithDataVolume().WithLifetime(ContainerLifetime.Persistent);
}

var pulsDb = sql.AddDatabase("pulsdb");

var api = builder
    .AddDotnetProject("api", "../Puls.Api")
    .WithReference(pulsDb)
    .WaitFor(pulsDb);

var bff = builder
    .AddDotnetProject("bff", "../Puls.Bff")
    .WithReference(api)
    .WaitFor(api)
    .WithExternalHttpEndpoints();

builder
    .AddJavaScriptApp("frontend", "../../../frontend", "start")
    .WithHttpEndpoint(port: 4200, env: "PORT", isProxied: false)
    .WithReference(bff)
    .WaitFor(bff);

builder.Build().Run();
