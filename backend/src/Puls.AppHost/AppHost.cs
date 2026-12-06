using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

var sql = builder
    .AddSqlServer("sql");

var isTesting = builder.Configuration.GetValue<bool>("Testing");

// La testene kjøre med "fersk" DB
if (!isTesting)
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

if (isTesting)
{
    api.WithEnvironment("Testing", "true");
}

var frontend = builder
    .AddJavaScriptApp("frontend", "../../../frontend", "start")
    .WithHttpEndpoint(port: 4200, env: "PORT", isProxied: false)
    .WithHttpHealthCheck("/");

var bff = builder
    .AddDotnetProject("bff", "../Puls.Bff")
    .WithReference(api)
    .WithReference(identity)
    .WithReference(frontend)
    .WaitFor(api)
    .WaitFor(identity)
    .WaitFor(frontend)
    .WithExternalHttpEndpoints();

builder.Build().Run();
