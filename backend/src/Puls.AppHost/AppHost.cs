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

var identity = builder
    .AddDotnetProject("identity", "../Puls.Identity");

var api = builder
    .AddDotnetProject("api", "../Puls.Api")
    .WithReference(pulsDb)
    .WithReference(identity)
    .WaitFor(pulsDb)
    .WaitFor(identity);

var bff = builder
    .AddDotnetProject("bff", "../Puls.Bff")
    .WithReference(api)
    .WithReference(identity)
    .WaitFor(api)
    .WaitFor(identity)
    .WithExternalHttpEndpoints();

builder
    .AddJavaScriptApp("frontend", "../../../frontend", "start")
    .WithHttpEndpoint(port: 4200, env: "PORT", isProxied: false)
    .WithReference(bff)
    .WaitFor(bff);

builder.Build().Run();
