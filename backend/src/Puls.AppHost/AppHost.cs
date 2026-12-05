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

builder.AddDotnetProject("api", "../Puls.Api")
    .WithReference(pulsDb)
    .WaitFor(pulsDb);

builder.Build().Run();
