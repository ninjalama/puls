var builder = DistributedApplication.CreateBuilder(args);

var sql = builder
    .AddSqlServer("sql")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

var pulsDb = sql.AddDatabase("pulsdb");

builder.AddDotnetProject("api", "../Puls.Api")
    .WithReference(pulsDb)
    .WaitFor(pulsDb);

builder.Build().Run();
